using System;
using RogueAction2D.CameraSystem;
using RogueAction2D.Combat;
using RogueAction2D.Inputs;
using RogueAction2D.Progression;
using UnityEngine;

namespace RogueAction2D.Player
{
    public sealed class PlayerArrowShooter : MonoBehaviour
    {
        [SerializeField] private KeyCode arrowKey = KeyCode.K;
        [SerializeField] private Transform muzzlePoint;
        [SerializeField] private PlayerMover mover;
        [SerializeField] private PlayerAttack lightAttack;
        [SerializeField] private PlayerChargedAttack chargedAttack;
        [SerializeField] private PlayerAbilityState abilityState;
        [SerializeField] private LayerMask targetLayers;
        [SerializeField] private float fireCooldown = 0.4f;
        [SerializeField] private float projectileSpeed = 18.5f;
        [SerializeField] private float projectileLifetime = 1.35f;
        [SerializeField] private int damage = 1;
        [SerializeField] private float knockbackForce = 6.2f;
        [SerializeField] private float cameraShake = 0.12f;
        [SerializeField] private float hitStopTimeScale = 0.06f;
        [SerializeField] private float hitStopDuration = 0.032f;
        [SerializeField] private float verticalOffset = 0.08f;

        private static Sprite _arrowSprite;
        private float _nextAvailableAt = -999f;

        public float CooldownRemaining => Mathf.Max(0f, _nextAvailableAt - Time.time);
        public float ReadyNormalized => fireCooldown <= 0.0001f ? 1f : 1f - Mathf.Clamp01(CooldownRemaining / fireCooldown);
        public bool IsReady => CooldownRemaining <= 0.0001f;

        public event Action<Vector3, float> ArrowFired;
        public event Action<Vector3, float> ArrowConnected;

        public void ResetCooldown()
        {
            _nextAvailableAt = -999f;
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

            if (chargedAttack == null)
            {
                chargedAttack = GetComponent<PlayerChargedAttack>();
            }

            if (abilityState == null)
            {
                abilityState = GetComponent<PlayerAbilityState>();
            }

            ApplyLegacyTuningIfNeeded();
        }

        private void Update()
        {
            if (!WasArrowPressedThisFrame())
            {
                return;
            }

            if (!CanFire())
            {
                return;
            }

            FireArrow();
        }

        private bool CanFire()
        {
            if (abilityState != null && !abilityState.IsUnlocked(PlayerAbility.ThreadArrow))
            {
                return false;
            }

            if (Time.time < _nextAvailableAt)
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

            if (chargedAttack != null && chargedAttack.IsPoseActive)
            {
                return false;
            }

            return true;
        }

        private void FireArrow()
        {
            _nextAvailableAt = Time.time + fireCooldown;

            float facing = ResolveFacingSign();
            Vector3 origin = muzzlePoint != null
                ? muzzlePoint.position + new Vector3(facing * 0.1f, verticalOffset, 0f)
                : transform.position + new Vector3(facing * 0.62f, verticalOffset, 0f);

            GameObject projectile = new("GretelArrow");
            projectile.transform.position = origin;
            projectile.transform.localScale = Vector3.one;

            SpriteRenderer renderer = projectile.AddComponent<SpriteRenderer>();
            renderer.sprite = GetArrowSprite();
            renderer.color = new Color(0.86f, 0.88f, 0.95f, 1f);
            renderer.sortingOrder = 12;
            renderer.flipX = facing < 0f;

            CircleCollider2D trigger = projectile.AddComponent<CircleCollider2D>();
            trigger.isTrigger = true;
            trigger.radius = 0.11f;

            Rigidbody2D body = projectile.AddComponent<Rigidbody2D>();
            body.gravityScale = 0f;
            body.freezeRotation = true;
            body.velocity = new Vector2(facing * projectileSpeed, 0f);

            TrailRenderer trail = projectile.AddComponent<TrailRenderer>();
            trail.time = 0.16f;
            trail.startWidth = 0.13f;
            trail.endWidth = 0.01f;
            trail.minVertexDistance = 0.02f;
            trail.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            trail.receiveShadows = false;
            trail.material = new Material(Shader.Find("Sprites/Default"));
            trail.startColor = new Color(0.95f, 0.86f, 0.72f, 0.86f);
            trail.endColor = new Color(0.95f, 0.86f, 0.72f, 0f);

            PlayerArrowProjectile arrow = projectile.AddComponent<PlayerArrowProjectile>();
            projectile.AddComponent<AutoDestroyOffscreen>();
            arrow.Configure(transform.root, targetLayers, damage, knockbackForce, projectileLifetime, hitStopTimeScale, hitStopDuration, cameraShake, HandleArrowConnected);

            ArrowFired?.Invoke(origin, facing);
        }

        private float ResolveFacingSign()
        {
            if (mover != null && Mathf.Abs(mover.FacingDirection.x) > 0.01f)
            {
                return mover.FacingDirection.x;
            }

            return transform.localScale.x < 0f ? -1f : 1f;
        }

        private bool WasArrowPressedThisFrame()
        {
            if (InputBindingManager.HasInstance)
            {
                return InputBindingManager.Instance.WasActionPressedThisFrame(ControllerAction.Arrow, arrowKey);
            }

            return Input.GetKeyDown(arrowKey) || Input.GetKeyDown(KeyCode.JoystickButton3);
        }

        private static Sprite GetArrowSprite()
        {
            if (_arrowSprite != null)
            {
                return _arrowSprite;
            }

            Texture2D texture = new(30, 12, TextureFormat.RGBA32, false);
            Color clear = new(0f, 0f, 0f, 0f);
            Color[] pixels = new Color[30 * 12];
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = clear;
            }

            Color shaft = new(0.78f, 0.67f, 0.45f, 1f);
            Color thread = new(0.95f, 0.82f, 0.7f, 1f);

            for (int x = 4; x < 20; x++)
            {
                for (int y = 5; y <= 6; y++)
                {
                    pixels[(y * 30) + x] = x < 8 ? shaft : Color.white;
                }
            }

            for (int x = 20; x < 29; x++)
            {
                int distance = x - 20;
                int top = Mathf.Max(1, 5 - distance);
                int bottom = Mathf.Min(10, 6 + distance);
                for (int y = top; y <= bottom; y++)
                {
                    pixels[(y * 30) + x] = Color.white;
                }
            }

            for (int x = 0; x < 6; x++)
            {
                pixels[(5 * 30) + x] = shaft;
                pixels[(6 * 30) + x] = shaft;
            }

            for (int x = 1; x < 5; x++)
            {
                pixels[(4 * 30) + x] = thread;
                pixels[(7 * 30) + x] = thread;
            }

            texture.SetPixels(pixels);
            texture.filterMode = FilterMode.Point;
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.Apply();
            _arrowSprite = Sprite.Create(texture, new Rect(0f, 0f, 30f, 12f), new Vector2(0.12f, 0.5f), 24f);
            return _arrowSprite;
        }

        private void HandleArrowConnected(Vector3 position, float direction)
        {
            ArrowConnected?.Invoke(position, direction);
        }

        private void ApplyLegacyTuningIfNeeded()
        {
            bool looksLegacy = Mathf.Approximately(fireCooldown, 0.52f)
                && Mathf.Approximately(projectileSpeed, 14.5f)
                && Mathf.Approximately(projectileLifetime, 1.6f)
                && Mathf.Approximately(knockbackForce, 5.1f)
                && Mathf.Approximately(cameraShake, 0.08f);

            if (!looksLegacy)
            {
                return;
            }

            fireCooldown = 0.4f;
            projectileSpeed = 18.5f;
            projectileLifetime = 1.35f;
            damage = 1;
            knockbackForce = 6.2f;
            cameraShake = 0.12f;
            hitStopTimeScale = 0.06f;
            hitStopDuration = 0.032f;
            verticalOffset = 0.08f;
        }
    }

    public sealed class PlayerArrowProjectile : MonoBehaviour
    {
        private Transform _ownerRoot;
        private LayerMask _targetLayers;
        private int _damage;
        private float _knockbackForce;
        private float _dieAt;
        private float _hitStopTimeScale;
        private float _hitStopDuration;
        private float _cameraShake;
        private Action<Vector3, float> _onHit;

        public void Configure(Transform ownerRoot, LayerMask targetLayers, int damage, float knockbackForce, float lifetime, float hitStopTimeScale, float hitStopDuration, float cameraShake, Action<Vector3, float> onHit)
        {
            _ownerRoot = ownerRoot;
            _targetLayers = targetLayers;
            _damage = damage;
            _knockbackForce = knockbackForce;
            _dieAt = Time.time + lifetime;
            _hitStopTimeScale = hitStopTimeScale;
            _hitStopDuration = hitStopDuration;
            _cameraShake = cameraShake;
            _onHit = onHit;
        }

        private void Update()
        {
            if (Time.time >= _dieAt)
            {
                Destroy(gameObject);
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            Transform otherRoot = other.attachedRigidbody != null ? other.attachedRigidbody.transform : other.transform;
            if (otherRoot == _ownerRoot)
            {
                return;
            }

            if ((_targetLayers.value != 0) && (((1 << other.gameObject.layer) & _targetLayers.value) == 0) && !other.isTrigger)
            {
                Destroy(gameObject);
                return;
            }

            if (otherRoot.GetComponent<PlayerHealthController>() != null)
            {
                return;
            }

            if (otherRoot.TryGetComponent(out IDamageable damageable))
            {
                damageable.TakeDamage(_damage);
                ApplyKnockback(otherRoot);
                HitStopController.Trigger(_hitStopTimeScale, _hitStopDuration);
                CameraFollow2D.Shake(_cameraShake);
                _onHit?.Invoke(transform.position, transform.right.x >= 0f ? 1f : -1f);
                Destroy(gameObject);
                return;
            }

            if (!other.isTrigger)
            {
                Destroy(gameObject);
            }
        }

        private void ApplyKnockback(Transform targetRoot)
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

            float direction = targetRoot.position.x >= transform.position.x ? 1f : -1f;
            targetBody.velocity = new Vector2(direction * _knockbackForce, Mathf.Max(targetBody.velocity.y, _knockbackForce * 0.18f));
        }
    }
}
