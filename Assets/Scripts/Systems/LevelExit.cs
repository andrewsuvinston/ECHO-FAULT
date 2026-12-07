using UnityEngine;

namespace EchoFault.Systems
{
    /// <summary>
    /// System Gateway at the end of a level that triggers completion and story reveal.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class LevelExit : MonoBehaviour
    {
        [TextArea(2, 4)]
        [SerializeField] private string storyReveal =
            "SIGNAL ACKNOWLEDGED.\nTHE SYSTEM REMEMBERS YOUR PATH.";

        private LevelController _levelController;
        private bool _triggered;

        private void Awake()
        {
            _levelController = FindObjectOfType<LevelController>();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_triggered || !other.CompareTag("Player"))
            {
                return;
            }

            _triggered = true;
            if (_levelController != null)
            {
                _levelController.CompleteLevel(storyReveal);
            }
        }
    }
}
