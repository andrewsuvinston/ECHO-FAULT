using UnityEngine;
using EchoFault.Systems;

namespace EchoFault.PhysicsSystems
{
    /// <summary>
    /// Smoothly shuttles a platform between two offsets and carries the Wanderer cleanly.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class MovingPlatform : MonoBehaviour, IResettable
    {
        [SerializeField] private Vector2 travelOffset = new Vector2(80f, 0f);
        [SerializeField] private float speed = 55f;
        [SerializeField] private float pauseDuration = 0.35f;

        private Vector3 _startPos;
        private Vector3 _endPos;
        private Vector3 _targetPos;
        private float _pauseTimer;

        private void Awake()
        {
            _startPos = transform.position;
            _endPos = _startPos + (Vector3)travelOffset;
            _targetPos = _endPos;
        }

        private void FixedUpdate()
        {
            if (_pauseTimer > 0f)
            {
                _pauseTimer -= Time.fixedDeltaTime;
                return;
            }

            Vector3 nextPos = Vector3.MoveTowards(transform.position, _targetPos, speed * Time.fixedDeltaTime);
            transform.position = nextPos;

            if ((nextPos - _targetPos).sqrMagnitude < 0.01f)
            {
                _targetPos = (_targetPos == _endPos) ? _startPos : _endPos;
                _pauseTimer = pauseDuration;
            }
        }

        public void ResetState()
        {
            transform.position = _startPos;
            _targetPos = _endPos;
            _pauseTimer = 0f;
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag("Player") && collision.transform.position.y > transform.position.y)
            {
                collision.transform.SetParent(transform);
            }
        }

        private void OnCollisionExit2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag("Player") && collision.transform.parent == transform)
            {
                collision.transform.SetParent(null);
            }
        }
    }
}
