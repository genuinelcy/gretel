using RogueAction2D.Player;
using RogueAction2D.Save;
using UnityEngine;

namespace RogueAction2D.Progression
{
    [RequireComponent(typeof(Collider2D))]
    public sealed class AbilityShrine : MonoBehaviour
    {
        [SerializeField] private PlayerAbility ability = PlayerAbility.DoubleJump;
        [SerializeField] private string abilityName = "Double Jump";
        [SerializeField] private string unlockMessage = "Double Jump awakened.";
        [SerializeField] private SpriteRenderer shrineRenderer;
        [SerializeField] private SpriteRenderer glowRenderer;
        [SerializeField] private bool consumed;

        public PlayerAbility Ability => ability;
        public string AbilityName => abilityName;
        public bool IsConsumed => consumed;

        private void Awake()
        {
            if (TryGetComponent(out Collider2D trigger))
            {
                trigger.isTrigger = true;
            }
        }

        private void Update()
        {
            SyncConsumedFromAbilityState();
            UpdateVisual();
        }

        public void Configure(PlayerAbility configuredAbility, string configuredAbilityName, string configuredUnlockMessage, SpriteRenderer shrine, SpriteRenderer glow)
        {
            ability = configuredAbility;
            if (!string.IsNullOrWhiteSpace(configuredAbilityName))
            {
                abilityName = configuredAbilityName;
            }

            if (!string.IsNullOrWhiteSpace(configuredUnlockMessage))
            {
                unlockMessage = configuredUnlockMessage;
            }

            shrineRenderer = shrine;
            glowRenderer = glow;
            SyncConsumedFromAbilityState();
            UpdateVisual();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (consumed || !other.TryGetComponent(out PlayerAbilityState abilityState))
            {
                return;
            }

            if (abilityState.IsUnlocked(ability))
            {
                consumed = true;
                UpdateVisual();
                return;
            }

            abilityState.SetUnlocked(ability, true);
            consumed = true;
            UpdateVisual();

            PlayerHudOverlay hud = FindFirstObjectByType<PlayerHudOverlay>();
            if (hud != null)
            {
                hud.ShowMessage(unlockMessage, 3.2f);
            }

            SaveGameService.Instance?.CaptureSceneStateAndSave();
        }

        private void SyncConsumedFromAbilityState()
        {
            PlayerAbilityState abilityState = FindFirstObjectByType<PlayerAbilityState>();
            if (abilityState == null)
            {
                return;
            }

            consumed = consumed || abilityState.IsUnlocked(ability);
        }

        private void UpdateVisual()
        {
            if (shrineRenderer != null)
            {
                shrineRenderer.color = Color.Lerp(
                    shrineRenderer.color,
                    consumed ? new Color(0.28f, 0.32f, 0.38f, 1f) : new Color(0.48f, 0.52f, 0.58f, 1f),
                    Time.deltaTime * 8f);
            }

            if (glowRenderer != null)
            {
                float pulse = 0.78f + Mathf.PingPong(Time.time * 1.15f, 0.22f);
                Color targetColor = consumed
                    ? new Color(0.18f, 0.26f, 0.24f, 0.18f)
                    : new Color(0.78f * pulse, 0.95f * pulse, 1f * pulse, 0.88f);
                glowRenderer.color = Color.Lerp(glowRenderer.color, targetColor, Time.deltaTime * 8f);
            }
        }
    }
}
