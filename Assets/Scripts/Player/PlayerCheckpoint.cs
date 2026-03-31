using UnityEngine;

namespace RogueAction2D.Player
{
    public sealed class PlayerCheckpoint : MonoBehaviour
    {
        [SerializeField] private Vector3 offset = new(0f, 0.9f, 0f);
        [SerializeField] private SpriteRenderer checkpointGlow;

        private Vector3 _baseGlowScale = Vector3.one;
        private float _pulseTimer;

        public Vector3 SpawnPosition => transform.position + offset;
        public bool IsActive { get; private set; }

        private void Awake()
        {
            if (checkpointGlow != null)
            {
                _baseGlowScale = checkpointGlow.transform.localScale;
            }
        }

        private void Update()
        {
            if (checkpointGlow == null)
            {
                return;
            }

            float pulse = IsActive ? 1f + Mathf.Sin(Time.time * 4.8f) * 0.08f : 1f;
            float burst = _pulseTimer > 0f ? 1.45f : 1f;
            checkpointGlow.transform.localScale = _baseGlowScale * pulse * burst;
            _pulseTimer = Mathf.MoveTowards(_pulseTimer, 0f, Time.deltaTime * 2.5f);
        }

        public void SetCheckpointGlow(SpriteRenderer glow)
        {
            checkpointGlow = glow;
            if (checkpointGlow != null)
            {
                _baseGlowScale = checkpointGlow.transform.localScale;
            }
        }

        public void SetActiveVisual(bool isActive)
        {
            IsActive = isActive;
            if (isActive)
            {
                _pulseTimer = 0.18f;
            }

            if (checkpointGlow == null)
            {
                return;
            }

            checkpointGlow.color = isActive
                ? new Color(0.7f, 1f, 0.75f, 1f)
                : new Color(0.35f, 0.45f, 0.38f, 1f);
        }
    }
}
