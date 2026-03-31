using UnityEngine;

namespace RogueAction2D.Prototype
{
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class SimpleStageGate : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer[] visuals;
        [SerializeField] private BoxCollider2D gateCollider;
        [SerializeField] private bool startClosed;
        [SerializeField] private Color closedColor = new(0.32f, 0.95f, 1f, 0.95f);
        [SerializeField] private Color openColor = new(0.18f, 0.52f, 0.58f, 0.18f);
        [SerializeField] private float pulseSpeed = 4.8f;

        private bool _isClosed;

        public bool IsClosed => _isClosed;

        private void Awake()
        {
            if (gateCollider == null)
            {
                gateCollider = GetComponent<BoxCollider2D>();
            }

            SetClosed(startClosed);
        }

        private void Update()
        {
            if (visuals == null)
            {
                return;
            }

            float pulse = 0.85f + Mathf.PingPong(Time.time * pulseSpeed, 0.15f);
            for (int i = 0; i < visuals.Length; i++)
            {
                if (visuals[i] == null)
                {
                    continue;
                }

                Color baseColor = _isClosed ? closedColor : openColor;
                visuals[i].color = _isClosed
                    ? new Color(baseColor.r * pulse, baseColor.g * pulse, baseColor.b * pulse, baseColor.a)
                    : baseColor;
            }
        }

        public void SetClosed(bool isClosed)
        {
            _isClosed = isClosed;
            if (gateCollider != null)
            {
                gateCollider.enabled = isClosed;
            }

            if (visuals == null)
            {
                return;
            }

            for (int i = 0; i < visuals.Length; i++)
            {
                if (visuals[i] != null)
                {
                    visuals[i].enabled = isClosed;
                }
            }
        }

        public void Configure(BoxCollider2D collider2D, SpriteRenderer[] renderers)
        {
            gateCollider = collider2D;
            visuals = renderers;
        }

        public void SetPalette(Color closed, Color open)
        {
            closedColor = closed;
            openColor = open;
        }
    }
}
