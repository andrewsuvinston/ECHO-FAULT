using UnityEngine;
using UnityEngine.SceneManagement;

namespace EchoFault.Systems
{
    /// <summary>
    /// Central level registry and offline progression tracker for ECHO//FAULT.
    /// </summary>
    public static class LevelProgression
    {
        public const string MainMenuScene = "Main";
        public const string World01Level01Scene = "W01_L01_TheFirstSignal";
        public const string MovementTestScene = "MovementTest";

        public struct LevelInfo
        {
            public string WorldTitle;
            public string LevelTitle;
            public string SceneName;
        }

        public static readonly LevelInfo[] Levels =
        {
            new LevelInfo
            {
                WorldTitle = "WORLD 01: THE AWAKENING",
                LevelTitle = "LEVEL 01: THE FIRST SIGNAL",
                SceneName = World01Level01Scene
            }
        };

        public static void LoadMainMenu()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(MainMenuScene);
        }

        public static void LoadLevel(int index)
        {
            if (index < 0 || index >= Levels.Length)
            {
                LoadMainMenu();
                return;
            }

            Time.timeScale = 1f;
            SceneManager.LoadScene(Levels[index].SceneName);
        }

        public static void MarkLevelCompleted(string sceneName, int secretsFound)
        {
            PlayerPrefs.SetInt($"Completed_{sceneName}", 1);
            int prevBest = PlayerPrefs.GetInt($"Secrets_{sceneName}", 0);
            if (secretsFound > prevBest)
            {
                PlayerPrefs.SetInt($"Secrets_{sceneName}", secretsFound);
            }

            PlayerPrefs.Save();
        }
    }
}
