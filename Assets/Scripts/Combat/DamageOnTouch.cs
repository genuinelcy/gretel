using UnityEngine;
using RogueAction2D.Player;
using System.Collections.Generic;

namespace RogueAction2D.Combat
{
    public enum ContactDamageState
    {
        Passive,
        Alert,
        Attack
    }

    public sealed class DamageOnTouch : MonoBehaviour
    {
        [SerializeField] private int damage = 1;
        [SerializeField] private int alertDamage = 1;
        [SerializeField] private int attackDamage = 2;
        [SerializeField] private LayerMask targetLayers;
        [SerializeField] private bool playerTargetsOnly = true;
        [SerializeField] private float contactInterval = 0.45f;
        [SerializeField] private ContactDamageState activeState;

        private readonly Dictionary<int, float> _nextAllowedHitTimes = new();

        public ContactDamageState ActiveState => activeState;

        private void OnCollisionEnter2D(Collision2D collision)
        {
            TryDamage(collision.collider);
        }

        private void OnCollisionStay2D(Collision2D collision)
        {
            TryDamage(collision.collider);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            TryDamage(other);
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            TryDamage(other);
        }

        public void SetActiveState(ContactDamageState value)
        {
            activeState = value;
        }

        public void SetDamageProfile(int passiveDamage, int alertedDamage, int attackingDamage, float interval = -1f)
        {
            damage = Mathf.Max(0, passiveDamage);
            alertDamage = Mathf.Max(0, alertedDamage);
            attackDamage = Mathf.Max(0, attackingDamage);
            if (interval >= 0f)
            {
                contactInterval = interval;
            }
        }

        private void TryDamage(Collider2D other)
        {
            Transform ownRoot = transform.root;
            Transform otherRoot = other.attachedRigidbody != null ? other.attachedRigidbody.transform : other.transform;
            if (otherRoot == ownRoot)
            {
                return;
            }

            if (targetLayers.value != 0 && ((1 << other.gameObject.layer) & targetLayers.value) == 0)
            {
                return;
            }

            int rootId = otherRoot.gameObject.GetInstanceID();
            if (_nextAllowedHitTimes.TryGetValue(rootId, out float nextAllowedAt) && Time.time < nextAllowedAt)
            {
                return;
            }

            _nextAllowedHitTimes[rootId] = Time.time + contactInterval;
            int appliedDamage = GetDamageForState();
            if (appliedDamage <= 0)
            {
                return;
            }

            if (playerTargetsOnly)
            {
                if (otherRoot.TryGetComponent(out PlayerHealthController playerHealth))
                {
                    playerHealth.TakeDamage(appliedDamage);
                }

                return;
            }

            if (otherRoot.TryGetComponent(out IDamageable damageable))
            {
                damageable.TakeDamage(appliedDamage);
            }
        }

        private int GetDamageForState()
        {
            return activeState switch
            {
                ContactDamageState.Alert => alertDamage,
                ContactDamageState.Attack => attackDamage,
                _ => damage,
            };
        }
    }
}
