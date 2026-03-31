using RogueAction2D.Enemy;
using RogueAction2D.Player;
using RogueAction2D.Combat;
using RogueAction2D.Save;
using UnityEngine;

namespace RogueAction2D.Prototype
{
    [RequireComponent(typeof(Collider2D))]
    public sealed class ArenaEncounterTrigger : MonoBehaviour
    {
        [SerializeField] private SimpleStageGate stageGate;
        [SerializeField] private SimpleStageGate secondaryGate;
        [SerializeField] private Health[] trackedEnemies;
        [SerializeField] private GameObject[] activationTargets;
        [SerializeField] private string encounterId = "encounter_intro_lane";
        [SerializeField] private string objectiveLabel = "Hold the grove";
        [SerializeField] private string startMessage = "Enemies sensed you. Defeat them to open the path.";
        [SerializeField] private string clearMessage = "Path opened. Move to the shrine.";
        [SerializeField] private string alertBannerText = string.Empty;
        [SerializeField] private float alertBannerDuration = 2.6f;
        [SerializeField] private float alertFadeAlpha = 0.44f;
        [SerializeField] private bool alwaysReplayEncounter;

        private void Awake()
        {
            if (!alwaysReplayEncounter && SaveGameService.Instance != null && SaveGameService.Instance.IsEncounterCleared(encounterId))
            {
                _started = true;
                _cleared = true;
                SetGatesClosed(false);
                ApplyActivationTargets(false);
            }
        }

        private bool _started;
        private bool _cleared;

        public bool HasStarted => _started;
        public bool IsCleared => _cleared;
        public string EncounterId => encounterId;
        public string ObjectiveLabel => objectiveLabel;
        public string StartMessage => startMessage;
        public string ClearMessage => clearMessage;
        public string AlertBannerText => alertBannerText;
        public int TotalEnemies => trackedEnemies != null ? trackedEnemies.Length : 0;
        public int RemainingEnemies
        {
            get
            {
                if (trackedEnemies == null)
                {
                    return 0;
                }

                int remaining = 0;
                for (int i = 0; i < trackedEnemies.Length; i++)
                {
                    if (trackedEnemies[i] != null)
                    {
                        remaining++;
                    }
                }

                return remaining;
            }
        }

        public bool HasSingleTrackedEnemy => trackedEnemies != null && trackedEnemies.Length == 1;
        public int PrimaryEnemyCurrentHealth
        {
            get
            {
                if (trackedEnemies == null || trackedEnemies.Length == 0 || trackedEnemies[0] == null)
                {
                    return 0;
                }

                return trackedEnemies[0].CurrentHealth;
            }
        }

        public int PrimaryEnemyMaxHealth
        {
            get
            {
                if (trackedEnemies == null || trackedEnemies.Length == 0 || trackedEnemies[0] == null)
                {
                    return 0;
                }

                return trackedEnemies[0].MaxHealth;
            }
        }

        private void Reset()
        {
            Collider2D trigger = GetComponent<Collider2D>();
            trigger.isTrigger = true;
        }

        private void Update()
        {
            if (!_started || _cleared)
            {
                return;
            }

            for (int i = 0; i < trackedEnemies.Length; i++)
            {
                if (trackedEnemies[i] != null)
                {
                    return;
                }
            }

            _cleared = true;
            SetGatesClosed(false);
            ApplyActivationTargets(false);

            if (SaveGameService.Instance != null)
            {
                SaveGameService.Instance.MarkEncounterCleared(encounterId);
                SaveGameService.Instance.CaptureSceneStateAndSave();
            }

            PlayerHudOverlay hud = FindFirstObjectByType<PlayerHudOverlay>();
            if (hud != null)
            {
                hud.ShowMessage(clearMessage, 3f);
            }
        }

        public void Configure(
            SimpleStageGate gate,
            Health[] enemies,
            string configuredEncounterId = null,
            string configuredObjectiveLabel = null,
            string configuredStartMessage = null,
            string configuredClearMessage = null,
            SimpleStageGate configuredSecondaryGate = null,
            GameObject[] configuredActivationTargets = null,
            string configuredAlertBannerText = null,
            float configuredAlertBannerDuration = 2.6f,
            float configuredAlertFadeAlpha = 0.44f,
            bool configuredAlwaysReplayEncounter = false)
        {
            stageGate = gate;
            trackedEnemies = enemies;
            secondaryGate = configuredSecondaryGate;
            alwaysReplayEncounter = configuredAlwaysReplayEncounter;
            if (configuredActivationTargets != null)
            {
                activationTargets = configuredActivationTargets;
            }

            if (!string.IsNullOrWhiteSpace(configuredEncounterId))
            {
                encounterId = configuredEncounterId;
            }

            if (!string.IsNullOrWhiteSpace(configuredObjectiveLabel))
            {
                objectiveLabel = configuredObjectiveLabel;
            }

            if (!string.IsNullOrWhiteSpace(configuredStartMessage))
            {
                startMessage = configuredStartMessage;
            }

            if (!string.IsNullOrWhiteSpace(configuredClearMessage))
            {
                clearMessage = configuredClearMessage;
            }

            if (!string.IsNullOrWhiteSpace(configuredAlertBannerText))
            {
                alertBannerText = configuredAlertBannerText;
            }

            alertBannerDuration = Mathf.Max(1f, configuredAlertBannerDuration);
            alertFadeAlpha = Mathf.Clamp01(configuredAlertFadeAlpha);

            if (alwaysReplayEncounter)
            {
                _started = false;
                _cleared = false;
                SetGatesClosed(false);
                ApplyActivationTargets(false);
                return;
            }

            if (!alwaysReplayEncounter && SaveGameService.Instance != null && SaveGameService.Instance.IsEncounterCleared(encounterId))
            {
                _started = true;
                _cleared = true;
                SetGatesClosed(false);
                ApplyActivationTargets(false);
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            TryStartEncounter(other);
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            TryStartEncounter(other);
        }

        private void SetGatesClosed(bool closed)
        {
            if (stageGate != null)
            {
                stageGate.SetClosed(closed);
            }

            if (secondaryGate != null)
            {
                secondaryGate.SetClosed(closed);
            }
        }

        private void ApplyActivationTargets(bool active)
        {
            if (activationTargets == null)
            {
                return;
            }

            for (int i = 0; i < activationTargets.Length; i++)
            {
                GameObject target = activationTargets[i];
                if (target == null)
                {
                    continue;
                }

                target.SetActive(true);
                target.BroadcastMessage("SetEncounterActive", active, SendMessageOptions.DontRequireReceiver);
            }
        }

        private void TryStartEncounter(Collider2D other)
        {
            if (_started || !other.TryGetComponent(out PlayerRespawnController _))
            {
                return;
            }

            _started = true;
            _cleared = false;
            ApplyActivationTargets(true);
            SetGatesClosed(true);

            PlayerHudOverlay hud = FindFirstObjectByType<PlayerHudOverlay>();
            if (hud != null)
            {
                hud.ShowMessage(startMessage, 3f);
            }

            if (!string.IsNullOrWhiteSpace(alertBannerText))
            {
                PlayerRespawnPresentation.ShowStoryBeat(alertBannerText, alertBannerDuration, alertFadeAlpha);
            }
        }
    }
}
