using System;
using UnityEngine;

namespace RogueAction2D.Combat
{
    public sealed class Health : MonoBehaviour, IDamageable
    {
        [SerializeField] private int maxHealth = 3;
        [SerializeField] private bool destroyOnDeath = true;
        [SerializeField] private string entityLabel = "Entity";
        [SerializeField] private int flatDamageReduction;

        private int _currentHealth;
        private float _invulnerableUntil = -999f;

        public int CurrentHealth => _currentHealth;
        public int MaxHealth => maxHealth;
        public bool DestroyOnDeath => destroyOnDeath;
        public string EntityLabel => entityLabel;
        public bool IsTemporarilyInvulnerable => Time.time < _invulnerableUntil;

        public event Action<int, int> Damaged;
        public event Action Died;

        private void Awake()
        {
            _currentHealth = Mathf.Max(1, maxHealth);
        }

        public void RestoreFull()
        {
            _currentHealth = Mathf.Max(1, maxHealth);
        }

        public void SetCurrentHealth(int value)
        {
            _currentHealth = Mathf.Clamp(value, 0, Mathf.Max(1, maxHealth));
        }

        public void SetDestroyOnDeath(bool value)
        {
            destroyOnDeath = value;
        }

        public void SetMaxHealth(int value, bool restoreToFull = false)
        {
            maxHealth = Mathf.Max(1, value);
            _currentHealth = Mathf.Clamp(_currentHealth, 0, maxHealth);
            if (restoreToFull)
            {
                RestoreFull();
            }
        }

        public void SetDamageReduction(int value)
        {
            flatDamageReduction = Mathf.Max(0, value);
        }

        public void GrantTemporaryInvulnerability(float duration)
        {
            _invulnerableUntil = Mathf.Max(_invulnerableUntil, Time.time + Mathf.Max(0f, duration));
        }

        public void SetEntityLabel(string value)
        {
            entityLabel = string.IsNullOrWhiteSpace(value) ? "Entity" : value;
        }

        public void TakeDamage(int damage)
        {
            if (_currentHealth <= 0 || IsTemporarilyInvulnerable)
            {
                return;
            }

            int appliedDamage = Mathf.Max(0, damage - flatDamageReduction);
            if (appliedDamage == 0)
            {
                return;
            }

            _currentHealth = Mathf.Max(0, _currentHealth - appliedDamage);
            Damaged?.Invoke(_currentHealth, maxHealth);

            if (_currentHealth > 0)
            {
                return;
            }

            Died?.Invoke();

            if (destroyOnDeath)
            {
                Destroy(gameObject);
            }
        }
    }
}
