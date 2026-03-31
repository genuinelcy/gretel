using RogueAction2D.Combat;
using UnityEngine;
using System;

namespace RogueAction2D.Player
{
    [RequireComponent(typeof(Health))]
    public sealed class PlayerHealthController : MonoBehaviour, IDamageable
    {
        [SerializeField] private Health health;
        [SerializeField] private PlayerMover mover;
        [SerializeField] private PlayerParry parry;
        [SerializeField] private SpriteRenderer bodyRenderer;
        [SerializeField] private float invulnerabilityDuration = 1f;
        [SerializeField] private float knockbackForce = 10f;
        [SerializeField] private float fatalFallY = -8f;

        private float _invulnerableUntil = -999f;
        private bool _isDead;

        public Health Health => health;
        public bool IsInvulnerable => Time.time < _invulnerableUntil;
        public bool IsDead => _isDead;

        public event Action<int, int> HealthChanged;
        public event Action<int, int> TookDamage;
        public event Action Respawned;
        public event Action Died;

        private void Awake()
        {
            if (health == null)
            {
                health = GetComponent<Health>();
            }

            if (mover == null)
            {
                mover = GetComponent<PlayerMover>();
            }

            if (parry == null)
            {
                parry = GetComponent<PlayerParry>();
            }

            if (health != null)
            {
                // The player should respawn, not be destroyed like enemies.
                health.SetDestroyOnDeath(false);
            }
        }

        private void Reset()
        {
            health = GetComponent<Health>();
            mover = GetComponent<PlayerMover>();
            parry = GetComponent<PlayerParry>();
        }

        private void Update()
        {
            if (_isDead)
            {
                return;
            }

            if (transform.position.y <= fatalFallY)
            {
                ForceKill();
            }

            if (bodyRenderer != null && health.CurrentHealth > 0)
            {
                float flash = IsInvulnerable ? Mathf.PingPong(Time.time * 12f, 1f) : 1f;
                Color color = bodyRenderer.color;
                color.a = Mathf.Lerp(0.35f, 1f, flash);
                bodyRenderer.color = color;
            }
        }

        private void OnEnable()
        {
            if (health != null)
            {
                health.Died += HandleDeath;
                health.Damaged += HandleDamaged;
            }
        }

        private void OnDisable()
        {
            if (health != null)
            {
                health.Died -= HandleDeath;
                health.Damaged -= HandleDamaged;
            }
        }

        public void TakeDamage(int damage)
        {
            if (_isDead || IsInvulnerable)
            {
                return;
            }

            if (parry != null && parry.TryBlockIncomingHit())
            {
                return;
            }

            health.TakeDamage(damage);
            _invulnerableUntil = Time.time + invulnerabilityDuration;
            TookDamage?.Invoke(health.CurrentHealth, health.MaxHealth);

            if (mover == null || mover.Body == null)
            {
                return;
            }

            float horizontalPush = -Mathf.Sign(mover.FacingDirection.x);
            if (Mathf.Abs(horizontalPush) < 0.01f)
            {
                horizontalPush = -1f;
            }

            mover.Body.velocity = new Vector2(horizontalPush * knockbackForce, knockbackForce * 0.6f);
        }

        public void RestoreFull()
        {
            if (health == null)
            {
                return;
            }

            health.RestoreFull();
            _isDead = false;
            _invulnerableUntil = Time.time + 0.5f;
            HealthChanged?.Invoke(health.CurrentHealth, health.MaxHealth);
            Respawned?.Invoke();
        }

        public void ForceKill()
        {
            if (_isDead)
            {
                return;
            }

            health.SetCurrentHealth(0);
            HandleDeath();
        }

        private void HandleDeath()
        {
            _isDead = true;
            Died?.Invoke();
            SendMessage(nameof(PlayerRespawnController.HandlePlayerDeath), SendMessageOptions.DontRequireReceiver);
        }

        private void HandleDamaged(int current, int max)
        {
            HealthChanged?.Invoke(current, max);
        }
    }
}
