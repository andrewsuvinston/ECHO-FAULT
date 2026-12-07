using UnityEngine;

namespace EchoFault.Systems
{
    /// <summary>
    /// Checkpoint terminal that records the Wanderer's respawn point on touch.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class Checkpoint : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer indicatorRenderer;
        [SerializeField] private Color inactiveColor = new Color(0.28f, 0.36f, 0.46f, 1f);
        [SerializeField] private Color activeColor = new Color(0.35f, 0.94f, 1f, 1f);
        [SerializeField] private Vector2 spawnOffset = new Vector2(0f, 12f);

        private bool _activated;
        private LevelController _levelController;

        public Vector3 SpawnPosition => transform.position + (Vector3)spawnOffset;

        private void Awake()
        {
            if (indicatorRenderer == null)
            {
                indicatorRenderer = GetComponent<SpriteRenderer>();
            }

            _levelController = FindObjectOfType<LevelController>();
            SetActivated(false);
        }

        public void SetActivated(bool activated)
        {
            _activated = activated;
            if (indicatorRenderer != null)
            {
                indicatorRenderer.color = activated ? activeColor : inactiveColor;
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_activated || !other.CompareTag("Player"))
            {
                return;
            }

            if (_levelController != null)
            {
                _levelController.ActivateCheckpoint(this);
            }
        }
    }
}
