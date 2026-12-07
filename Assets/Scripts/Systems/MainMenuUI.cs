using UnityEngine;
using UnityEngine.SceneManagement;

namespace EchoFault.Systems
{
    /// <summary>
    /// Minimal Liquid Glass Main Menu for ECHO//FAULT.
    /// Supports both touch/mouse buttons and keyboard shortcuts (Enter/Space).
    /// </summary>
    public class MainMenuUI : MonoBehaviour
    {
        [SerializeField] private PressTouchButton playLevelButton;
        [SerializeField] private PressTouchButton movementTestButton;

        private void Awake()
        {
            Time.timeScale = 1f;
        }

        private void OnEnable()
        {
            if (playLevelButton != null)
            {
                playLevelButton.OnPressed.AddListener(StartFirstLevel);
            }

            if (movementTestButton != null)
            {
                movementTestButton.OnPressed.AddListener(OpenMovementTest);
            }
        }

        private void OnDisable()
        {
            if (playLevelButton != null)
            {
                playLevelButton.OnPressed.RemoveListener(StartFirstLevel);
            }

            if (movementTestButton != null)
            {
                movementTestButton.OnPressed.RemoveListener(OpenMovementTest);
            }
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
            {
                StartFirstLevel();
            }
        }

        public void StartFirstLevel()
        {
            LevelProgression.LoadLevel(0);
        }

        public void OpenMovementTest()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(LevelProgression.MovementTestScene);
        }
    }
}
