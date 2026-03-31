using RogueAction2D.Player;
using RogueAction2D.Save;
using UnityEngine;

namespace RogueAction2D.Prototype
{
    [RequireComponent(typeof(Collider2D))]
    public sealed class StoryBeatTrigger : MonoBehaviour
    {
        [SerializeField] private string storyBeatId = "story_beat_01";
        [SerializeField] private string requiredGoalId = string.Empty;
        [SerializeField] private string requiredStoryBeatId = string.Empty;
        [SerializeField] private string hudMessage = "Something in the dark has noticed Gretel.";
        [SerializeField] private float hudDuration = 3.4f;
        [SerializeField] private string bannerText = "A story beat stirs.";
        [SerializeField] private float bannerDuration = 2.8f;
        [SerializeField] private float fadeAlpha = 0.28f;
        [SerializeField] private bool persistInSave = true;
        [SerializeField] private bool oneShot = true;
        [SerializeField] private SpriteRenderer accentRenderer;
        [SerializeField] private Color idleAccentColor = new(1f, 0.44f, 0.28f, 0.45f);
        [SerializeField] private Color triggeredAccentColor = new(1f, 0.68f, 0.44f, 0.92f);

        private bool _triggered;

        public bool IsTriggered => _triggered;

        private void Awake()
        {
            if (TryGetComponent(out Collider2D trigger))
            {
                trigger.isTrigger = true;
            }

            if (persistInSave && SaveGameService.Instance != null && SaveGameService.Instance.IsStoryBeatTriggered(storyBeatId))
            {
                _triggered = true;
            }

            ApplyAccentState();
        }

        private void Update()
        {
            if (accentRenderer == null || _triggered)
            {
                return;
            }

            float pulse = 0.78f + Mathf.PingPong(Time.time * 0.9f, 0.22f);
            accentRenderer.color = idleAccentColor * pulse;
            accentRenderer.color = new Color(accentRenderer.color.r, accentRenderer.color.g, accentRenderer.color.b, idleAccentColor.a * pulse);
        }

        public void Configure(
            string configuredStoryBeatId,
            string configuredRequiredGoalId,
            string configuredRequiredStoryBeatId,
            string configuredHudMessage,
            float configuredHudDuration,
            string configuredBannerText,
            float configuredBannerDuration,
            float configuredFadeAlpha,
            SpriteRenderer configuredAccentRenderer = null,
            bool configuredPersistInSave = true,
            bool configuredOneShot = true)
        {
            if (!string.IsNullOrWhiteSpace(configuredStoryBeatId))
            {
                storyBeatId = configuredStoryBeatId;
            }

            requiredGoalId = configuredRequiredGoalId ?? string.Empty;
            requiredStoryBeatId = configuredRequiredStoryBeatId ?? string.Empty;

            if (!string.IsNullOrWhiteSpace(configuredHudMessage))
            {
                hudMessage = configuredHudMessage;
            }

            hudDuration = Mathf.Max(1f, configuredHudDuration);

            if (!string.IsNullOrWhiteSpace(configuredBannerText))
            {
                bannerText = configuredBannerText;
            }

            bannerDuration = Mathf.Max(1f, configuredBannerDuration);
            fadeAlpha = Mathf.Clamp01(configuredFadeAlpha);
            accentRenderer = configuredAccentRenderer;
            persistInSave = configuredPersistInSave;
            oneShot = configuredOneShot;

            if (persistInSave && SaveGameService.Instance != null && SaveGameService.Instance.IsStoryBeatTriggered(storyBeatId))
            {
                _triggered = true;
            }

            ApplyAccentState();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.TryGetComponent(out PlayerRespawnController _))
            {
                return;
            }

            if (_triggered && oneShot)
            {
                return;
            }

            if (!string.IsNullOrWhiteSpace(requiredGoalId) && (SaveGameService.Instance == null || !SaveGameService.Instance.IsGoalCleared(requiredGoalId)))
            {
                return;
            }

            if (!string.IsNullOrWhiteSpace(requiredStoryBeatId) && (SaveGameService.Instance == null || !SaveGameService.Instance.IsStoryBeatTriggered(requiredStoryBeatId)))
            {
                return;
            }

            _triggered = true;
            ApplyAccentState();

            PlayerHudOverlay hud = FindFirstObjectByType<PlayerHudOverlay>();
            if (hud != null)
            {
                hud.ShowMessage(hudMessage, hudDuration);
            }

            PlayerRespawnPresentation.ShowStoryBeat(bannerText, bannerDuration, fadeAlpha);

            if (persistInSave && SaveGameService.Instance != null)
            {
                SaveGameService.Instance.MarkStoryBeatTriggered(storyBeatId);
                SaveGameService.Instance.CaptureSceneStateAndSave();
            }
        }

        private void ApplyAccentState()
        {
            if (accentRenderer == null)
            {
                return;
            }

            accentRenderer.color = _triggered ? triggeredAccentColor : idleAccentColor;
        }
    }
}
