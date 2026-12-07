using UnityEngine;

namespace EchoFault.Systems
{
    /// <summary>
    /// Static hazard trigger (corrupted spikes, pits, active energy beams)
    /// that respawns the Wanderer at the active checkpoint.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class HazardZone : MonoBehaviour
    {
        private LevelController _levelController;

        private void Awake()
        {
            _levelController = FindObjectOfType<LevelController>();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player"))
            {
                return;
            }

            if (_levelController != null)
            {
                _levelController.TriggerPlayerFailure();
            }
        }
    }
}
