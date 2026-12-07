using UnityEngine;

namespace EchoFault.Systems
{
    /// <summary>
    /// Optional hidden Echo Fragment collectible.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class CollectibleSecret : MonoBehaviour
    {
        [SerializeField] private float bobAmplitude = 3f;
        [SerializeField] private float bobFrequency = 3f;

        private Vector3 _origin;
        private bool _collected;
        private LevelController _levelController;

        private void Awake()
        {
            _origin = transform.position;
            _levelController = FindObjectOfType<LevelController>();
        }

        private void Update()
        {
            if (_collected)
            {
                return;
            }

            float offset = Mathf.Sin(Time.time * bobFrequency) * bobAmplitude;
            transform.position = _origin + new Vector3(0f, offset, 0f);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_collected || !other.CompareTag("Player"))
            {
                return;
            }

            _collected = true;
            if (_levelController != null)
            {
                _levelController.RegisterSecretCollected();
            }

            gameObject.SetActive(false);
        }
    }
}
