using System;
using System.Collections.Generic;
using RogueAction2D.CameraSystem;
using RogueAction2D.Combat;
using RogueAction2D.Inputs;
using RogueAction2D.Progression;
using UnityEngine;

namespace RogueAction2D.Player
{
    public sealed class PlayerChargedAttack : MonoBehaviour
    {
        [SerializeField] private KeyCode chargedAttackKey = KeyCode.L;
        [SerializeField] private Transform attackPoint;
        [SerializeField] private LayerMask targetLayers;
        [SerializeField] private PlayerMover mover;
        [SerializeField] private PlayerAttack lightAttack;
        [SerializeField] private PlayerAbilityState abilityState;
        [SerializeField] private float chargeHoldDuration = 0.46f;
        [SerializeField] private float overchargeWindow = 0.36f;
        [SerializeField] private float windupDuration = 0.045f;
        [SerializeField] private float activeDuration = 0.12f;
        [SerializeField] private float recoveryDuration = 0.22f;
        [SerializeField] private float cooldown = 0.78f;
        [SerializeField] private Vector2 hitBoxSize = new(0.78f, 0.14f);
        [SerializeField] private int damage = 3;
        [SerializeField] private int fullChargeBonusDamage = 2;
        [SerializeField] private float forwardReach = 0.98f;
        [SerializeField] private float overchargeReachBonus = 0.26f;
        [SerializeField] private float knockbackForce = 11.8f;
        [SerializeField] private float overchargeKnockbackBonus = 3.4f;
        [SerializeField] private float hitStopTimeScale = 0.035f;
        [SerializeField] private float hitStopDuration = 0.085f;
        [SerializeField] private float overchargeHitStopBonus = 0.018f;
        [SerializeField] private float cameraShake = 0.28f;
        [SerializeField] private float overchargeShakeBonus = 0.16f;

        private readonly HashSet<int> _damagedRoots = new();
        private bool _charging;
        private bool _attackResolved;
        private float _chargeStartedAt = -999f;
        private float _attackStartedAt = -999f;
        private float _hitboxStartsAt = -999f;
        private float _hitboxEndsAt = -999f;
        private float _attackEndsAt = -999f;
        private float _nextAvailableAt = -999f;
        private float _attackFacingSign = 1f;
        private float _releasedChargePower;
        private int _passiveDamageBonus;
        private float _passiveReachBonus;
        private float _passiveKnockbackBonus;
        private float _chargeDurationMultiplier = 1f;

        public bool IsCharging => _charging;
        public bool IsAttackInProgress => Time.time < _attackEndsAt;
        public bool IsPoseActive => _charging || IsAttackInProgress;
        public bool IsHitActive => Time.time >= _hitboxStartsAt && Time.time < _hitboxEndsAt;
        public float ChargeProgressNormalized => !_charging || EffectiveChargeHoldDuration <= 0.0001f ? 0f : Mathf.Clamp01((Time.time - _chargeStartedAt) / EffectiveChargeHoldDuration);
        public float ChargePowerNormalized => EvaluateChargePowerNormalized();
        public float CooldownRemaining => Mathf.Max(0f, _nextAvailableAt - Time.time);
        public float ReadyNormalized => cooldown <= 0.0001f ? 1f : 1f - Mathf.Clamp01(CooldownRemaining / cooldown);
        public float AttackFacingSign => _attackFacingSign;
        public float CurrentForwardReach => forwardReach + _passiveReachBonus + (overchargeReachBonus * (_charging ? ChargePowerNormalized : _releasedChargePower));
        public Vector2 HitBoxSize => hitBoxSize + new Vector2(0.24f, 0.025f) * (_charging ? ChargePowerNormalized : _releasedChargePower);
        public float PoseForwardAmount => EvaluatePoseForwardAmount();
        public float ReleasePowerNormalized => _releasedChargePower;
        public bool IsFullyCharged => _charging && ChargeProgressNormalized >= 1f;
        private float EffectiveChargeHoldDuration => Mathf.Max(0.1f, chargeHoldDuration * _chargeDurationMultiplier);

        public event Action ChargeStarted;
        public event Action ChargedAttackReleased;
        public event Action<int> ChargedAttackConnected;

        public void SetPassiveModifiers(int damageBonus, float reachBonus, float knockbackBonus, float chargeDurationMultiplier)
        {
            _passiveDamageBonus = Mathf.Max(0, damageBonus);
            _passiveReachBonus = Mathf.Max(0f, reachBonus);
            _passiveKnockbackBonus = Mathf.Max(0f, knockbackBonus);
            _chargeDurationMultiplier = Mathf.Clamp(chargeDurationMultiplier, 0.35f, 2.5f);
        }

        private void Awake()
        {
            if (mover == null)
            {
                mover = GetComponent<PlayerMover>();
            }

            if (lightAttack == null)
            {
                lightAttack = GetComponent<PlayerAttack>();
            }

            if (abilityState == null)
            {
                abilityState = GetComponent<PlayerAbilityState>();
            }

            ApplyLegacyTuningIfNeeded();
        }

        private void Update()
        {
            if (IsAttackInProgress && !_attackResolved && IsHitActive)
            {
                ResolveAttackHitbox();
                _attackResolved = true;
            }

            if (_charging)
            {
                if (!CanContinueCharge())
                {
                    CancelCharge();
                    return;
                }

                if (!IsChargeHeld())
                {
                    if (ChargeProgressNormalized >= 1f)
                    {
                        BeginChargedAttack();
                    }
                    else
                    {
                        CancelCharge();
                    }
                }

                return;
            }

            if (IsAttackInProgress)
            {
                return;
            }

            if (Time.time < _nextAvailableAt)
            {
                return;
            }

            if (!WasChargedPressedThisFrame() || !CanStartCharge())
            {
                return;
            }

            _charging = true;
            _chargeStartedAt = Time.time;
            _attackFacingSign = ResolveCurrentFacingSign();
            ChargeStarted?.Invoke();
        }

        private bool CanStartCharge()
        {
            if (abilityState != null && !abilityState.IsUnlocked(PlayerAbility.ChargedThrust))
            {
                return false;
            }

            if (mover != null && mover.IsDashing)
            {
                return false;
            }

            if (lightAttack != null && lightAttack.IsAttackInProgress)
            {
                return false;
            }

            return true;
        }

        private bool CanContinueCharge()
        {
            if (abilityState != null && !abilityState.IsUnlocked(PlayerAbility.ChargedThrust))
            {
                return false;
            }

            if (mover != null && mover.IsDashing)
            {
                return false;
            }

            if (lightAttack != null && lightAttack.IsAttackInProgress)
            {
                return false;
            }

            return true;
        }

        private void CancelCharge()
        {
            _charging = false;
            _chargeStartedAt = -999f;
        }

        private void BeginChargedAttack()
        {
            _charging = false;
            _releasedChargePower = ChargePowerNormalized;
            _attackStartedAt = Time.time;
            _hitboxStartsAt = _attackStartedAt + windupDuration;
            _hitboxEndsAt = _hitboxStartsAt + activeDuration;
            _attackEndsAt = _hitboxEndsAt + recoveryDuration;
            _nextAvailableAt = _attackEndsAt + cooldown;
            _attackResolved = false;
            _attackFacingSign = ResolveCurrentFacingSign();
            ChargedAttackReleased?.Invoke();
        }

        private void ResolveAttackHitbox()
        {
            Vector2 center = attackPoint != null ? attackPoint.position : transform.position;
            int layerMask = targetLayers.value == 0 ? Physics2D.AllLayers : targetLayers.value;
            Vector2 effectiveHitBox = HitBoxSize;
            Collider2D[] hits = Physics2D.OverlapBoxAll(center, effectiveHitBox, 0f, layerMask);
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
                    damageable.TakeDamage(damage + _passiveDamageBonus + Mathf.RoundToInt(fullChargeBonusDamage * _releasedChargePower));
                    ApplyKnockback(targetRoot, center);
                    connectedHits++;
                }
            }

            if (connectedHits > 0)
            {
                HitStopController.Trigger(hitStopTimeScale, hitStopDuration + (overchargeHitStopBonus * _releasedChargePower));
                CameraFollow2D.Shake(cameraShake + (overchargeShakeBonus * _releasedChargePower));
                ChargedAttackConnected?.Invoke(connectedHits);
            }
        }

        private float EvaluatePoseForwardAmount()
        {
            if (_charging)
            {
                float chargeAmount = Mathf.Lerp(0f, 0.22f, ChargeProgressNormalized);
                if (IsFullyCharged)
                {
                    chargeAmount += Mathf.Sin(Time.time * 18f) * 0.02f;
                }

                return chargeAmount;
            }

            if (!IsAttackInProgress)
            {
                return 0f;
            }

            if (Time.time < _hitboxStartsAt && windupDuration > 0.0001f)
            {
                return Mathf.Lerp(0.22f, 0.5f + (_releasedChargePower * 0.12f), Mathf.Clamp01((Time.time - _attackStartedAt) / windupDuration));
            }

            if (Time.time < _hitboxEndsAt && activeDuration > 0.0001f)
            {
                return Mathf.Lerp(0.6f, 1.1f + (_releasedChargePower * 0.18f), Mathf.Clamp01((Time.time - _hitboxStartsAt) / activeDuration));
            }

            if (recoveryDuration > 0.0001f)
            {
                return Mathf.Lerp(1f, 0f, Mathf.Clamp01((Time.time - _hitboxEndsAt) / recoveryDuration));
            }

            return 0f;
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

            float effectiveKnockback = knockbackForce + _passiveKnockbackBonus + (overchargeKnockbackBonus * _releasedChargePower);
            targetBody.velocity = new Vector2(pushDirection * effectiveKnockback, Mathf.Max(targetBody.velocity.y, effectiveKnockback * 0.24f));
        }

        private float EvaluateChargePowerNormalized()
        {
            if (!_charging)
            {
                return _releasedChargePower;
            }

            if (EffectiveChargeHoldDuration <= 0.0001f)
            {
                return 1f;
            }

            float heldTime = Time.time - _chargeStartedAt;
            if (heldTime <= EffectiveChargeHoldDuration)
            {
                return 0f;
            }

            if (overchargeWindow <= 0.0001f)
            {
                return 1f;
            }

            return Mathf.Clamp01((heldTime - EffectiveChargeHoldDuration) / overchargeWindow);
        }

        private void ApplyLegacyTuningIfNeeded()
        {
            bool looksLegacy = Mathf.Approximately(chargeHoldDuration, 0.4f)
                && Mathf.Approximately(windupDuration, 0.05f)
                && Mathf.Approximately(activeDuration, 0.11f)
                && Mathf.Approximately(recoveryDuration, 0.22f)
                && Mathf.Approximately(cooldown, 0.72f)
                && Mathf.Approximately(hitBoxSize.x, 0.82f)
                && Mathf.Approximately(hitBoxSize.y, 0.14f)
                && damage == 3;

            if (!looksLegacy)
            {
                return;
            }

            chargeHoldDuration = 0.46f;
            overchargeWindow = 0.36f;
            windupDuration = 0.045f;
            activeDuration = 0.12f;
            recoveryDuration = 0.22f;
            cooldown = 0.78f;
            hitBoxSize = new Vector2(0.78f, 0.14f);
            damage = 3;
            fullChargeBonusDamage = 2;
            forwardReach = 0.98f;
            overchargeReachBonus = 0.26f;
            knockbackForce = 11.8f;
            overchargeKnockbackBonus = 3.4f;
            hitStopTimeScale = 0.035f;
            hitStopDuration = 0.085f;
            overchargeHitStopBonus = 0.018f;
            cameraShake = 0.28f;
            overchargeShakeBonus = 0.16f;
        }

        private bool WasChargedPressedThisFrame()
        {
            if (InputBindingManager.HasInstance)
            {
                return InputBindingManager.Instance.WasActionPressedThisFrame(ControllerAction.ChargedAttack, chargedAttackKey);
            }

            return Input.GetKeyDown(chargedAttackKey) || Input.GetKeyDown(KeyCode.JoystickButton5);
        }

        private bool IsChargeHeld()
        {
            if (InputBindingManager.HasInstance)
            {
                return InputBindingManager.Instance.IsActionHeld(ControllerAction.ChargedAttack, chargedAttackKey);
            }

            return Input.GetKey(chargedAttackKey) || Input.GetKey(KeyCode.JoystickButton5);
        }

        private float ResolveCurrentFacingSign()
        {
            if (mover != null && Mathf.Abs(mover.FacingDirection.x) > 0.01f)
            {
                return mover.FacingDirection.x;
            }

            return transform.localScale.x < 0f ? -1f : 1f;
        }
    }
}
