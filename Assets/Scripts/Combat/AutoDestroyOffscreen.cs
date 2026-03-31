using UnityEngine;

namespace RogueAction2D.Combat
{
    public sealed class AutoDestroyOffscreen : MonoBehaviour
    {
        [SerializeField] private float graceTime = 0.15f;
        [SerializeField] private float viewportMargin = 0.12f;

        private float _spawnedAt;

        private void Awake()
        {
            _spawnedAt = Time.time;
        }

        private void LateUpdate()
        {
            if (Time.time < _spawnedAt + graceTime)
            {
                return;
            }

            Camera camera = Camera.main;
            if (camera == null)
            {
                return;
            }

            Vector3 viewportPoint = camera.WorldToViewportPoint(transform.position);
            bool outOfBounds = viewportPoint.z < 0f
                || viewportPoint.x < -viewportMargin
                || viewportPoint.x > 1f + viewportMargin
                || viewportPoint.y < -viewportMargin
                || viewportPoint.y > 1f + viewportMargin;

            if (outOfBounds)
            {
                Destroy(gameObject);
            }
        }
    }
}
