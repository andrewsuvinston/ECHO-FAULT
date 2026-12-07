using System.Collections.Generic;
using UnityEngine;
using EchoFault.Player;

namespace EchoFault.Systems
{
    /// <summary>
    /// Coordinates checkpoints, hazard respawns, collectible secrets, and level completion.
    /// </summary>
    public class LevelController : MonoBehaviour
    {
        [Header("Scene References")]
        [SerializeField] private PlayerController2D player;
        [SerializeField] private Transform initialSpawnPoint;
        [SerializeField] private AudioManager audioManager;
        [SerializeField] private LevelCompleteUI levelCompleteUI;

        private readonly List<IResettable> _resettables = new List<IResettable>();
        private Vector3 _activeSpawnPosition;
        private Checkpoint _activeCheckpoint;
        private int _totalSecrets;
        private int _secretsCollected;
        private bool _isCompleted;

        public int SecretsCollected => _secretsCollected;
        public int TotalSecrets => _totalSecrets;
        public bool IsCompleted => _isCompleted;

        private void Awake()
        {
            if (player == null)
            {
                player = FindObjectOfType<PlayerController2D>();
            }

            if (audioManager == null)
            {
                audioManager = FindObjectOfType<AudioManager>();
            }

            if (levelCompleteUI == null)
            {
                levelCompleteUI = FindObjectOfType<LevelCompleteUI>();
            }

            _activeSpawnPosition = initialSpawnPoint != null
                ? initialSpawnPoint.position
                : (player != null ? player.transform.position : Vector3.zero);

            // Cache all resettable traps and moving platforms in the scene.
            MonoBehaviour[] allBehaviours = FindObjectsOfType<MonoBehaviour>(true);
            foreach (MonoBehaviour mb in allBehaviours)
            {
                if (mb is IResettable resettable)
                {
                    _resettables.Add(resettable);
                }
            }

            _totalSecrets = FindObjectsOfType<CollectibleSecret>(true).Length;
        }

        public void ActivateCheckpoint(Checkpoint checkpoint)
        {
            if (checkpoint == null || _activeCheckpoint == checkpoint)
            {
                return;
            }

            _activeCheckpoint = checkpoint;
            _activeSpawnPosition = checkpoint.SpawnPosition;
            checkpoint.SetActivated(true);

            if (audioManager != null)
            {
                audioManager.PlayCheckpoint();
            }
        }

        public void RegisterSecretCollected()
        {
            _secretsCollected++;
            if (audioManager != null)
            {
                audioManager.PlaySecret();
            }
        }

        /// <summary>
        /// Respawns the Wanderer at the latest activated checkpoint (or start point)
        /// and resets all traps and moving platforms cleanly.
        /// </summary>
        public void TriggerPlayerFailure()
        {
            if (_isCompleted || player == null)
            {
                return;
            }

            player.transform.SetParent(null);
            player.transform.position = _activeSpawnPosition;

            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.velocity = Vector2.zero;
                rb.angularVelocity = 0f;
            }

            player.SetTouchMoveInput(0f);

            foreach (IResettable resettable in _resettables)
            {
                resettable.ResetState();
            }
        }

        public void CompleteLevel(string storyReveal)
        {
            if (_isCompleted)
            {
                return;
            }

            _isCompleted = true;
            Time.timeScale = 0f;

            string sceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
            LevelProgression.MarkLevelCompleted(sceneName, _secretsCollected);

            if (audioManager != null)
            {
                audioManager.PlayLevelComplete();
            }

            if (levelCompleteUI != null)
            {
                levelCompleteUI.Show(_secretsCollected, _totalSecrets, storyReveal);
            }
        }
    }
}
