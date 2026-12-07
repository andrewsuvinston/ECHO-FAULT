using UnityEngine;
using EchoFault.Systems;

namespace EchoFault.PhysicsSystems
{
    /// <summary>
    /// Unstable corrupted platform trap.
    /// Clue: Cracked amber/cyan appearance + jitter telegraph on step.
    /// Activation: Player stands on top.
    /// Behaviour: Shakes for warningDuration, then drops out briefly before reforming.
    /// </summary>
    [RequireComponent(typeof(Collider2D), typeof(SpriteRenderer))]
    public class CollapsingPlatform : MonoBehaviour, IResettable
    {
        [SerializeField] private float warningDuration = 0.45f;
        [SerializeField] private float respawnDelay = 2.4f;
        [SerializeField] private float shakeAmplitude = 1.5f;

        private Collider2D _collider;
        private SpriteRenderer _renderer;
        private AudioManager _audioManager;

        private Vector3 _originPos;
        private Color _baseColor;
        private float _stateTimer;
        private State _state = State.Idle;

        private enum State
        {
            Idle,
            Warning,
            Collapsed
        }

        private void Awake()
        {
            _collider = GetComponent<Collider2D>();
            _renderer = GetComponent<SpriteRenderer>();
            _audioManager = FindObjectOfType<AudioManager>();
            _originPos = transform.position;
            _baseColor = _renderer.color;
        }

        private void Update()
        {
            if (_state == State.Idle)
            {
                return;
            }

            _stateTimer -= Time.deltaTime;

            if (_state == State.Warning)
            {
                float jitterX = Mathf.Sin(Time.time * 55f) * shakeAmplitude;
                transform.position = _originPos + new Vector3(jitterX, 0f, 0f);
                _renderer.color = Color.Lerp(_baseColor, new Color(1f, 0.55f, 0.25f, 1f), 0.65f);

                if (_stateTimer <= 0f)
                {
                    EnterCollapsed();
                }
            }
            else if (_state == State.Collapsed && _stateTimer <= 0f)
            {
                ResetState();
            }
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (_state != State.Idle || !collision.gameObject.CompareTag("Player"))
            {
                return;
            }

            if (collision.transform.position.y > transform.position.y)
            {
                _state = State.Warning;
                _stateTimer = warningDuration;
                if (_audioManager != null)
                {
                    _audioManager.PlayTrap();
                }
            }
        }

        private void EnterCollapsed()
        {
            _state = State.Collapsed;
            _stateTimer = respawnDelay;
            transform.position = _originPos;
            _collider.enabled = false;
            _renderer.color = new Color(_baseColor.r, _baseColor.g, _baseColor.b, 0.14f);
        }

        public void ResetState()
        {
            _state = State.Idle;
            _stateTimer = 0f;
            transform.position = _originPos;
            _collider.enabled = true;
            _renderer.color = _baseColor;
        }
    }
}
