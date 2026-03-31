using RogueAction2D.Player;
using RogueAction2D.Progression;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RogueAction2D.Save
{
    public sealed class SaveGameService : MonoBehaviour
    {
        private static SaveGameService _instance;

        [SerializeField] private string saveFileName = "rogueaction2d_save.json";
        [SerializeField] private SaveGameData currentData = new();

        public static SaveGameService Instance => _instance;
        public SaveGameData CurrentData => currentData;
        public bool HasSave => File.Exists(GetSavePath());
        public string SavePath => GetSavePath();

        public static void EnsureExists()
        {
            if (_instance != null)
            {
                return;
            }

            GameObject root = new("SaveGameService");
            root.AddComponent<SaveGameService>();
        }

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);
            hideFlags = HideFlags.DontSave;
            LoadIfPresent();
            SceneManager.sceneLoaded += HandleSceneLoaded;
        }

        private void OnDestroy()
        {
            if (_instance == this)
            {
                SceneManager.sceneLoaded -= HandleSceneLoaded;
            }
        }

        public void Capture(PlayerRespawnController respawnController, PlayerAbilityState abilityState, PlayerHealthController playerHealth)
        {
            if (respawnController != null)
            {
                currentData.checkpointPosition = new SerializableVector3(respawnController.SpawnPoint);
            }

            if (playerHealth != null && playerHealth.Health != null)
            {
                currentData.currentHealth = playerHealth.Health.CurrentHealth;
                currentData.maxHealth = playerHealth.Health.MaxHealth;
            }

            if (abilityState != null)
            {
                currentData.abilities = abilityState.Capture();
            }

            currentData.sceneName = SceneManager.GetActiveScene().name;
            currentData.savedAtUnixMilliseconds = System.DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        }

        public void Apply(PlayerRespawnController respawnController, PlayerAbilityState abilityState, PlayerHealthController playerHealth)
        {
            if (abilityState != null)
            {
                MigrateLegacyAbilities();
                abilityState.Apply(currentData.abilities);
            }

            if (respawnController != null)
            {
                respawnController.SetSpawnPoint(currentData.checkpointPosition.ToVector3());
            }

            if (playerHealth != null && playerHealth.Health != null)
            {
                playerHealth.Health.SetCurrentHealth(Mathf.Clamp(currentData.currentHealth, 1, Mathf.Max(1, currentData.maxHealth)));
            }
        }

        public void CaptureSceneStateAndSave()
        {
            Capture(
                FindFirstObjectByType<PlayerRespawnController>(),
                FindFirstObjectByType<PlayerAbilityState>(),
                FindFirstObjectByType<PlayerHealthController>());
            SaveNow();
        }

        public void PrepareSceneTransition(string targetSceneName, Vector3 targetSpawnPoint)
        {
            if (string.IsNullOrWhiteSpace(targetSceneName))
            {
                return;
            }

            Capture(
                FindFirstObjectByType<PlayerRespawnController>(),
                FindFirstObjectByType<PlayerAbilityState>(),
                FindFirstObjectByType<PlayerHealthController>());

            currentData.sceneName = targetSceneName;
            currentData.checkpointPosition = new SerializableVector3(targetSpawnPoint);
            currentData.savedAtUnixMilliseconds = System.DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            SaveNow();
        }

        public bool IsEncounterCleared(string encounterId)
        {
            if (string.IsNullOrWhiteSpace(encounterId) || currentData.clearedEncounterIds == null)
            {
                return false;
            }

            for (int i = 0; i < currentData.clearedEncounterIds.Count; i++)
            {
                if (currentData.clearedEncounterIds[i] == encounterId)
                {
                    return true;
                }
            }

            return false;
        }

        public bool IsGoalCleared(string goalId)
        {
            if (string.IsNullOrWhiteSpace(goalId) || currentData.clearedGoalIds == null)
            {
                return false;
            }

            for (int i = 0; i < currentData.clearedGoalIds.Count; i++)
            {
                if (currentData.clearedGoalIds[i] == goalId)
                {
                    return true;
                }
            }

            return false;
        }

        public bool IsStoryBeatTriggered(string storyBeatId)
        {
            if (string.IsNullOrWhiteSpace(storyBeatId) || currentData.triggeredStoryBeatIds == null)
            {
                return false;
            }

            for (int i = 0; i < currentData.triggeredStoryBeatIds.Count; i++)
            {
                if (currentData.triggeredStoryBeatIds[i] == storyBeatId)
                {
                    return true;
                }
            }

            return false;
        }

        public bool IsItemCollected(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId) || currentData.collectedItemIds == null)
            {
                return false;
            }

            for (int i = 0; i < currentData.collectedItemIds.Count; i++)
            {
                if (currentData.collectedItemIds[i] == itemId)
                {
                    return true;
                }
            }

            return false;
        }

        public void MarkEncounterCleared(string encounterId)
        {
            if (string.IsNullOrWhiteSpace(encounterId))
            {
                return;
            }

            if (currentData.clearedEncounterIds == null)
            {
                currentData.clearedEncounterIds = new List<string>();
            }

            if (!currentData.clearedEncounterIds.Contains(encounterId))
            {
                currentData.clearedEncounterIds.Add(encounterId);
            }
        }

        public void MarkGoalCleared(string goalId)
        {
            if (string.IsNullOrWhiteSpace(goalId))
            {
                return;
            }

            if (currentData.clearedGoalIds == null)
            {
                currentData.clearedGoalIds = new List<string>();
            }

            if (!currentData.clearedGoalIds.Contains(goalId))
            {
                currentData.clearedGoalIds.Add(goalId);
            }
        }

        public void MarkStoryBeatTriggered(string storyBeatId)
        {
            if (string.IsNullOrWhiteSpace(storyBeatId))
            {
                return;
            }

            if (currentData.triggeredStoryBeatIds == null)
            {
                currentData.triggeredStoryBeatIds = new List<string>();
            }

            if (!currentData.triggeredStoryBeatIds.Contains(storyBeatId))
            {
                currentData.triggeredStoryBeatIds.Add(storyBeatId);
            }
        }

        public void MarkItemCollected(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return;
            }

            if (currentData.collectedItemIds == null)
            {
                currentData.collectedItemIds = new List<string>();
            }

            if (!currentData.collectedItemIds.Contains(itemId))
            {
                currentData.collectedItemIds.Add(itemId);
            }
        }

        public void SaveNow()
        {
            string json = JsonUtility.ToJson(currentData, true);
            File.WriteAllText(GetSavePath(), json);
        }

        public void LoadIfPresent()
        {
            string path = GetSavePath();
            if (!File.Exists(path))
            {
                return;
            }

            string json = File.ReadAllText(path);
            if (string.IsNullOrWhiteSpace(json))
            {
                return;
            }

            SaveGameData loaded = JsonUtility.FromJson<SaveGameData>(json);
            if (loaded != null)
            {
                currentData = loaded;
                currentData.clearedEncounterIds ??= new List<string>();
                currentData.clearedGoalIds ??= new List<string>();
                currentData.triggeredStoryBeatIds ??= new List<string>();
                currentData.collectedItemIds ??= new List<string>();
                bool upgraded = MigrateLegacyAbilities();
                if (upgraded)
                {
                    SaveNow();
                }
            }
        }

        private void HandleSceneLoaded(Scene scene, LoadSceneMode _)
        {
            ApplyToSceneIfPossible(scene.name);
        }

        private void ApplyToSceneIfPossible(string sceneName)
        {
            if (currentData == null)
            {
                return;
            }

            if (!string.IsNullOrWhiteSpace(currentData.sceneName) && currentData.sceneName != sceneName)
            {
                return;
            }

            Apply(
                FindFirstObjectByType<PlayerRespawnController>(),
                FindFirstObjectByType<PlayerAbilityState>(),
                FindFirstObjectByType<PlayerHealthController>());
        }

        private string GetSavePath()
        {
            return Path.Combine(Application.persistentDataPath, saveFileName);
        }

        private bool MigrateLegacyAbilities()
        {
            if (currentData == null)
            {
                return false;
            }

            PlayerAbilityState.AbilitySnapshot abilities = currentData.abilities;
            bool allAbilitiesLocked =
                !abilities.dashUnlocked &&
                !abilities.wallJumpUnlocked &&
                !abilities.doubleJumpUnlocked &&
                !abilities.threadArrowUnlocked &&
                !abilities.chargedThrustUnlocked &&
                !abilities.aerialThrustUnlocked;

            if (!allAbilitiesLocked)
            {
                bool upgradedCoreCombat = false;
                if (!abilities.threadArrowUnlocked)
                {
                    abilities.threadArrowUnlocked = true;
                    upgradedCoreCombat = true;
                }

                if (!abilities.chargedThrustUnlocked)
                {
                    abilities.chargedThrustUnlocked = true;
                    upgradedCoreCombat = true;
                }

                if (upgradedCoreCombat)
                {
                    currentData.abilities = abilities;
                }

                return upgradedCoreCombat;
            }

            abilities.dashUnlocked = true;
            abilities.wallJumpUnlocked = true;
            abilities.threadArrowUnlocked = true;
            abilities.chargedThrustUnlocked = true;
            currentData.abilities = abilities;
            return true;
        }
    }
}
