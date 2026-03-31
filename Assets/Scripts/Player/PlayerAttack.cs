using RogueAction2D.Combat;
using RogueAction2D.CameraSystem;
using RogueAction2D.Inputs;
using UnityEngine;
using System.Collections.Generic;
using System;

namespace RogueAction2D.Player
{
    public sealed class PlayerAttack : MonoBehaviour
    {
        [Serializable]
        private struct AttackProfile
        {
            public string label;
            public Vector2 boxSize;
            public int damage;
            public float cooldown;
            public float windupDuration;
            public float activeDuration;
            public float recoveryDuration;
            public float forwardReach;
            public float hitStopTimeScale;
            public float hitStopDuration;
            public float cameraShake;
            public float knockbackForce;
        }

        [Header("Attack")]
        [SerializeField] private KeyCode attackKey = KeyCode.J;
        [SerializeField] private Transform attackPoint;
        [SerializeField] private LayerMask targetLayers;
        [SerializeField] private float attackRadius = 0.8f;
        [SerializeField] private AttackProfile[] comboProfiles = new AttackProfile[3];
        [SerializeField] private float comboBufferWindow = 0.2f;
        [SerializeField] private float comboResetDelay = 0.55f;
        [SerializeField] private float chainQueueWindowNormalized = 0.42f;

        private float _freshAttackAllowedAt = -999f;
        private float _attackStartedAt = -999f;
        private float _attackHitboxStartsAt = -999f;
        private float _attackHitboxEndsAt = -999f;
        private float _attackEndsAt = -999f;
        private float _bufferedAttackUntil = -999f;
        private float _comboChainExpiresAt = -999f;
        private bool _attackResolved;
        private readonly HashSet<int> _damagedRoots = new();
        private int _currentComboIndex = -1;
        private int _lastComboIndex = -1;
        private float _attackFacingSign = 1f;
        private int _passiveDamageBonus;
        private float _passiveReachBonus;
        private float _passiveKnockbackBonus;

        public bool IsAttackingThisFrame { get; private set; }
        public event Action AttackStarted;
        public event Action<int> AttackConnected;
        public Vector2 AttackBoxSize => CurrentProfile.boxSize;
        public Transform AttackPoint => attackPoint;
        public bool IsAttackInProgress => Time.time < _attackEndsAt;
        public bool IsAttackHitActive => Time.time >= _attackHitboxStartsAt && Time.time < _attackHitboxEndsAt;
        public float TotalAttackDuration => CurrentProfile.windupDuration + CurrentProfile.activeDuration + CurrentProfile.recoveryDuration;
        public float AttackThrustAmount => EvaluateAttackThrustAmount();
        public float AttackProgressNormalized => EvaluateAttackProgressNormalized();
        public float WindupNormalized => EvaluateWindupNormalized();
        public float ActiveNormalized => EvaluateActiveNormalized();
        public float RecoveryNormalized => EvaluateRecoveryNormalized();
        public int CurrentComboStep => Mathf.Max(1, _currentComboIndex + 1);
        public float AttackFacingSign => _attackFacingSign;
        public float CurrentForwardReach => CurrentProfile.forwardReach;
        public bool HasBufferedAttack => Time.time < _bufferedAttackUntil;
        public string CurrentComboLabel => string.IsNullOrWhiteSpace(CurrentProfile.label) ? $"Hit {CurrentComboStep}" : CurrentProfile.label;
        public bool IsFinisher => comboProfiles != null && comboProfiles.Length > 0 && _currentComboIndex == comboProfiles.Length - 1;

        public void SetPassiveModifiers(int damageBonus, float reachBonus, float knockbackBonus)
        {
            _passiveDamageBonus = Mathf.Max(0, damageBonus);
            _passiveReachBonus = Mathf.Max(0f, reachBonus);
            _passiveKnockbackBonus = Mathf.Max(0f, knockbackBonus);
        }

        private AttackProfile CurrentProfile
        {
            get
            {
                EnsureProfiles();
                int index = _currentComboIndex >= 0 ? _currentComboIndex : 0;
                index = Mathf.Clamp(index, 0, comboProfiles.Length - 1);
                AttackProfile profile = comboProfiles[index];
                profile.damage += _passiveDamageBonus;
                profile.forwardReach += _passiveReachBonus;
                profile.knockbackForce += _passiveKnockbackBonus;
                return profile;
            }
        }

        private void Awake()
        {
            EnsureProfiles();
        }

        private void OnValidate()
        {
            EnsureProfiles();
        }

        private void Update()
        {
            EnsureProfiles();
            IsAttackingThisFrame = false;

            if (IsAttackInProgress && !_attackResolved && IsAttackHitActive)
            {
                ResolveAttackHitbox();
                _attackResolved = true;
            }

            if (IsAttackInProgress)
            {
                if (WasAttackPressedThisFrame() && CanQueueNextAttack())
                {
                    _bufferedAttackUntil = Time.time + comboBufferWindow;
                }

                return;
            }

            if (HasBufferedAttack)
            {
                bool canChain = Time.time <= _comboChainExpiresAt;
                if (canChain || Time.time >= _freshAttackAllowedAt)
                {
                    BeginAttack(canChain);
                    _bufferedAttackUntil = -999f;
                    return;
                }
            }

            if (!WasAttackPressedThisFrame())
            {
                return;
            }

            bool shouldChain = Time.time <= _comboChainExpiresAt;
            if (!shouldChain && Time.time < _freshAttackAllowedAt)
            {
                _bufferedAttackUntil = Time.time + comboBufferWindow;
                return;
            }

            BeginAttack(shouldChain);
        }

        private void BeginAttack(bool chainCombo)
        {
            _currentComboIndex = chainCombo && _lastComboIndex >= 0
                ? (_lastComboIndex + 1) % comboProfiles.Length
                : 0;
            _lastComboIndex = _currentComboIndex;

            AttackProfile profile = CurrentProfile;
            _attackStartedAt = Time.time;
            _attackHitboxStartsAt = _attackStartedAt + profile.windupDuration;
            _attackHitboxEndsAt = _attackHitboxStartsAt + profile.activeDuration;
            _attackEndsAt = _attackHitboxEndsAt + profile.recoveryDuration;
            _freshAttackAllowedAt = _attackEndsAt + profile.cooldown;
            _comboChainExpiresAt = _attackEndsAt + (IsFinisher ? comboResetDelay * 0.7f : comboResetDelay);
            _attackResolved = false;
            _bufferedAttackUntil = -999f;
            _attackFacingSign = ResolveCurrentFacingSign();
            IsAttackingThisFrame = true;
            AttackStarted?.Invoke();
        }

        private void ResolveAttackHitbox()
        {
            Vector2 center = attackPoint != null ? attackPoint.position : transform.position;
            int layerMask = targetLayers.value == 0 ? Physics2D.AllLayers : targetLayers.value;
            Collider2D[] hits = Physics2D.OverlapBoxAll(center, CurrentProfile.boxSize, 0f, layerMask);
            _damagedRoots.Clear();
            int connectedHits = 0;

            for (int i = 0; i < hits.Length; i++)
            {
                Transform targetRoot = hits[i].attachedRigidbody != null ? hits[i].attachedRigidbody.transform : hits[i].transform;
                if (targetRoot == transform)
                {
                    continue;
                }

                int rootId = targetRoot.gameObject.GetInstanceID();
                if (_damagedRoots.Contains(rootId))
                {
                    continue;
                }

                if (targetRoot.TryGetComponent(out IDamageable damageable))
                {
                    _damagedRoots.Add(rootId);
                    damageable.TakeDamage(CurrentProfile.damage);
                    ApplyKnockback(targetRoot, center);
                    connectedHits++;
                }
            }

            if (connectedHits > 0)
            {
                HitStopController.Trigger(CurrentProfile.hitStopTimeScale, CurrentProfile.hitStopDuration);
                CameraFollow2D.Shake(CurrentProfile.cameraShake);
                AttackConnected?.Invoke(connectedHits);
            }
        }

        private float EvaluateAttackThrustAmount()
        {
            if (!IsAttackInProgress)
            {
                return 0f;
            }

            float windup = WindupNormalized;
            if (windup > 0f && windup < 1f)
            {
                float comboDepth = _currentComboIndex * 0.14f;
                float start = 0.04f + (_currentComboIndex * 0.035f);
                float end = 0.22f + comboDepth;
                return Mathf.SmoothStep(start, end, windup);
            }

            float active = ActiveNormalized;
            if (active > 0f && active < 1f)
            {
                float start = 0.32f + (_currentComboIndex * 0.12f);
                return Mathf.SmoothStep(start, 1f, active);
            }

            if (active >= 1f && RecoveryNormalized <= 0f)
            {
                return 1f;
            }

            float recovery = RecoveryNormalized;
            if (recovery > 0f)
            {
                return Mathf.SmoothStep(1f, 0f, recovery);
            }

            return 0f;
        }

        private float EvaluateAttackProgressNormalized()
        {
            if (!IsAttackInProgress || TotalAttackDuration <= 0.0001f)
            {
                return 0f;
            }

            return Mathf.Clamp01((Time.time - _attackStartedAt) / TotalAttackDuration);
        }

        private float EvaluateWindupNormalized()
        {
            if (!IsAttackInProgress || CurrentProfile.windupDuration <= 0.0001f)
            {
                return 0f;
            }

            float elapsed = Time.time - _attackStartedAt;
            return Mathf.Clamp01(elapsed / CurrentProfile.windupDuration);
        }

        private float EvaluateActiveNormalized()
        {
            if (!IsAttackInProgress || CurrentProfile.activeDuration <= 0.0001f)
            {
                return 0f;
            }

            float elapsed = Time.time - _attackHitboxStartsAt;
            return Mathf.Clamp01(elapsed / CurrentProfile.activeDuration);
        }

        private float EvaluateRecoveryNormalized()
        {
            if (!IsAttackInProgress || CurrentProfile.recoveryDuration <= 0.0001f || Time.time < _attackHitboxEndsAt)
            {
                return 0f;
            }

            float elapsed = Time.time - _attackHitboxEndsAt;
            return Mathf.Clamp01(elapsed / CurrentProfile.recoveryDuration);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.25f, 0.2f, 0.75f);
            Vector3 center = attackPoint != null ? attackPoint.position : transform.position;
            Gizmos.DrawWireCube(center, CurrentProfile.boxSize);
            Gizmos.color = new Color(1f, 0.6f, 0.32f, 0.18f);
            Gizmos.DrawWireSphere(center, attackRadius);
        }

        private bool WasAttackPressedThisFrame()
        {
            if (InputBindingManager.HasInstance)
            {
                return InputBindingManager.Instance.WasActionPressedThisFrame(ControllerAction.Attack, attackKey);
            }

            return Input.GetKeyDown(attackKey)
                || Input.GetKeyDown(KeyCode.JoystickButton2);
        }

        private bool CanQueueNextAttack()
        {
            if (!IsAttackInProgress || comboProfiles.Length <= 1)
            {
                return false;
            }

            float progress = AttackProgressNormalized;
            return progress >= chainQueueWindowNormalized;
        }

        private float ResolveCurrentFacingSign()
        {
            if (TryGetComponent(out PlayerMover mover))
            {
                return Mathf.Abs(mover.FacingDirection.x) > 0.01f ? mover.FacingDirection.x : 1f;
            }

            return transform.localScale.x < 0f ? -1f : 1f;
        }

        private void ApplyKnockback(Transform targetRoot, Vector2 hitCenter)
        {
            Rigidbody2D targetBody = targetRoot.GetComponent<Rigidbody2D>();
            if (targetBody == null)
            {
                targetBody = targetRoot.GetComponentInParent<Rigidbody2D>();
            }

            if (targetBody == null)
            {
                return;
            }

            float pushDirection = Mathf.Sign(targetRoot.position.x - hitCenter.x);
            if (Mathf.Abs(pushDirection) < 0.01f)
            {
                pushDirection = Mathf.Sign(_attackFacingSign);
            }

            float knockbackForce = CurrentProfile.knockbackForce;
            targetBody.velocity = new Vector2(pushDirection * knockbackForce, Mathf.Max(targetBody.velocity.y, knockbackForce * 0.22f));
        }

        private void EnsureProfiles()
        {
            bool needsDefaults = comboProfiles == null || comboProfiles.Length != 3;
            if (!needsDefaults)
            {
                bool isLegacyDefaultSet = comboProfiles[0].label == "First Jab"
                    && comboProfiles[1].label == "Second Jab"
                    && comboProfiles[2].label == "Finisher";

                for (int i = 0; i < comboProfiles.Length; i++)
                {
                    if (comboProfiles[i].boxSize == Vector2.zero || comboProfiles[i].damage <= 0f)
                    {
                        needsDefaults = true;
                        break;
                    }
                }

                if (isLegacyDefaultSet)
                {
                    needsDefaults = true;
                }
            }

            if (!needsDefaults)
            {
                return;
            }

            comboProfiles = new[]
            {
                new AttackProfile
                {
                    label = "Snap Jab",
                    boxSize = new Vector2(0.46f, 0.11f),
                    damage = 1,
                    cooldown = 0.16f,
                    windupDuration = 0.03f,
                    activeDuration = 0.055f,
                    recoveryDuration = 0.08f,
                    forwardReach = 0.5f,
                    hitStopTimeScale = 0.1f,
                    hitStopDuration = 0.035f,
                    cameraShake = 0.11f,
                    knockbackForce = 4.8f
                },
                new AttackProfile
                {
                    label = "Thread Poke",
                    boxSize = new Vector2(0.58f, 0.12f),
                    damage = 1,
                    cooldown = 0.18f,
                    windupDuration = 0.035f,
                    activeDuration = 0.065f,
                    recoveryDuration = 0.09f,
                    forwardReach = 0.68f,
                    hitStopTimeScale = 0.075f,
                    hitStopDuration = 0.048f,
                    cameraShake = 0.16f,
                    knockbackForce = 6.4f
                },
                new AttackProfile
                {
                    label = "Table Breaker",
                    boxSize = new Vector2(0.74f, 0.15f),
                    damage = 2,
                    cooldown = 0.28f,
                    windupDuration = 0.05f,
                    activeDuration = 0.09f,
                    recoveryDuration = 0.15f,
                    forwardReach = 0.94f,
                    hitStopTimeScale = 0.045f,
                    hitStopDuration = 0.075f,
                    cameraShake = 0.28f,
                    knockbackForce = 9.8f
                }
            };
        }
    }
}
