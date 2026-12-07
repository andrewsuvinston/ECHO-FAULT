using UnityEngine;
using UnityEngine.EventSystems;
using EchoFault.Player;

namespace EchoFault.Systems
{
    /// <summary>
    /// Bridges on-screen Liquid Glass mobile touch controls to PlayerController2D and GameManager.
    /// Automatically hides the touch overlay on non-mobile platforms (such as Windows)
    /// unless explicitly forced on for Editor testing.
    /// </summary>
    public class MobileControlsUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PlayerController2D playerController;
        [SerializeField] private GameManager gameManager;
        [SerializeField] private GameObject controlsRoot;
        [SerializeField] private GameObject pauseMenuPanel;

        [Header("Touch Buttons")]
        [SerializeField] private HoldTouchButton leftButton;
        [SerializeField] private HoldTouchButton rightButton;
        [SerializeField] private PressTouchButton jumpButton;
        [SerializeField] private PressTouchButton pauseButton;

        [Header("Pause Menu Buttons")]
        [SerializeField] private PressTouchButton resumeButton;
        [SerializeField] private PressTouchButton restartButton;
        [SerializeField] private PressTouchButton mainMenuButton;

        [Header("Platform Visibility")]
        [Tooltip("When enabled, hides touch controls on desktop platforms like Windows.")]
        [SerializeField] private bool showOnlyOnMobile = true;

        [Tooltip("Enable in the Unity Editor to test on-screen touch buttons with mouse/touch simulation.")]
        [SerializeField] private bool forceShowInEditor = false;

        private void Awake()
        {
            // Prevent duplicate controller canvases if one already exists in the scene.
            MobileControlsUI[] existing = FindObjectsOfType<MobileControlsUI>();
            if (existing.Length > 1)
            {
                Destroy(gameObject);
                return;
            }

            EnsureSingleEventSystem();

            if (playerController == null)
            {
                playerController = FindObjectOfType<PlayerController2D>();
            }

            if (gameManager == null)
            {
                gameManager = FindObjectOfType<GameManager>();
            }

            if (gameManager != null && pauseMenuPanel != null)
            {
                gameManager.SetPauseMenuPanel(pauseMenuPanel);
            }

            UpdateVisibility();
        }

        private void OnEnable()
        {
            if (leftButton != null)
            {
                leftButton.OnPressedChanged += HandleDirectionChanged;
            }

            if (rightButton != null)
            {
                rightButton.OnPressedChanged += HandleDirectionChanged;
            }

            if (jumpButton != null)
            {
                jumpButton.OnPressed.AddListener(HandleJumpPressed);
            }

            if (pauseButton != null)
            {
                pauseButton.OnPressed.AddListener(HandlePausePressed);
            }

            if (resumeButton != null)
            {
                resumeButton.OnPressed.AddListener(HandleResumePressed);
            }

            if (restartButton != null)
            {
                restartButton.OnPressed.AddListener(HandleRestartPressed);
            }

            if (mainMenuButton != null)
            {
                mainMenuButton.OnPressed.AddListener(HandleMainMenuPressed);
            }

            if (gameManager != null)
            {
                gameManager.OnPauseChanged += HandlePauseStateChanged;
            }
        }

        private void OnDisable()
        {
            if (leftButton != null)
            {
                leftButton.OnPressedChanged -= HandleDirectionChanged;
            }

            if (rightButton != null)
            {
                rightButton.OnPressedChanged -= HandleDirectionChanged;
            }

            if (jumpButton != null)
            {
                jumpButton.OnPressed.RemoveListener(HandleJumpPressed);
            }

            if (pauseButton != null)
            {
                pauseButton.OnPressed.RemoveListener(HandlePausePressed);
            }

            if (resumeButton != null)
            {
                resumeButton.OnPressed.RemoveListener(HandleResumePressed);
            }

            if (restartButton != null)
            {
                restartButton.OnPressed.RemoveListener(HandleRestartPressed);
            }

            if (mainMenuButton != null)
            {
                mainMenuButton.OnPressed.RemoveListener(HandleMainMenuPressed);
            }

            if (gameManager != null)
            {
                gameManager.OnPauseChanged -= HandlePauseStateChanged;
            }

            ClearTouchMovement();
        }

        private void EnsureSingleEventSystem()
        {
            EventSystem[] systems = FindObjectsOfType<EventSystem>();
            if (systems.Length == 0)
            {
                GameObject esGo = new GameObject("EventSystem");
                esGo.AddComponent<EventSystem>();
                esGo.AddComponent<StandaloneInputModule>();
            }
            else if (systems.Length > 1)
            {
                for (int i = 1; i < systems.Length; i++)
                {
                    Destroy(systems[i].gameObject);
                }
            }
        }

        private void UpdateVisibility()
        {
            if (controlsRoot == null)
            {
                return;
            }

            bool shouldShow = !showOnlyOnMobile || Application.isMobilePlatform;
#if UNITY_EDITOR
            if (forceShowInEditor)
            {
                shouldShow = true;
            }
#endif
            controlsRoot.SetActive(shouldShow);
        }

        private void HandleDirectionChanged(bool _)
        {
            if (playerController == null)
            {
                return;
            }

            bool leftHeld = leftButton != null && leftButton.IsPressed;
            bool rightHeld = rightButton != null && rightButton.IsPressed;
            float direction = (rightHeld ? 1f : 0f) - (leftHeld ? 1f : 0f);
            playerController.SetTouchMoveInput(direction);
        }

        private void HandleJumpPressed()
        {
            if (playerController != null)
            {
                playerController.RequestJump();
            }
        }

        private void HandlePausePressed()
        {
            if (gameManager != null)
            {
                gameManager.TogglePause();
            }
        }

        private void HandleResumePressed()
        {
            if (gameManager != null)
            {
                gameManager.SetPaused(false);
            }
        }

        private void HandleRestartPressed()
        {
            if (gameManager != null)
            {
                gameManager.RestartCurrentScene();
            }
        }

        private void HandleMainMenuPressed()
        {
            LevelProgression.LoadMainMenu();
        }

        private void HandlePauseStateChanged(bool isPaused)
        {
            if (isPaused)
            {
                ClearTouchMovement();
            }
        }

        private void ClearTouchMovement()
        {
            if (leftButton != null)
            {
                leftButton.ForceRelease();
            }

            if (rightButton != null)
            {
                rightButton.ForceRelease();
            }

            if (playerController != null)
            {
                playerController.SetTouchMoveInput(0f);
            }
        }
    }
}
