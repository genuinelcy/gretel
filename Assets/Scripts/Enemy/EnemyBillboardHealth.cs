using RogueAction2D.Combat;
using UnityEngine;

namespace RogueAction2D.Enemy
{
    public sealed class EnemyBillboardHealth : MonoBehaviour
    {
        [SerializeField] private Health health;
        [SerializeField] private Vector3 offset = new(0f, 0.9f, 0f);
        [SerializeField] private Color fullColor = new(0.2f, 1f, 0.35f, 1f);
        [SerializeField] private Color emptyColor = new(1f, 0.25f, 0.25f, 1f);
        [SerializeField] private float width = 0.8f;

        private void OnDrawGizmos()
        {
            if (health == null || health.MaxHealth <= 0)
            {
                return;
            }

            float ratio = Mathf.Clamp01((float)health.CurrentHealth / health.MaxHealth);
            Vector3 center = transform.position + offset;

            Gizmos.color = new Color(0f, 0f, 0f, 0.6f);
            Gizmos.DrawCube(center, new Vector3(width, 0.12f, 0.01f));

            Gizmos.color = Color.Lerp(emptyColor, fullColor, ratio);
            Gizmos.DrawCube(
                center + Vector3.left * ((1f - ratio) * width * 0.5f),
                new Vector3(width * ratio, 0.08f, 0.01f));
        }
    }
}
