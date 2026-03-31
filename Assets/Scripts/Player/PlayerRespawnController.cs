using RogueAction2D.Combat;
using UnityEngine;
using System;
using System.Collections;

namespace RogueAction2D.Player
{
    [RequireComponent(typeof(Health))]
    public sealed class PlayerRespawnController : MonoBehaviour
    {
        [SerializeField] private PlayerMover mover;
        [SerializeField] private PlayerHealthController playerHealth;
        [SerializeField] private Transform visualRoot;
        [SerializeField] private float respawnDelay = 0.75f;
        [SerializeField] private float hiddenBodyScale = 0.12f;

        private Vector3 _spawnPoint;
        private bool _respawning;
        private Collider2D[] _colliders;

        public Vector3 SpawnPoint => _spawnPoint;
        public event Action<Vector3> CheckpointRegistered;
        public event Action<float> RespawnStarted;
        public event Action RespawnCompleted;

        private void Awake()
        {
            _spawnPoint = transform.position;
            _colliders = GetComponents<Collider2D>();
        }

        public void RegisterCheckpoint(PlayerCheckpoint checkpoint)
        {
            SetSpawnPoint(checkpoint.SpawnPosition);
            CheckpointRegistered?.Invoke(_spawnPoint);
        }

        public void SetSpawnPoint(Vector3 value)
        {
            _spawnPoint = value;
        }

        public void HandlePlayerDeath()
        {
            if (_respawning)
            {
                return;
            }

            _respawning = true;
            SetInteractionEnabled(false);
            RespawnStarted?.Invoke(respawnDelay);
            StartCoroutine(RespawnRoutine());
        }

        private IEnumerator RespawnRoutine()
        {
            yield return new WaitForSeconds(respawnDelay);

            transform.position = _spawnPoint;

            if (mover != null && mover.Body != null)
            {
                mover.Body.velocity = Vector2.zero;
            }

            if (visualRoot != null)
            {
                visualRoot.localPosition = new Vector3(0f, 0.1f, 0f);
                visualRoot.localRotation = Quaternion.identity;
                visualRoot.localScale = Vector3.one;
            }

            if (playerHealth != null)
            {
                playerHealth.RestoreFull();
            }

            SetInteractionEnabled(true);
            _respawning = false;
            RespawnCompleted?.Invoke();
        }

        private void SetInteractionEnabled(bool isEnabled)
        {
            if (mover != null)
            {
                mover.enabled = isEnabled;
                if (!isEnabled && mover.Body != null)
                {
                    mover.Body.velocity = Vector2.zero;
                    mover.Body.simulated = false;
                }
                else if (isEnabled && mover.Body != null)
                {
                    mover.Body.simulated = true;
                }
            }

            if (_colliders != null)
            {
                for (int i = 0; i < _colliders.Length; i++)
                {
                    _colliders[i].enabled = isEnabled;
                }
            }

            if (visualRoot != null)
            {
                visualRoot.localScale = isEnabled ? Vector3.one : Vector3.one * hiddenBodyScale;
            }
        }
    }
}
