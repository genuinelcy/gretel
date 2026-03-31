using UnityEngine;
using RogueAction2D.Progression;
using RogueAction2D.Save;

namespace RogueAction2D.Player
{
    [RequireComponent(typeof(Collider2D))]
    public sealed class CheckpointTrigger : MonoBehaviour
    {
        [SerializeField] private PlayerCheckpoint checkpoint;

        public void SetCheckpoint(PlayerCheckpoint value)
        {
            checkpoint = value;
        }

        private void Reset()
        {
            checkpoint = GetComponent<PlayerCheckpoint>();
            Collider2D collider2D = GetComponent<Collider2D>();
            collider2D.isTrigger = true;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (checkpoint == null || !other.TryGetComponent(out PlayerRespawnController respawnController))
            {
                return;
            }

            PlayerCheckpoint[] allCheckpoints = FindObjectsByType<PlayerCheckpoint>(FindObjectsSortMode.None);
            foreach (PlayerCheckpoint candidate in allCheckpoints)
            {
                candidate.SetActiveVisual(candidate == checkpoint);
            }

            respawnController.RegisterCheckpoint(checkpoint);

            SaveGameService saveGame = SaveGameService.Instance;
            if (saveGame != null)
            {
                PlayerAbilityState abilityState = other.GetComponent<PlayerAbilityState>();
                PlayerHealthController playerHealth = other.GetComponent<PlayerHealthController>();
                saveGame.Capture(respawnController, abilityState, playerHealth);
                saveGame.SaveNow();
            }
        }
    }
}
