using UnityEngine;

namespace EchoFault.Systems
{
    /// <summary>
    /// World-space terminal clue that reveals a concise atmospheric prompt
    /// when the Wanderer approaches, without cluttering the screen.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class EnvironmentalClue : MonoBehaviour
    {
        [SerializeField] private string message = "// SIGNAL DETECTED";
        [SerializeField] private TextMesh worldText;
        [SerializeField] private float fadeSpeed = 8f;

        private bool _playerNearby;
        private float _alpha;

        private void Awake()
        {
            if (worldText != null)
            {
                worldText.text = message;
                Color c = worldText.color;
                c.a = 0f;
                worldText.color = c;
            }
        }

        public void SetMessage(string text)
        {
            message = text;
            if (worldText != null)
            {
                worldText.text = text;
            }
        }

        private void Update()
        {
            if (worldText == null)
            {
                return;
            }

            float target = _playerNearby ? 1f : 0f;
            if (!Mathf.Approximately(_alpha, target))
            {
                _alpha = Mathf.MoveTowards(_alpha, target, Time.deltaTime * fadeSpeed);
                Color c = worldText.color;
                c.a = _alpha;
                worldText.color = c;
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                _playerNearby = true;
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                _playerNearby = false;
            }
        }
    }
}
