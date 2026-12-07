using UnityEngine;
using UnityEngine.SceneManagement;

namespace EchoFault.Systems
{
    /// <summary>
    /// Entry-point loader for the Main scene that transitions into the target test scene.
    /// </summary>
    public class MainSceneLoader : MonoBehaviour
    {
        [Tooltip("Name of the scene to load on startup.")]
        [SerializeField] private string targetSceneName = "MovementTest";

        private void Start()
        {
            if (!string.IsNullOrEmpty(targetSceneName))
            {
                SceneManager.LoadScene(targetSceneName);
            }
        }
    }
}
