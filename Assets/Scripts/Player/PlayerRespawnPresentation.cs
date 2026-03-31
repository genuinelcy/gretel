using UnityEngine;

namespace RogueAction2D.Player
{
    public sealed class PlayerRespawnPresentation : MonoBehaviour
    {
        private static PlayerRespawnPresentation _instance;

        private PlayerRespawnController _respawnController;
        private PlayerRespawnController _subscribedRespawnController;
        private float _fadeAlpha;
        private float _targetFadeAlpha;
        private float _storyFadeAlpha;
        private float _storyFadeUntil;
        private string _bannerText = string.Empty;
        private float _bannerUntil;
        private float _bannerAlpha;
        private GUIStyle _bannerStyle;
        private GUIStyle _bannerShadowStyle;

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            hideFlags = HideFlags.DontSave;
            DontDestroyOnLoad(gameObject);
        }

        private void Update()
        {
            if (_respawnController == null)
            {
                _respawnController = FindFirstObjectByType<PlayerRespawnController>();
            }

            RefreshSubscription();
            float storyTargetFade = Time.unscaledTime <= _storyFadeUntil ? _storyFadeAlpha : 0f;
            _fadeAlpha = Mathf.MoveTowards(_fadeAlpha, Mathf.Max(_targetFadeAlpha, storyTargetFade), Time.unscaledDeltaTime * 2.8f);
            float targetBannerAlpha = Time.unscaledTime <= _bannerUntil && !string.IsNullOrEmpty(_bannerText) ? 1f : 0f;
            _bannerAlpha = Mathf.MoveTowards(_bannerAlpha, targetBannerAlpha, Time.unscaledDeltaTime * 4.4f);
        }

        private void OnDestroy()
        {
            Unsubscribe();
        }

        private void OnGUI()
        {
            if (_fadeAlpha > 0.001f)
            {
                Color previous = GUI.color;
                GUI.color = new Color(0.02f, 0.04f, 0.06f, _fadeAlpha);
                GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
                GUI.color = previous;
            }

            if (Time.unscaledTime > _bannerUntil || string.IsNullOrEmpty(_bannerText))
            {
                return;
            }

            EnsureStyle();
            Rect backdrop = new(Screen.width * 0.5f - 220f, 42f, 440f, 54f);
            Color previousBannerColor = GUI.color;
            GUI.color = new Color(0.05f, 0.07f, 0.1f, _bannerAlpha * 0.88f);
            GUI.DrawTexture(backdrop, Texture2D.whiteTexture);
            GUI.color = previousBannerColor;

            Rect shadowRect = new(backdrop.x + 1f, backdrop.y + 1f, backdrop.width, backdrop.height);
            Rect rect = new(backdrop.x, backdrop.y, backdrop.width, backdrop.height);
            GUI.color = new Color(1f, 1f, 1f, _bannerAlpha);
            GUI.Label(shadowRect, _bannerText, _bannerShadowStyle);
            GUI.Label(rect, _bannerText, _bannerStyle);
            GUI.color = previousBannerColor;
        }

        public static void EnsureExists()
        {
            if (_instance != null)
            {
                return;
            }

            GameObject root = new("RespawnPresentation");
            root.AddComponent<PlayerRespawnPresentation>();
        }

        public static void ShowStoryBeat(string text, float duration = 2.4f, float fadeAlpha = 0.26f)
        {
            EnsureExists();
            if (_instance == null)
            {
                return;
            }

            _instance.ShowBanner(text, duration);
            _instance._storyFadeAlpha = Mathf.Clamp01(fadeAlpha);
            _instance._storyFadeUntil = Time.unscaledTime + Mathf.Max(0.4f, duration);
        }

        private void HandleRespawnStarted(float duration)
        {
            _targetFadeAlpha = 0.82f;
            ShowBanner("Essence scattered...", duration + 0.15f);
        }

        private void HandleRespawnCompleted()
        {
            _targetFadeAlpha = 0f;
            ShowBanner("Essence restored at checkpoint.", 1.4f);
        }

        private void HandleCheckpointRegistered(Vector3 _)
        {
            ShowBanner("Checkpoint attuned.", 1.5f);
        }

        private void ShowBanner(string text, float duration)
        {
            _bannerText = text;
            _bannerUntil = Time.unscaledTime + duration;
        }

        private void EnsureStyle()
        {
            if (_bannerStyle != null)
            {
                return;
            }

            _bannerStyle = new GUIStyle(GUI.skin.label);
            _bannerStyle.alignment = TextAnchor.MiddleCenter;
            _bannerStyle.fontSize = 20;
            _bannerStyle.fontStyle = FontStyle.Bold;
            _bannerStyle.normal.textColor = new Color(0.88f, 0.97f, 1f, 0.95f);

            _bannerShadowStyle = new GUIStyle(_bannerStyle);
            _bannerShadowStyle.normal.textColor = new Color(0.02f, 0.03f, 0.05f, 0.85f);
        }

        private void RefreshSubscription()
        {
            if (_subscribedRespawnController == _respawnController)
            {
                return;
            }

            Unsubscribe();
            _subscribedRespawnController = _respawnController;
            if (_subscribedRespawnController != null)
            {
                _subscribedRespawnController.RespawnStarted += HandleRespawnStarted;
                _subscribedRespawnController.RespawnCompleted += HandleRespawnCompleted;
                _subscribedRespawnController.CheckpointRegistered += HandleCheckpointRegistered;
            }
        }

        private void Unsubscribe()
        {
            if (_subscribedRespawnController == null)
            {
                return;
            }

            _subscribedRespawnController.RespawnStarted -= HandleRespawnStarted;
            _subscribedRespawnController.RespawnCompleted -= HandleRespawnCompleted;
            _subscribedRespawnController.CheckpointRegistered -= HandleCheckpointRegistered;
            _subscribedRespawnController = null;
        }
    }
}
