using System;
using RogueAction2D.CameraSystem;
using RogueAction2D.Combat;
using RogueAction2D.Inputs;
using UnityEngine;

namespace RogueAction2D.Player
{
    public sealed class PlayerParry : MonoBehaviour
    {
        [Header("Input")]
        [SerializeField] private KeyCode parryKey = KeyCode.F;

        [Header("Timing")]
        [SerializeField] private float parryWindow = 0.14f;
        [SerializeField] private float guardDuration = 0.24f;
        [SerializeField] private float recoveryDuration = 0.32f;

        [Header("Detection")]
        [SerializeField] private LayerMask projectileLayers;
        [SerializeField] private Vector2 parryBoxSize = new(1.05f, 0.95f);
        [SerializeField] private Vector2 parryBoxOffset = new(0.78f, 0.02f);

        [Header("Shield Visual")]
        [SerializeField] private Color shieldGuardColor = new(0.56f, 0.92f, 1f, 0.24f);
        [SerializeField] private Color shieldFlashColor = new(1f, 0.95f, 0.84f, 0.92f);
        [SerializeField] private Vector2 shieldVisualPadding = new(0.28f, 0.22f);
        [SerializeField] private float shieldVisualTilt = 7f;
        [SerializeField] private int shieldSortingOrder = 22;

        [Header("Deflect")]
        [SerializeField] private float projectileSpeedMultiplier = 1.28f;
        [SerializeField] private int projectileDamageBonus = 1;
        [SerializeField] private float successHitStopTimeScale = 0.045f;
        [SerializeField] private float successHitStopDuration = 0.05f;
        [SerializeField] private float successCameraShake = 0.18f;
        [SerializeField] private float blockCameraShake = 0.08f;

        [Header("References")]
        [SerializeField] private PlayerMover mover;
        [SerializeField] private PlayerAttack attack;
        [SerializeField] private PlayerChargedAttack chargedAttack;
        [SerializeField] private PlayerHealthController healthController;

        private float _parryWindowEndsAt = -999f;
        private float _guardEndsAt = -999f;
        private float _recoverUntil = -999f;
        private float _shieldFlashUntil = -999f;
        private float _shieldPulse = 0f;
        private int _lastSuccessFrame = -1;
        private float _parryWindowBonus;
        private Transform _shieldVisualRoot;
        private SpriteRenderer _shieldVisualRenderer;
        private static Sprite _shieldVisualSprite;

        public bool IsParryWindowActive => Time.time < _parryWindowEndsAt;
        public bool IsGuardActive => Time.time < _guardEndsAt;
        public float CooldownRemaining => Mathf.Max(0f, _recoverUntil - Time.time);
        public bool IsReady => CooldownRemaining <= 0.0001f;

        public event Action ParryStarted;
        public event Action ParrySucceeded;
        public event Action GuardBlocked;

        public void SetParryWindowBonus(float bonus)
        {
            _parryWindowBonus = Mathf.Max(0f, bonus);
        }

        private void Awake()
        {
            if (mover == null)
            {
                mover = GetComponent<PlayerMover>();
            }

            if (attack == null)
            {
                attack = GetComponent<PlayerAttack>();
            }

            if (chargedAttack == null)
            {
                chargedAttack = GetComponent<PlayerChargedAttack>();
            }

            if (healthController == null)
            {
                healthController = GetComponent<PlayerHealthController>();
            }

            EnsureShieldVisual();
        }

        private void Update()
        {
            if (WasParryPressedThisFrame() && CanStartParry())
            {
                StartParry();
            }

            if (IsParryWindowActive)
            {
                TryParryProjectiles();
            }

            UpdateShieldVisual();
        }

        public bool TryBlockIncomingHit()
        {
            if (!IsGuardActive)
            {
                return false;
            }

            _parryWindowEndsAt = -999f;
            _guardEndsAt = Mathf.Max(Time.time + 0.08f, _guardEndsAt);
            _recoverUntil = Mathf.Max(_recoverUntil, _guardEndsAt + (recoveryDuration * 0.7f));
            _shieldFlashUntil = Mathf.Max(_shieldFlashUntil, Time.time + 0.12f);
            _shieldPulse = Mathf.Max(_shieldPulse, 0.85f);
            GuardBlocked?.Invoke();
            CameraFollow2D.Shake(blockCameraShake);

            if (healthController != null && healthController.Health != null)
            {
                healthController.Health.GrantTemporaryInvulnerability(0.06f);
            }

            return true;
        }

        private bool CanStartParry()
        {
            if (Time.time < _recoverUntil)
            {
                return false;
            }

            if (mover != null && mover.IsDashing)
            {
                return false;
            }

            if (attack != null && attack.IsAttackInProgress)
            {
                return false;
            }

            if (chargedAttack != null && chargedAttack.IsPoseActive)
            {
                return false;
            }

            return true;
        }

        private void StartParry()
        {
            float effectiveParryWindow = Mathf.Max(0.04f, parryWindow + _parryWindowBonus);
            _parryWindowEndsAt = Time.time + effectiveParryWindow;
            _guardEndsAt = Time.time + guardDuration;
            _recoverUntil = _guardEndsAt + recoveryDuration;
            _shieldFlashUntil = Mathf.Max(_shieldFlashUntil, Time.time + 0.08f);
            _shieldPulse = Mathf.Max(_shieldPulse, 0.45f);
            ParryStarted?.Invoke();
        }

        private void TryParryProjectiles()
        {
            int layerMask = projectileLayers.value == 0 ? Physics2D.AllLayers : projectileLayers.value;
            Collider2D[] hits = Physics2D.OverlapBoxAll(GetParryCenter(), parryBoxSize, 0f, layerMask);
            bool reflectedAnything = false;

            for (int i = 0; i < hits.Length; i++)
            {
                Collider2D hit = hits[i];
                if (hit == null)
                {
                    continue;
                }

                IParryableProjectile parryable = hit.GetComponent<IParryableProjectile>();
                if (parryable == null && hit.attachedRigidbody != null)
                {
                    parryable = hit.attachedRigidbody.GetComponent<IParryableProjectile>();
                }

                if (parryable == null && hit.transform.parent != null)
                {
                    parryable = hit.transform.parent.GetComponent<IParryableProjectile>();
                }

                if (parryable == null || !parryable.CanBeParried)
                {
                    continue;
                }

                parryable.Parry(transform.root, GetParryDirection(), projectileSpeedMultiplier, projectileDamageBonus);
                reflectedAnything = true;
            }

            if (!reflectedAnything)
            {
                return;
            }

            if (_lastSuccessFrame == Time.frameCount)
            {
                return;
            }

            _lastSuccessFrame = Time.frameCount;
            _parryWindowEndsAt = -999f;
            _guardEndsAt = Mathf.Max(_guardEndsAt, Time.time + 0.12f);
            _recoverUntil = Mathf.Max(_recoverUntil, _guardEndsAt + recoveryDuration);
            _shieldFlashUntil = Mathf.Max(_shieldFlashUntil, Time.time + 0.18f);
            _shieldPulse = Mathf.Max(_shieldPulse, 1f);

            if (healthController != null && healthController.Health != null)
            {
                healthController.Health.GrantTemporaryInvulnerability(0.16f);
            }

            HitStopController.Trigger(successHitStopTimeScale, successHitStopDuration);
            CameraFollow2D.Shake(successCameraShake);
            ParrySucceeded?.Invoke();
        }

        private Vector2 GetParryCenter()
        {
            float facing = GetFacingSign();
            return (Vector2)transform.position + new Vector2(parryBoxOffset.x * facing, parryBoxOffset.y);
        }

        private Vector2 GetParryDirection()
        {
            float facing = GetFacingSign();
            return new Vector2(facing, 0.05f).normalized;
        }

        private float GetFacingSign()
        {
            if (mover != null && Mathf.Abs(mover.FacingDirection.x) > 0.01f)
            {
                return mover.FacingDirection.x;
            }

            return transform.localScale.x < 0f ? -1f : 1f;
        }

        private bool WasParryPressedThisFrame()
        {
            if (InputBindingManager.HasInstance)
            {
                return InputBindingManager.Instance.WasActionPressedThisFrame(ControllerAction.Parry, parryKey);
            }

            return Input.GetKeyDown(parryKey) || Input.GetKeyDown(KeyCode.JoystickButton1);
        }

        private void EnsureShieldVisual()
        {
            if (_shieldVisualRoot != null && _shieldVisualRenderer != null)
            {
                return;
            }

            if (_shieldVisualSprite == null)
            {
                _shieldVisualSprite = BuildShieldSprite();
            }

            GameObject root = new("ParryShieldVisual");
            root.hideFlags = HideFlags.DontSave;
            root.transform.SetParent(transform, false);
            root.transform.localPosition = Vector3.zero;
            _shieldVisualRoot = root.transform;

            _shieldVisualRenderer = root.AddComponent<SpriteRenderer>();
            _shieldVisualRenderer.sprite = _shieldVisualSprite;
            _shieldVisualRenderer.sortingOrder = shieldSortingOrder;
            _shieldVisualRenderer.color = Color.clear;
            _shieldVisualRenderer.enabled = false;
        }

        private void UpdateShieldVisual()
        {
            EnsureShieldVisual();
            if (_shieldVisualRoot == null || _shieldVisualRenderer == null)
            {
                return;
            }

            bool visible = IsGuardActive || Time.time < _shieldFlashUntil;
            if (!visible)
            {
                _shieldPulse = Mathf.MoveTowards(_shieldPulse, 0f, Time.deltaTime * 5f);
                Color faded = _shieldVisualRenderer.color;
                faded.a = Mathf.MoveTowards(faded.a, 0f, Time.deltaTime * 8f);
                _shieldVisualRenderer.color = faded;
                _shieldVisualRenderer.enabled = faded.a > 0.01f;
                return;
            }

            _shieldVisualRenderer.enabled = true;

            float facing = GetFacingSign();
            Vector2 center = GetParryCenter() + new Vector2(facing * 0.04f, 0f);
            _shieldVisualRoot.position = center;
            _shieldVisualRoot.rotation = Quaternion.Euler(0f, facing < 0f ? 180f : 0f, shieldVisualTilt * facing);

            Vector3 baseScale = new(
                Mathf.Max(0.1f, parryBoxSize.x + shieldVisualPadding.x),
                Mathf.Max(0.1f, parryBoxSize.y + shieldVisualPadding.y),
                1f);
            float pulseScale = 1f + (_shieldPulse * 0.22f);
            _shieldVisualRoot.localScale = new Vector3(baseScale.x * pulseScale, baseScale.y * pulseScale, 1f);

            bool flashing = Time.time < _shieldFlashUntil;
            Color targetColor = flashing ? shieldFlashColor : shieldGuardColor;
            float targetAlpha = flashing ? shieldFlashColor.a : shieldGuardColor.a;
            targetAlpha *= IsParryWindowActive ? 1f : 0.88f;
            targetColor.a = targetAlpha;

            _shieldVisualRenderer.color = Color.Lerp(
                _shieldVisualRenderer.color,
                targetColor,
                1f - Mathf.Exp(-14f * Time.deltaTime));

            _shieldPulse = Mathf.MoveTowards(_shieldPulse, 0f, Time.deltaTime * 4.8f);
        }

        private static Sprite BuildShieldSprite()
        {
            const int width = 96;
            const int height = 96;
            Texture2D texture = new(width, height, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Bilinear;
            texture.wrapMode = TextureWrapMode.Clamp;

            Color[] pixels = new Color[width * height];
            Vector2 center = new(28f, height * 0.5f);
            float outerRadiusX = 34f;
            float outerRadiusY = 38f;
            float innerRadiusX = 18f;
            float innerRadiusY = 21f;

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int index = (y * width) + x;
                    float dx = x - center.x;
                    float dy = y - center.y;

                    float outer = ((dx * dx) / (outerRadiusX * outerRadiusX)) + ((dy * dy) / (outerRadiusY * outerRadiusY));
                    float inner = ((dx * dx) / (innerRadiusX * innerRadiusX)) + ((dy * dy) / (innerRadiusY * innerRadiusY));

                    bool frontHalf = dx >= -3f;
                    if (!frontHalf || outer > 1f)
                    {
                        pixels[index] = Color.clear;
                        continue;
                    }

                    float alpha = 0f;
                    if (inner >= 1f)
                    {
                        alpha = Mathf.InverseLerp(1f, 0.7f, outer) * 0.95f;
                    }
                    else
                    {
                        alpha = Mathf.InverseLerp(1f, 0f, inner) * 0.22f;
                    }

                    float edgeFade = Mathf.InverseLerp(1f, 0.84f, outer);
                    alpha *= Mathf.Clamp01(edgeFade + 0.2f);
                    pixels[index] = new Color(1f, 1f, 1f, Mathf.Clamp01(alpha));
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, width, height), new Vector2(0.2f, 0.5f), 64f);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(0.7f, 0.92f, 1f, 0.75f);
            Vector2 center = Application.isPlaying
                ? GetParryCenter()
                : (Vector2)transform.position + new Vector2(parryBoxOffset.x, parryBoxOffset.y);
            Gizmos.DrawWireCube(center, parryBoxSize);
        }
    }
}
