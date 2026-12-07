using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace EchoFault.Systems
{
    /// <summary>
    /// Liquid Glass level completion overlay with story reveal, secret count,
    /// replay, main menu, and next-level placeholder action.
    /// </summary>
    public class LevelCompleteUI : MonoBehaviour
    {
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private Text storyText;
        [SerializeField] private Text secretsText;
        [SerializeField] private Text nextButtonLabel;
        [SerializeField] private PressTouchButton replayButton;
        [SerializeField] private PressTouchButton nextLevelButton;
        [SerializeField] private PressTouchButton mainMenuButton;

        private void Awake()
        {
            if (panelRoot != null)
            {
                panelRoot.SetActive(false);
            }
        }

        private void OnEnable()
        {
            if (replayButton != null)
            {
                replayButton.OnPressed.AddListener(HandleReplay);
            }

            if (nextLevelButton != null)
            {
                nextLevelButton.OnPressed.AddListener(HandleNextLevel);
            }

            if (mainMenuButton != null)
            {
                mainMenuButton.OnPressed.AddListener(HandleMainMenu);
            }
        }

        private void OnDisable()
        {
            if (replayButton != null)
            {
                replayButton.OnPressed.RemoveListener(HandleReplay);
            }

            if (nextLevelButton != null)
            {
                nextLevelButton.OnPressed.RemoveListener(HandleNextLevel);
            }

            if (mainMenuButton != null)
            {
                mainMenuButton.OnPressed.RemoveListener(HandleMainMenu);
            }
        }

        public void Show(int secretsCollected, int totalSecrets, string storyReveal)
        {
            if (storyText != null)
            {
                storyText.text = storyReveal;
            }

            if (secretsText != null)
            {
                secretsText.text = $"ECHO FRAGMENTS: {secretsCollected} / {totalSecrets}";
            }

            if (panelRoot != null)
            {
                panelRoot.SetActive(true);
            }
        }

        private void HandleReplay()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        private void HandleNextLevel()
        {
            // World 01 Level 02 will be introduced in EF-003.
            if (nextButtonLabel != null)
            {
                nextButtonLabel.text = "NEXT SIGNAL: EF-003";
            }
        }

        private void HandleMainMenu()
        {
            LevelProgression.LoadMainMenu();
        }
    }
}
