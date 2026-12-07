using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace EchoFault.Systems
{
    /// <summary>
    /// Handles basic level restart and pause/resume controls for EF-001.
    /// Supports both Canvas pause menus and keyboard shortcuts.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private GameObject pauseMenuPanel;

        public bool IsPaused { get; private set; }
        public event Action<bool> OnPauseChanged;

        private void Awake()
        {
            Time.timeScale = 1f;
            IsPaused = false;
            ApplyPauseVisual();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                TogglePause();
            }

            if (Input.GetKeyDown(KeyCode.R))
            {
                RestartCurrentScene();
            }
        }

        public void SetPauseMenuPanel(GameObject panel)
        {
            pauseMenuPanel = panel;
            ApplyPauseVisual();
        }

        public void TogglePause()
        {
            SetPaused(!IsPaused);
        }

        public void SetPaused(bool paused)
        {
            IsPaused = paused;
            Time.timeScale = IsPaused ? 0f : 1f;
            ApplyPauseVisual();
            OnPauseChanged?.Invoke(IsPaused);
        }

        public void RestartCurrentScene()
        {
            Time.timeScale = 1f;
            IsPaused = false;
            Scene currentScene = SceneManager.GetActiveScene();
            SceneManager.LoadScene(currentScene.buildIndex);
        }

        private void ApplyPauseVisual()
        {
            if (pauseMenuPanel != null)
            {
                pauseMenuPanel.SetActive(IsPaused);
            }
        }

        private void OnDestroy()
        {
            Time.timeScale = 1f;
        }

        private void OnGUI()
        {
            // Fallback indicator only if no Canvas pause menu panel is assigned.
            if (!IsPaused || pauseMenuPanel != null)
            {
                return;
            }

            GUIStyle style = new GUIStyle(GUI.skin.box)
            {
                fontSize = 18,
                alignment = TextAnchor.MiddleCenter
            };

            const float width = 360f;
            const float height = 56f;
            float x = (Screen.width - width) * 0.5f;
            float y = (Screen.height - height) * 0.5f;

            GUI.Box(new Rect(x, y, width, height), "PAUSED\nESC: Resume   |   R: Restart", style);
        }
    }
}
