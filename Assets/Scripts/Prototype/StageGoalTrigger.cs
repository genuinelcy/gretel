using System.Collections;
using RogueAction2D.Player;
using RogueAction2D.Save;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RogueAction2D.Prototype
{
    [RequireComponent(typeof(Collider2D))]
    public sealed class StageGoalTrigger : MonoBehaviour
    {
        [SerializeField] private string goalId = "goal_prototype_end";
        [SerializeField] private string goalLabel = "Reach the shrine";
        [SerializeField] private string clearMessage = "Prototype clear. Next step: combat polish and animation.";
        [SerializeField] private string arrivalBannerText = "A threshold has been crossed.";
        [SerializeField] private float arrivalBannerDuration = 2.8f;
        [SerializeField] private float arrivalFadeAlpha = 0.28f;
        [SerializeField] private SpriteRenderer glowRenderer;
        [SerializeField] private string targetSceneName = string.Empty;
        [SerializeField] private Vector3 targetSceneSpawnPoint = Vector3.zero;
        [SerializeField] private float sceneTransitionDelay = 1.25f;
        [SerializeField] private string transitionMessage = string.Empty;

        private bool _triggered;
        private bool _isLoadingScene;

        public bool IsTriggered => _triggered;
        public string GoalLabel => goalLabel;
        public string ClearMessage => clearMessage;

        private void Reset()
        {
            Collider2D trigger = GetComponent<Collider2D>();
            trigger.isTrigger = true;
        }

        private void Awake()
        {
            if (SaveGameService.Instance != null && SaveGameService.Instance.IsGoalCleared(goalId))
            {
                _triggered = true;
            }
        }

        private void Update()
        {
            if (glowRenderer == null)
            {
                return;
            }

            float pulse = 0.7f + Mathf.PingPong(Time.time * 0.8f, 0.3f);
            glowRenderer.color = new Color(0.72f * pulse, 1f * pulse, 0.82f * pulse, 1f);
        }

        public void SetGlow(SpriteRenderer value)
        {
            glowRenderer = value;
        }

        public void ConfigureGoal(string label, string message)
        {
            if (!string.IsNullOrWhiteSpace(label))
            {
                goalLabel = label;
            }

            if (!string.IsNullOrWhiteSpace(message))
            {
                clearMessage = message;
            }
        }

        public void ConfigurePresentation(string configuredGoalId, string bannerText, float bannerDuration, float fadeAlpha)
        {
            if (!string.IsNullOrWhiteSpace(configuredGoalId))
            {
                goalId = configuredGoalId;
            }

            if (!string.IsNullOrWhiteSpace(bannerText))
            {
                arrivalBannerText = bannerText;
            }

            arrivalBannerDuration = Mathf.Max(1f, bannerDuration);
            arrivalFadeAlpha = Mathf.Clamp01(fadeAlpha);

            if (SaveGameService.Instance != null && SaveGameService.Instance.IsGoalCleared(goalId))
            {
                _triggered = true;
            }
        }

        public void ConfigureSceneTransition(string sceneName, Vector3 spawnPoint, float transitionDelay = 1.25f, string message = "")
        {
            targetSceneName = sceneName ?? string.Empty;
            targetSceneSpawnPoint = spawnPoint;
            sceneTransitionDelay = Mathf.Max(0.15f, transitionDelay);
            transitionMessage = message ?? string.Empty;

            // Scene door goals should remain reusable even if their goalId was
            // already written to the save file during a previous test run.
            if (!string.IsNullOrWhiteSpace(targetSceneName))
            {
                _triggered = false;
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_triggered || !other.TryGetComponent(out PlayerRespawnController _))
            {
                return;
            }

            _triggered = true;
            PlayerHudOverlay hud = FindFirstObjectByType<PlayerHudOverlay>();
            if (hud != null)
            {
                hud.ShowMessage(clearMessage, 4f);
            }

            PlayerRespawnPresentation.ShowStoryBeat(arrivalBannerText, arrivalBannerDuration, arrivalFadeAlpha);

            if (SaveGameService.Instance != null)
            {
                SaveGameService.Instance.MarkGoalCleared(goalId);
                if (!string.IsNullOrWhiteSpace(targetSceneName))
                {
                    SaveGameService.Instance.PrepareSceneTransition(targetSceneName, targetSceneSpawnPoint);
                }
                else
                {
                    SaveGameService.Instance.CaptureSceneStateAndSave();
                }
            }

            if (!string.IsNullOrWhiteSpace(targetSceneName) && !_isLoadingScene)
            {
                if (hud != null && !string.IsNullOrWhiteSpace(transitionMessage))
                {
                    hud.ShowMessage(transitionMessage, Mathf.Max(2f, sceneTransitionDelay + 0.9f));
                }

                StartCoroutine(LoadSceneAfterDelay());
            }
        }

        private IEnumerator LoadSceneAfterDelay()
        {
            _isLoadingScene = true;
            yield return new WaitForSecondsRealtime(sceneTransitionDelay);

            if (Application.CanStreamedLevelBeLoaded(targetSceneName))
            {
                SceneManager.LoadScene(targetSceneName);
            }
            else
            {
                Debug.LogWarning($"StageGoalTrigger could not load scene '{targetSceneName}'. Add it to Build Settings.");
            }
        }
    }
}
