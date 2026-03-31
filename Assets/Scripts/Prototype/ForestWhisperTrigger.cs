using RogueAction2D.Player;
using UnityEngine;

namespace RogueAction2D.Prototype
{
    [RequireComponent(typeof(Collider2D))]
    public sealed class ForestWhisperTrigger : MonoBehaviour
    {
        [SerializeField] private string whisperMessage = "Hansel left a warning here.";
        [SerializeField] private float displayDuration = 3.6f;
        [SerializeField] private bool oneShot = true;
        [SerializeField] private SpriteRenderer glyphRenderer;
        [SerializeField] private bool triggered;

        private void Awake()
        {
            if (TryGetComponent(out Collider2D trigger))
            {
                trigger.isTrigger = true;
            }
        }

        private void Update()
        {
            if (glyphRenderer == null)
            {
                return;
            }

            float pulse = 0.76f + Mathf.PingPong(Time.time * 0.85f, 0.24f);
            glyphRenderer.color = triggered
                ? new Color(0.34f, 0.14f, 0.14f, 0.28f)
                : new Color(0.94f * pulse, 0.62f * pulse, 0.48f * pulse, 0.72f);
        }

        public void Configure(string message, float duration, SpriteRenderer glyph, bool triggerOnce = true)
        {
            if (!string.IsNullOrWhiteSpace(message))
            {
                whisperMessage = message;
            }

            displayDuration = Mathf.Max(1f, duration);
            glyphRenderer = glyph;
            oneShot = triggerOnce;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.TryGetComponent(out PlayerRespawnController _))
            {
                return;
            }

            if (triggered && oneShot)
            {
                return;
            }

            triggered = true;
            PlayerHudOverlay hud = FindFirstObjectByType<PlayerHudOverlay>();
            if (hud != null)
            {
                hud.ShowMessage(whisperMessage, displayDuration);
            }
        }
    }
}
