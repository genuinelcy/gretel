using RogueAction2D.Progression;
using RogueAction2D.Prototype;
using RogueAction2D.Save;
using RogueAction2D.Inputs;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RogueAction2D.Player
{
    public sealed class PlayerHudOverlay : MonoBehaviour
    {
        public static PlayerHudOverlay Instance { get; private set; }

        private PlayerHealthController _playerHealth;
        private PlayerRespawnController _respawnController;
        private PlayerMover _playerMover;
        private PlayerArrowShooter _playerArrowShooter;
        private PlayerChargedAttack _playerChargedAttack;
        private PlayerAbilityState _abilityState;
        private InputBindingManager _inputBindingManager;
        private AbilityShrine _abilityShrine;
        private ArenaEncounterTrigger _encounterTrigger;
        private StageGoalTrigger _goalTrigger;
        private string _statusText = "Follow Hansel's marks, survive the hunt, and reach the Second Step relic.";
        private float _statusUntil;
        private string _itemDialogTitle;
        private string _itemDialogCategory;
        private string _itemDialogFlavor;
        private string _itemDialogEffect;
        private bool _itemDialogPersistent;
        private float _itemDialogUntil = -999f;
        private Color _itemDialogAccent = new(0.85f, 0.76f, 0.58f, 1f);
        private PlayerHealthController _subscribedHealth;
        private PlayerRespawnController _subscribedRespawn;

        private GUIStyle _titleStyle;
        private GUIStyle _subtitleStyle;
        private GUIStyle _bodyStyle;
        private GUIStyle _chipStyle;
        private GUIStyle _tinyStyle;
        private GUIStyle _itemDialogTitleStyle;
        private GUIStyle _itemDialogFlavorStyle;
        private GUIStyle _itemDialogEffectStyle;
        private GUIStyle _itemDialogTagStyle;
        private GUIStyle _itemDialogCaptionStyle;
        private Texture2D _whiteTexture;
        private Font _localizedFont;

        private void Awake()
        {
            Instance = this;
            hideFlags = HideFlags.DontSave;
        }

        private void Update()
        {
            if (_playerHealth == null)
            {
                _playerHealth = FindFirstObjectByType<PlayerHealthController>();
            }

            if (_respawnController == null)
            {
                _respawnController = FindFirstObjectByType<PlayerRespawnController>();
            }

            if (_playerMover == null)
            {
                _playerMover = FindFirstObjectByType<PlayerMover>();
            }

            if (_playerArrowShooter == null)
            {
                _playerArrowShooter = FindFirstObjectByType<PlayerArrowShooter>();
            }

            if (_playerChargedAttack == null)
            {
                _playerChargedAttack = FindFirstObjectByType<PlayerChargedAttack>();
            }

            if (_abilityState == null)
            {
                _abilityState = FindFirstObjectByType<PlayerAbilityState>();
            }

            if (_inputBindingManager == null)
            {
                _inputBindingManager = InputBindingManager.Instance;
            }

            if (_abilityShrine == null)
            {
                _abilityShrine = FindFirstObjectByType<AbilityShrine>();
            }

            _encounterTrigger = ResolveEncounterTrigger();
            _goalTrigger = ResolveGoalTrigger();

            RefreshSubscriptions();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }

            UnsubscribeAll();
        }

        private void OnGUI()
        {
            EnsureStyles();

            DrawPlayerPanel();
            DrawAbilityPanel();
            DrawObjectivePanel();
            DrawEncounterPanel();
            DrawItemDialog();
        }

        public void ShowMessage(string message, float duration = 2f)
        {
            _statusText = message;
            _statusUntil = Time.unscaledTime + duration;
        }

        public void ShowItemDialog(string title, string categoryLabel, string flavorText, string effectText, Color accentColor, bool persistentEffect, float duration = 2f)
        {
            _itemDialogTitle = title;
            _itemDialogCategory = categoryLabel;
            _itemDialogFlavor = flavorText;
            _itemDialogEffect = effectText;
            _itemDialogAccent = accentColor;
            _itemDialogPersistent = persistentEffect;
            _itemDialogUntil = Time.unscaledTime + Mathf.Max(2f, duration);
        }

        private void DrawPlayerPanel()
        {
            Rect panel = new(18f, 18f, 330f, 206f);
            DrawFramedPanel(panel, new Color(0.05f, 0.07f, 0.1f, 0.92f), new Color(0.54f, 0.14f, 0.17f, 0.96f));
            GUILayout.BeginArea(new Rect(panel.x + 14f, panel.y + 10f, panel.width - 28f, panel.height - 20f));
            GUILayout.Label(BuildSceneTitle(), _titleStyle);
            GUILayout.Label("Gretel", _subtitleStyle);
            GUILayout.Space(10f);
            GUILayout.Label(BuildHeartText(), _bodyStyle);
            DrawMeter(new Rect(4f, 58f, 214f, 13f), GetHealthNormalized(), new Color(0.76f, 0.18f, 0.22f, 1f), new Color(0.25f, 0.09f, 0.11f, 1f));
            GUILayout.Space(22f);
            GUILayout.Label(BuildDashText(), _bodyStyle);
            DrawMeter(new Rect(4f, 98f, 214f, 11f), _playerMover != null ? _playerMover.DashReadyNormalized : 0f, new Color(0.48f, 0.84f, 0.93f, 1f), new Color(0.12f, 0.2f, 0.25f, 1f));
            GUILayout.Space(18f);
            GUILayout.Label(BuildArrowText(), _bodyStyle);
            DrawMeter(new Rect(4f, 136f, 214f, 11f), _playerArrowShooter != null ? _playerArrowShooter.ReadyNormalized : 0f, new Color(0.92f, 0.8f, 0.45f, 1f), new Color(0.27f, 0.21f, 0.08f, 1f));
            GUILayout.Space(18f);
            GUILayout.Label(BuildChargedText(), _bodyStyle);
            DrawMeter(new Rect(4f, 174f, 214f, 11f), GetChargedReadyNormalized(), new Color(0.92f, 0.48f, 0.34f, 1f), new Color(0.28f, 0.1f, 0.08f, 1f));
            GUILayout.EndArea();
        }

        private void DrawAbilityPanel()
        {
            Rect panel = new(Screen.width - 254f, 18f, 236f, 182f);
            DrawFramedPanel(panel, new Color(0.05f, 0.07f, 0.1f, 0.88f), new Color(0.18f, 0.3f, 0.23f, 0.95f));
            GUILayout.BeginArea(new Rect(panel.x + 14f, panel.y + 10f, panel.width - 28f, panel.height - 20f));
            GUILayout.Label("Abilities", _titleStyle);
            GUILayout.Label("Movement & combat", _subtitleStyle);
            GUILayout.Space(8f);
            DrawAbilityRow("Dash", _abilityState == null || _abilityState.IsUnlocked(PlayerAbility.Dash));
            DrawAbilityRow("Double Jump", _abilityState != null && _abilityState.IsUnlocked(PlayerAbility.DoubleJump));
            DrawAbilityRow("Thread Arrow", _abilityState != null && _abilityState.IsUnlocked(PlayerAbility.ThreadArrow));
            DrawAbilityRow("Charged Thrust", _abilityState != null && _abilityState.IsUnlocked(PlayerAbility.ChargedThrust));
            GUILayout.Space(8f);
            GUILayout.Label(BuildControlHint(), _tinyStyle);
            GUILayout.EndArea();
        }

        private void DrawObjectivePanel()
        {
            float width = Mathf.Min(460f, Screen.width - 36f);
            Rect panel = new(18f, Screen.height - 114f, width, 92f);
            DrawFramedPanel(panel, new Color(0.05f, 0.06f, 0.09f, 0.9f), new Color(0.28f, 0.3f, 0.38f, 0.96f));
            GUILayout.BeginArea(new Rect(panel.x + 16f, panel.y + 10f, panel.width - 32f, panel.height - 20f));
            GUILayout.Label(BuildObjectiveTitle(), _titleStyle);
            GUILayout.Label(BuildObjectiveText(), _bodyStyle);
            GUILayout.Space(6f);
            GUILayout.Label(BuildObjectiveHint(), _tinyStyle);
            GUILayout.EndArea();
        }

        private void DrawEncounterPanel()
        {
            if (_encounterTrigger == null || !_encounterTrigger.HasStarted || _encounterTrigger.IsCleared)
            {
                return;
            }

            Rect panel = new(Screen.width * 0.5f - 132f, 18f, 264f, 74f);
            DrawFramedPanel(panel, new Color(0.08f, 0.07f, 0.05f, 0.86f), new Color(0.84f, 0.44f, 0.22f, 0.96f));
            GUILayout.BeginArea(new Rect(panel.x + 14f, panel.y + 10f, panel.width - 28f, panel.height - 18f));
            GUILayout.Label(_encounterTrigger.ObjectiveLabel, _titleStyle);
            GUILayout.Label(BuildEncounterProgressText(), _bodyStyle);
            DrawMeter(new Rect(4f, 42f, panel.width - 40f, 11f), GetEncounterNormalized(), new Color(0.92f, 0.66f, 0.3f, 1f), new Color(0.25f, 0.14f, 0.08f, 1f));
            GUILayout.EndArea();
        }

        private void DrawItemDialog()
        {
            if (Time.unscaledTime > _itemDialogUntil || string.IsNullOrWhiteSpace(_itemDialogTitle))
            {
                return;
            }

            float width = Mathf.Min(640f, Screen.width - 80f);
            float height = 286f;
            Rect panel = new(Screen.width - width - 28f, (Screen.height - height) * 0.5f, width, height);
            DrawRect(new Rect(panel.x - 18f, panel.y - 18f, panel.width + 36f, panel.height + 36f), new Color(0f, 0f, 0f, 0.26f));
            DrawFramedPanel(panel, new Color(0.07f, 0.05f, 0.08f, 0.96f), _itemDialogAccent);

            Rect accentBlock = new(panel.x + 22f, panel.y + 26f, 104f, 104f);
            DrawRect(accentBlock, new Color(_itemDialogAccent.r, _itemDialogAccent.g, _itemDialogAccent.b, 0.18f));
            DrawRect(new Rect(accentBlock.x + 18f, accentBlock.y + 18f, 60f, 60f), new Color(_itemDialogAccent.r, _itemDialogAccent.g, _itemDialogAccent.b, 0.84f));
            DrawRect(new Rect(panel.x + 22f, panel.y + 146f, panel.width - 44f, 3f), _itemDialogAccent);

            GUI.Label(new Rect(panel.x + 142f, panel.y + 24f, panel.width - 164f, 22f), _itemDialogPersistent ? "유물 획득" : "숲에서 발견함", _itemDialogCaptionStyle);
            GUI.Label(new Rect(panel.x + 142f, panel.y + 46f, panel.width - 164f, 36f), _itemDialogTitle, _itemDialogTitleStyle);

            float tagWidth = Mathf.Min(150f, panel.width - 186f);
            Rect categoryChip = new(panel.x + 142f, panel.y + 92f, tagWidth, 28f);
            DrawRect(categoryChip, new Color(_itemDialogAccent.r, _itemDialogAccent.g, _itemDialogAccent.b, 0.16f));
            GUI.Label(new Rect(categoryChip.x + 10f, categoryChip.y + 4f, categoryChip.width - 20f, 20f), _itemDialogCategory, _itemDialogTagStyle);

            Rect persistentChip = new(categoryChip.xMax + 12f, categoryChip.y, Mathf.Min(138f, panel.xMax - categoryChip.xMax - 34f), 28f);
            if (_itemDialogPersistent)
            {
                DrawRect(persistentChip, new Color(0.84f, 0.62f, 0.28f, 0.14f));
                GUI.Label(new Rect(persistentChip.x + 10f, persistentChip.y + 4f, persistentChip.width - 20f, 20f), "영구 효과", _itemDialogTagStyle);
            }
            else
            {
                DrawRect(persistentChip, new Color(0.58f, 0.72f, 0.86f, 0.12f));
                GUI.Label(new Rect(persistentChip.x + 10f, persistentChip.y + 4f, persistentChip.width - 20f, 20f), "즉시 효과", _itemDialogTagStyle);
            }

            GUI.Label(new Rect(panel.x + 22f, panel.y + 160f, panel.width - 44f, 58f), _itemDialogFlavor, _itemDialogFlavorStyle);
            DrawRect(new Rect(panel.x + 22f, panel.y + 224f, panel.width - 44f, 42f), new Color(0.1f, 0.09f, 0.08f, 0.86f));
            GUI.Label(new Rect(panel.x + 34f, panel.y + 232f, panel.width - 68f, 30f), _itemDialogEffect, _itemDialogEffectStyle);
        }

        private string BuildHeartText()
        {
            if (_playerHealth == null || _playerHealth.Health == null)
            {
                return "Health syncing...";
            }

            int current = _playerHealth.Health.CurrentHealth;
            int max = _playerHealth.Health.MaxHealth;
            return $"Health  {current}/{max}";
        }

        private string BuildDashText()
        {
            if (_playerMover == null)
            {
                return "Dash syncing...";
            }

            if (_abilityState != null && !_abilityState.IsUnlocked(PlayerAbility.Dash))
            {
                return "Dash locked";
            }

            if (_playerMover.DashCooldownRemaining <= 0.001f)
            {
                return "Dash ready";
            }

            int percent = Mathf.RoundToInt(_playerMover.DashReadyNormalized * 100f);
            return $"Dash recharging  {percent}%";
        }

        private string BuildArrowText()
        {
            if (_playerArrowShooter == null)
            {
                return "Thread arrow syncing...";
            }

            if (_abilityState != null && !_abilityState.IsUnlocked(PlayerAbility.ThreadArrow))
            {
                return "Thread arrow locked";
            }

            if (_playerArrowShooter.CooldownRemaining <= 0.001f)
            {
                return "Thread arrow ready";
            }

            int percent = Mathf.RoundToInt(_playerArrowShooter.ReadyNormalized * 100f);
            return $"Thread arrow steadying  {percent}%";
        }

        private string BuildChargedText()
        {
            if (_playerChargedAttack == null)
            {
                return "Charged thrust syncing...";
            }

            if (_abilityState != null && !_abilityState.IsUnlocked(PlayerAbility.ChargedThrust))
            {
                return "Charged thrust locked";
            }

            if (_playerChargedAttack.IsCharging)
            {
                int chargePercent = Mathf.RoundToInt(_playerChargedAttack.ChargeProgressNormalized * 100f);
                return $"Charging thrust  {chargePercent}%";
            }

            if (_playerChargedAttack.CooldownRemaining <= 0.001f)
            {
                return "Charged thrust ready";
            }

            int percent = Mathf.RoundToInt(_playerChargedAttack.ReadyNormalized * 100f);
            return $"Charged thrust recovering  {percent}%";
        }

        private float GetChargedReadyNormalized()
        {
            if (_playerChargedAttack == null)
            {
                return 0f;
            }

            if (_playerChargedAttack.IsCharging)
            {
                return _playerChargedAttack.ChargeProgressNormalized;
            }

            return _playerChargedAttack.ReadyNormalized;
        }

        private string BuildControlHint()
        {
            if (_inputBindingManager == null)
            {
                return "ESC Settings  Pad: LS/D-pad move  A jump  B parry  LB dash  X attack  Y arrow  R1 charge";
            }

            return $"ESC Settings  Pad: LS/D-pad move  {_inputBindingManager.GetActionLabel(ControllerAction.Jump)} jump  {_inputBindingManager.GetActionLabel(ControllerAction.Parry)} parry  {_inputBindingManager.GetActionLabel(ControllerAction.Dash)} dash  {_inputBindingManager.GetActionLabel(ControllerAction.Attack)} attack  {_inputBindingManager.GetActionLabel(ControllerAction.Arrow)} arrow  {_inputBindingManager.GetActionLabel(ControllerAction.ChargedAttack)} charge";
        }

        private string BuildSceneTitle()
        {
            string sceneName = SceneManager.GetActiveScene().name;
            return sceneName switch
            {
                "ForestIntro" => "Thornwood Verge",
                "CrookedCottageInterior" => "Crooked Cottage",
                "RitualCellar" => "Ritual Cellar",
                "CombatSandbox" => "Bramble Grove",
                _ => "Gretel"
            };
        }

        private string BuildObjectiveTitle()
        {
            if (_encounterTrigger != null && _encounterTrigger.HasStarted && !_encounterTrigger.IsCleared)
            {
                return _encounterTrigger.ObjectiveLabel;
            }

            if (ShouldShowUpcomingCageKeeperEncounter())
            {
                return "Face the Cage Keeper";
            }

            if (ShouldShowUpcomingOvenMatronEncounter())
            {
                return "Face the Oven Matron";
            }

            if (_goalTrigger != null && _goalTrigger.IsTriggered)
            {
                return SceneManager.GetActiveScene().name == "ForestIntro"
                    ? BuildForestCompletionTitle()
                    : SceneManager.GetActiveScene().name == "CrookedCottageInterior"
                        ? "Hansel's Iron Grate"
                    : SceneManager.GetActiveScene().name == "RitualCellar"
                        ? "The Red Stair"
                    : "Route Complete";
            }

            if (SceneManager.GetActiveScene().name == "ForestIntro" && _abilityState != null && _abilityState.IsUnlocked(PlayerAbility.DoubleJump) && _goalTrigger != null && !_goalTrigger.IsTriggered)
            {
                return "Cross the cage walk";
            }

            if (_abilityShrine != null && !_abilityShrine.IsConsumed)
            {
                return _abilityShrine.AbilityName;
            }

            if (_goalTrigger != null)
            {
                return _goalTrigger.GoalLabel;
            }

            return "Current Objective";
        }

        private string BuildObjectiveText()
        {
            if (Time.unscaledTime <= _statusUntil)
            {
                return _statusText;
            }

            if (_encounterTrigger != null && _encounterTrigger.HasStarted && !_encounterTrigger.IsCleared)
            {
                return BuildEncounterObjectiveText();
            }

            if (ShouldShowUpcomingCageKeeperEncounter())
            {
                return "Hansel is close enough to hear. The Cage Keeper stands between Gretel and the crooked door, guarding the yard with chains, lantern fire, and rushes.";
            }

            if (ShouldShowUpcomingOvenMatronEncounter())
            {
                return "The oven room beyond the pantry has opened. Something vast is breathing in the ash chamber, and Hansel's voice carries from somewhere behind the iron grate.";
            }

            if (_goalTrigger != null && _goalTrigger.IsTriggered)
            {
                return SceneManager.GetActiveScene().name == "ForestIntro"
                    ? BuildForestCompletionText()
                    : SceneManager.GetActiveScene().name == "CrookedCottageInterior"
                        ? "The Oven Matron has fallen. Gretel stands at Hansel's iron grate, with the deeper witch-house still waiting beyond the bars."
                    : SceneManager.GetActiveScene().name == "RitualCellar"
                        ? "The ritual cellar opens beneath the grate. Gretel has crossed the ash chapel and reached the red stair that leads toward the witch's deeper house."
                    : "Hansel's trail continues beyond the grove. The crooked cottage is waiting deeper in the woods.";
            }

            if (SceneManager.GetActiveScene().name == "CrookedCottageInterior")
            {
                return "The cottage is warmer than the forest and far more wrong. Clear the pantry, cross the oven hall, and reach Hansel's iron grate before the witch's kitchen wakes completely.";
            }

            if (SceneManager.GetActiveScene().name == "RitualCellar")
            {
                return "Below Hansel's grate, the witch-house deepens into a ritual cellar of ash, chains, and red stairs. Cross the passage, survive the chapel, and press deeper toward the house below.";
            }

            if (SceneManager.GetActiveScene().name == "ForestIntro" && _abilityState != null && _abilityState.IsUnlocked(PlayerAbility.DoubleJump) && _goalTrigger != null && !_goalTrigger.IsTriggered)
            {
                return "Hansel's scratched arrows lead beyond the crooked cottage lights. Cross the cage walk and reach the hundredth place before the witch does.";
            }

            if (_abilityShrine != null && !_abilityShrine.IsConsumed)
            {
                return $"{_abilityShrine.AbilityName} waits nearby. Claim it and follow Hansel's sign into the higher branches.";
            }

            if (_encounterTrigger != null && _encounterTrigger.IsCleared)
            {
                return "The thorn gate has opened. Press onward and find the relic Hansel marked for you.";
            }

            return SceneManager.GetActiveScene().name == "ForestIntro"
                ? "The witchwood is counting. Follow Hansel's trail, trust the second jump, and survive the hunt for the hundredth child."
                : "Use the arena to test movement, combat, and checkpoint flow together.";
        }

        private string BuildObjectiveHint()
        {
            if (_encounterTrigger != null && _encounterTrigger.HasStarted && !_encounterTrigger.IsCleared)
            {
                return BuildEncounterHint();
            }

            if (ShouldShowUpcomingCageKeeperEncounter())
            {
                return "Tip: claim the yard checkpoint before stepping into the keeper's ring. The fight starts once Gretel presses deeper toward the crooked door.";
            }

            if (ShouldShowUpcomingOvenMatronEncounter())
            {
                return "Tip: take the checkpoint before the hearth room. The Oven Matron starts once Gretel crosses into the ash chamber.";
            }

            if (SceneManager.GetActiveScene().name == "ForestIntro" && _abilityState != null && _abilityState.IsUnlocked(PlayerAbility.DoubleJump) && _goalTrigger != null && !_goalTrigger.IsTriggered)
            {
                return "Tip: save the second jump for the hanging cages and broken platforms near the cottage threshold.";
            }

            if (_goalTrigger != null && !_goalTrigger.IsTriggered)
            {
                return SceneManager.GetActiveScene().name == "ForestIntro"
                    ? "Tip: the last stretch is about rhythm. Keep one jump ready for the cage walk and land on every mark Hansel left."
                    : SceneManager.GetActiveScene().name == "CrookedCottageInterior"
                        ? "Tip: use the shelves to break the hall apart, then save one jump for the hearth bridge and the iron grate room."
                    : SceneManager.GetActiveScene().name == "RitualCellar"
                        ? "Tip: the cellar is longer and lower. Keep your double jump for chain lifts and use the high shelves to reset before the chapel."
                    : "Tip: use checkpoints aggressively while learning the route.";
            }

            if (SceneManager.GetActiveScene().name == "ForestIntro" && IsCageKeeperRevealTriggered())
            {
                if (IsHanselCageSighted())
                {
                    return "Tip: this is the handoff into the cottage rescue slice. Keep the yard checkpoint and follow Hansel's cage deeper toward the house.";
                }

                return "Tip: the next slice starts past the cage walk. Follow the red eye glow and Hansel's ribbon toward the crooked cottage yard.";
            }

            if (_abilityShrine != null && !_abilityShrine.IsConsumed)
            {
                return "Tip: once the relic answers you, the second jump stays with Gretel.";
            }

            return "Tip: tomorrow's showpiece is the world and the story hook. Final fork attack art can wait for the real pose asset.";
        }

        private float GetHealthNormalized()
        {
            if (_playerHealth == null || _playerHealth.Health == null || _playerHealth.Health.MaxHealth <= 0)
            {
                return 0f;
            }

            return _playerHealth.Health.CurrentHealth / (float)_playerHealth.Health.MaxHealth;
        }

        private float GetEncounterNormalized()
        {
            if (_encounterTrigger == null || _encounterTrigger.TotalEnemies <= 0)
            {
                return 0f;
            }

            if (_encounterTrigger.HasSingleTrackedEnemy && _encounterTrigger.PrimaryEnemyMaxHealth > 0)
            {
                return 1f - (_encounterTrigger.PrimaryEnemyCurrentHealth / (float)_encounterTrigger.PrimaryEnemyMaxHealth);
            }

            int defeated = _encounterTrigger.TotalEnemies - _encounterTrigger.RemainingEnemies;
            return defeated / (float)_encounterTrigger.TotalEnemies;
        }

        private ArenaEncounterTrigger ResolveEncounterTrigger()
        {
            ArenaEncounterTrigger[] encounters = FindObjectsByType<ArenaEncounterTrigger>(FindObjectsSortMode.None);
            if (encounters == null || encounters.Length == 0)
            {
                return null;
            }

            Vector3 referencePosition = _respawnController != null ? _respawnController.transform.position : Vector3.zero;
            ArenaEncounterTrigger best = null;
            float bestScore = float.MaxValue;

            for (int i = 0; i < encounters.Length; i++)
            {
                ArenaEncounterTrigger encounter = encounters[i];
                if (encounter == null || encounter.IsCleared || !encounter.HasStarted)
                {
                    continue;
                }

                float score = Vector3.SqrMagnitude(encounter.transform.position - referencePosition);
                if (score < bestScore)
                {
                    best = encounter;
                    bestScore = score;
                }
            }

            if (best != null)
            {
                return best;
            }

            bestScore = float.MaxValue;
            for (int i = 0; i < encounters.Length; i++)
            {
                ArenaEncounterTrigger encounter = encounters[i];
                if (encounter == null || encounter.IsCleared)
                {
                    continue;
                }

                float score = Vector3.SqrMagnitude(encounter.transform.position - referencePosition);
                if (score < bestScore)
                {
                    best = encounter;
                    bestScore = score;
                }
            }

            return best;
        }

        private StageGoalTrigger ResolveGoalTrigger()
        {
            StageGoalTrigger[] goals = FindObjectsByType<StageGoalTrigger>(FindObjectsSortMode.None);
            if (goals == null || goals.Length == 0)
            {
                return null;
            }

            Vector3 referencePosition = _respawnController != null ? _respawnController.transform.position : Vector3.zero;
            StageGoalTrigger best = null;
            float bestScore = float.MaxValue;

            for (int i = 0; i < goals.Length; i++)
            {
                StageGoalTrigger goal = goals[i];
                if (goal == null || goal.IsTriggered)
                {
                    continue;
                }

                float score = Vector3.SqrMagnitude(goal.transform.position - referencePosition);
                if (score < bestScore)
                {
                    best = goal;
                    bestScore = score;
                }
            }

            if (best != null)
            {
                return best;
            }

            bestScore = float.MaxValue;
            for (int i = 0; i < goals.Length; i++)
            {
                StageGoalTrigger goal = goals[i];
                if (goal == null)
                {
                    continue;
                }

                float score = Vector3.SqrMagnitude(goal.transform.position - referencePosition);
                if (score < bestScore)
                {
                    best = goal;
                    bestScore = score;
                }
            }

            return best;
        }

        private string BuildEncounterObjectiveText()
        {
            if (_encounterTrigger == null)
            {
                return string.Empty;
            }

            return _encounterTrigger.EncounterId == "forest_cottage_yard_01"
                ? $"{_encounterTrigger.RemainingEnemies} hunters still circle Hansel's cage. Break the yard pack before the crooked cottage door answers them."
                : _encounterTrigger.EncounterId == "forest_cage_keeper_boss_01"
                    ? "The Cage Keeper has stepped between Gretel and the crooked door. Stay under its rush, break the lantern volleys, and hold the yard."
                : _encounterTrigger.EncounterId == "cottage_oven_hall_01"
                    ? $"{_encounterTrigger.RemainingEnemies} shadows still move in the oven hall. Break the watcher line and cross before the hearth room seals."
                : _encounterTrigger.EncounterId == "cottage_oven_matron_boss_01"
                    ? "The Oven Matron guards Hansel's grate with ash bursts and great sweeps. Stay off the hearth line and punish the recovery."
                : _encounterTrigger.EncounterId == "cellar_ritual_passage_01"
                    ? $"{_encounterTrigger.RemainingEnemies} cellar hunters still stalk the passage. Break the first ring before the altar gate seals tighter."
                : _encounterTrigger.EncounterId == "cellar_ash_chapel_01"
                    ? $"{_encounterTrigger.RemainingEnemies} watchers still circle the ash chapel. Clear the red sigils and push toward the stair below."
                : $"{_encounterTrigger.RemainingEnemies} hunters still circle the path. Break the crumb crows and licorice wolves before they close in.";
        }

        private string BuildEncounterHint()
        {
            if (_encounterTrigger == null)
            {
                return string.Empty;
            }

            return _encounterTrigger.EncounterId == "forest_cottage_yard_01"
                ? "Tip: use the yard platforms to reset the crows and pull the pack apart before committing near Hansel's cage."
                : _encounterTrigger.EncounterId == "forest_cage_keeper_boss_01"
                    ? "Tip: dash through the keeper's rush, then punish the recovery. When the lantern rises, prepare for the volley."
                : _encounterTrigger.EncounterId == "cottage_oven_hall_01"
                    ? "Tip: clear the high watcher first, then reset on the shelves before the charger reaches Gretel."
                : _encounterTrigger.EncounterId == "cottage_oven_matron_boss_01"
                    ? "Tip: keep one jump for the sweep and move under the ember fan before striking back."
                : _encounterTrigger.EncounterId == "cellar_ritual_passage_01"
                    ? "Tip: use the low platforms to split the pack, then move before the charger closes the lane."
                : _encounterTrigger.EncounterId == "cellar_ash_chapel_01"
                    ? "Tip: the altar lane is wider than it looks. Pull the watcher off angle and use the chain shelves for safety."
                : "Tip: dash through the wolf's rush, then answer while the crow line breaks apart.";
        }

        private void HandleHealthChanged(int current, int max)
        {
            _statusText = $"Health changed: {current}/{max}";
            _statusUntil = Time.unscaledTime + 1.5f;
        }

        private void HandleRespawned()
        {
            _statusText = "Gretel returned to the last mark Hansel left behind.";
            _statusUntil = Time.unscaledTime + 2f;
        }

        private void HandleCheckpointRegistered(Vector3 _)
        {
            _statusText = "Hansel's trail is marked here.";
            _statusUntil = Time.unscaledTime + 2f;
        }

        private void EnsureStyles()
        {
            if (_titleStyle != null)
            {
                return;
            }

            _whiteTexture = Texture2D.whiteTexture;
            _localizedFont = LoadLocalizedFont();
            _titleStyle = new GUIStyle(GUI.skin.label);
            _titleStyle.richText = true;
            _titleStyle.fontSize = 17;
            _titleStyle.fontStyle = FontStyle.Bold;
            _titleStyle.normal.textColor = new Color(0.96f, 0.93f, 0.9f, 1f);
            _titleStyle.font = _localizedFont;

            _subtitleStyle = new GUIStyle(GUI.skin.label);
            _subtitleStyle.richText = true;
            _subtitleStyle.fontSize = 11;
            _subtitleStyle.fontStyle = FontStyle.Bold;
            _subtitleStyle.normal.textColor = new Color(0.63f, 0.72f, 0.8f, 0.94f);
            _subtitleStyle.font = _localizedFont;

            _bodyStyle = new GUIStyle(GUI.skin.label);
            _bodyStyle.richText = true;
            _bodyStyle.fontSize = 13;
            _bodyStyle.wordWrap = true;
            _bodyStyle.normal.textColor = new Color(0.84f, 0.89f, 0.94f, 1f);
            _bodyStyle.font = _localizedFont;

            _chipStyle = new GUIStyle(GUI.skin.label);
            _chipStyle.richText = true;
            _chipStyle.fontSize = 12;
            _chipStyle.fontStyle = FontStyle.Bold;
            _chipStyle.normal.textColor = new Color(0.92f, 0.95f, 0.98f, 1f);
            _chipStyle.font = _localizedFont;

            _tinyStyle = new GUIStyle(GUI.skin.label);
            _tinyStyle.richText = true;
            _tinyStyle.fontSize = 11;
            _tinyStyle.wordWrap = true;
            _tinyStyle.normal.textColor = new Color(0.63f, 0.71f, 0.77f, 0.96f);
            _tinyStyle.font = _localizedFont;

            _itemDialogTitleStyle = new GUIStyle(GUI.skin.label);
            _itemDialogTitleStyle.richText = true;
            _itemDialogTitleStyle.fontSize = 26;
            _itemDialogTitleStyle.fontStyle = FontStyle.Bold;
            _itemDialogTitleStyle.wordWrap = true;
            _itemDialogTitleStyle.normal.textColor = new Color(0.98f, 0.95f, 0.92f, 1f);
            _itemDialogTitleStyle.font = _localizedFont;

            _itemDialogFlavorStyle = new GUIStyle(GUI.skin.label);
            _itemDialogFlavorStyle.richText = true;
            _itemDialogFlavorStyle.fontSize = 15;
            _itemDialogFlavorStyle.wordWrap = true;
            _itemDialogFlavorStyle.normal.textColor = new Color(0.82f, 0.84f, 0.88f, 1f);
            _itemDialogFlavorStyle.font = _localizedFont;

            _itemDialogEffectStyle = new GUIStyle(GUI.skin.label);
            _itemDialogEffectStyle.richText = true;
            _itemDialogEffectStyle.fontSize = 16;
            _itemDialogEffectStyle.fontStyle = FontStyle.Bold;
            _itemDialogEffectStyle.wordWrap = true;
            _itemDialogEffectStyle.normal.textColor = new Color(0.96f, 0.92f, 0.84f, 1f);
            _itemDialogEffectStyle.font = _localizedFont;

            _itemDialogTagStyle = new GUIStyle(GUI.skin.label);
            _itemDialogTagStyle.richText = true;
            _itemDialogTagStyle.fontSize = 12;
            _itemDialogTagStyle.fontStyle = FontStyle.Bold;
            _itemDialogTagStyle.alignment = TextAnchor.MiddleCenter;
            _itemDialogTagStyle.normal.textColor = new Color(0.94f, 0.94f, 0.96f, 1f);
            _itemDialogTagStyle.font = _localizedFont;

            _itemDialogCaptionStyle = new GUIStyle(GUI.skin.label);
            _itemDialogCaptionStyle.richText = true;
            _itemDialogCaptionStyle.fontSize = 11;
            _itemDialogCaptionStyle.fontStyle = FontStyle.Bold;
            _itemDialogCaptionStyle.normal.textColor = new Color(0.74f, 0.76f, 0.84f, 0.96f);
            _itemDialogCaptionStyle.font = _localizedFont;
        }

        private static Font LoadLocalizedFont()
        {
            string[] candidates =
            {
                "Apple SD Gothic Neo",
                "Helvetica Neue",
                "Arial Unicode MS",
                "NanumGothic",
                "Malgun Gothic",
            };

            try
            {
                return Font.CreateDynamicFontFromOSFont(candidates, 16);
            }
            catch
            {
                return null;
            }
        }

        private void RefreshSubscriptions()
        {
            if (_subscribedHealth != _playerHealth)
            {
                if (_subscribedHealth != null)
                {
                    _subscribedHealth.HealthChanged -= HandleHealthChanged;
                    _subscribedHealth.Respawned -= HandleRespawned;
                }

                _subscribedHealth = _playerHealth;
                if (_subscribedHealth != null)
                {
                    _subscribedHealth.HealthChanged += HandleHealthChanged;
                    _subscribedHealth.Respawned += HandleRespawned;
                    HandleHealthChanged(_subscribedHealth.Health.CurrentHealth, _subscribedHealth.Health.MaxHealth);
                }
            }

            if (_subscribedRespawn != _respawnController)
            {
                if (_subscribedRespawn != null)
                {
                    _subscribedRespawn.CheckpointRegistered -= HandleCheckpointRegistered;
                }

                _subscribedRespawn = _respawnController;
                if (_subscribedRespawn != null)
                {
                    _subscribedRespawn.CheckpointRegistered += HandleCheckpointRegistered;
                }
            }
        }

        private void UnsubscribeAll()
        {
            if (_subscribedHealth != null)
            {
                _subscribedHealth.HealthChanged -= HandleHealthChanged;
                _subscribedHealth.Respawned -= HandleRespawned;
                _subscribedHealth = null;
            }

            if (_subscribedRespawn != null)
            {
                _subscribedRespawn.CheckpointRegistered -= HandleCheckpointRegistered;
                _subscribedRespawn = null;
            }
        }

        private string BuildForestCompletionTitle()
        {
            if (IsCrookedDoorReached())
            {
                return "At the Crooked Door";
            }

            if (IsHanselCageSighted())
            {
                return "Hansel's Cage";
            }

            return IsCageKeeperRevealTriggered()
                ? "The Cage Keeper"
                : "The Hundredth Threshold";
        }

        private string BuildForestCompletionText()
        {
            if (IsCrookedDoorReached())
            {
                return "The Cage Keeper has fallen. Gretel stands at the crooked cottage door, with Hansel's cage behind her and the oven heat breathing ahead.";
            }

            if (IsHanselCageSighted())
            {
                return "Hansel's ribbon hangs from the live cage in the crooked cottage yard. Gretel has found where he is being kept.";
            }

            return IsCageKeeperRevealTriggered()
                ? "The Cage Keeper has seen Gretel. The cages sing ahead, and Hansel's prison lies somewhere beyond the crooked cottage lights."
                : "The hundredth place has been found. Gretel stands at the crooked cottage threshold, and Hansel is close.";
        }

        private bool IsCageKeeperRevealTriggered()
        {
            return SaveGameService.Instance != null && SaveGameService.Instance.IsStoryBeatTriggered("story_cage_keeper_reveal");
        }

        private bool IsHanselCageSighted()
        {
            return SaveGameService.Instance != null && SaveGameService.Instance.IsStoryBeatTriggered("story_hansel_cage_sighted");
        }

        private bool IsCrookedDoorReached()
        {
            return SaveGameService.Instance != null && SaveGameService.Instance.IsGoalCleared("goal_crooked_door");
        }

        private bool ShouldShowUpcomingCageKeeperEncounter()
        {
            return _encounterTrigger != null &&
                _encounterTrigger.EncounterId == "forest_cage_keeper_boss_01" &&
                !_encounterTrigger.IsCleared &&
                !_encounterTrigger.HasStarted &&
                IsHanselCageSighted();
        }

        private bool ShouldShowUpcomingOvenMatronEncounter()
        {
            return _encounterTrigger != null &&
                _encounterTrigger.EncounterId == "cottage_oven_matron_boss_01" &&
                !_encounterTrigger.IsCleared &&
                !_encounterTrigger.HasStarted &&
                IsOvenMatronRevealed();
        }

        private string BuildEncounterProgressText()
        {
            if (_encounterTrigger == null)
            {
                return string.Empty;
            }

            if (_encounterTrigger.HasSingleTrackedEnemy && _encounterTrigger.PrimaryEnemyMaxHealth > 0)
            {
                string bossName = _encounterTrigger.EncounterId == "cottage_oven_matron_boss_01" ? "Oven Matron" : "Cage Keeper";
                return $"{bossName}  {_encounterTrigger.PrimaryEnemyCurrentHealth}/{_encounterTrigger.PrimaryEnemyMaxHealth}";
            }

            return $"{_encounterTrigger.RemainingEnemies} / {_encounterTrigger.TotalEnemies} hunters remain";
        }

        private bool IsOvenMatronRevealed()
        {
            return SaveGameService.Instance != null && SaveGameService.Instance.IsStoryBeatTriggered("story_oven_matron_reveal");
        }

        private bool IsHanselGrateFound()
        {
            return SaveGameService.Instance != null && SaveGameService.Instance.IsStoryBeatTriggered("story_hansel_beneath_grate");
        }

        private void DrawAbilityRow(string label, bool isUnlocked)
        {
            string color = isUnlocked ? "#CDEFD2" : "#68727D";
            GUILayout.Label($"<color={color}>{label}</color>", _chipStyle);
        }

        private void DrawFramedPanel(Rect rect, Color fill, Color accent)
        {
            DrawRect(rect, fill);
            DrawRect(new Rect(rect.x, rect.y, rect.width, 3f), accent);
            DrawRect(new Rect(rect.x, rect.yMax - 1f, rect.width, 1f), new Color(1f, 1f, 1f, 0.06f));
        }

        private void DrawMeter(Rect rect, float normalized, Color fill, Color back)
        {
            normalized = Mathf.Clamp01(normalized);
            DrawRect(rect, back);
            DrawRect(new Rect(rect.x + 2f, rect.y + 2f, Mathf.Max(0f, (rect.width - 4f) * normalized), rect.height - 4f), fill);
        }

        private void DrawChargePips(Rect rect, int filled, int total, Color fill, Color back)
        {
            int clampedTotal = Mathf.Max(1, total);
            float gap = 8f;
            float pipWidth = Mathf.Min(42f, (rect.width - ((clampedTotal - 1) * gap)) / clampedTotal);
            for (int i = 0; i < clampedTotal; i++)
            {
                Rect pip = new(rect.x + i * (pipWidth + gap), rect.y, pipWidth, rect.height);
                DrawRect(pip, back);
                if (i < filled)
                {
                    DrawRect(new Rect(pip.x + 2f, pip.y + 2f, pip.width - 4f, pip.height - 4f), fill);
                }
            }
        }

        private void DrawRect(Rect rect, Color color)
        {
            Color previous = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, _whiteTexture);
            GUI.color = previous;
        }
    }
}
