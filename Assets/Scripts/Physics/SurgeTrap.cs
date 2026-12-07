using UnityEngine;
using EchoFault.Systems;

namespace EchoFault.PhysicsSystems
{
    /// <summary>
    /// Signature learnable ECHO//FAULT trap: an energy conduit that telegraphs
    /// with a bright amber warning and audio cue before firing a brief lethal plasma surge.
    /// Can operate either on proximity trigger (Section C surprise) or periodic cycle (Section D).
    /// </summary>
    public class SurgeTrap : MonoBehaviour, IResettable
    {
        public enum ActivationMode
        {
            ProximityTrigger,
            PeriodicCycle
        }

        [Header("Mode & Timing")]
        [SerializeField] private ActivationMode mode = ActivationMode.ProximityTrigger;
        [SerializeField] private float telegraphDuration = 0.55f;
        [SerializeField] private float activeDuration = 0.40f;
        [SerializeField] private float cooldownDuration = 1.25f;
        [SerializeField] private float initialDelay = 0f;

        [Header("References")]
        [SerializeField] private SpriteRenderer emitterRenderer;
        [SerializeField] private GameObject beamObject;
        [SerializeField] private Collider2D beamHazardCollider;

        private AudioManager _audioManager;
        private State _state = State.Idle;
        private float _timer;

        private enum State
        {
            Idle,
            Telegraph,
            Active,
            Cooldown
        }

        private void Awake()
        {
            _audioManager = FindObjectOfType<AudioManager>();
            ResetState();
        }

        private void Update()
        {
            if (_state == State.Idle)
            {
                if (mode == ActivationMode.PeriodicCycle)
                {
                    _timer -= Time.deltaTime;
                    if (_timer <= 0f)
                    {
                        BeginTelegraph();
                    }
                }
                return;
            }

            _timer -= Time.deltaTime;

            if (_state == State.Telegraph)
            {
                if (emitterRenderer != null)
                {
                    float flash = 0.65f + 0.35f * Mathf.Sin(Time.time * 28f);
                    emitterRenderer.color = new Color(1f, 0.72f * flash, 0.25f, 1f);
                }

                if (_timer <= 0f)
                {
                    BeginActive();
                }
            }
            else if (_state == State.Active && _timer <= 0f)
            {
                BeginCooldown();
            }
            else if (_state == State.Cooldown && _timer <= 0f)
            {
                if (mode == ActivationMode.PeriodicCycle)
                {
                    BeginTelegraph();
                }
                else
                {
                    _state = State.Idle;
                    SetEmitterIdleVisual();
                }
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (mode != ActivationMode.ProximityTrigger || _state != State.Idle)
            {
                return;
            }

            if (other.CompareTag("Player"))
            {
                BeginTelegraph();
            }
        }

        private void BeginTelegraph()
        {
            _state = State.Telegraph;
            _timer = telegraphDuration;
            if (_audioManager != null)
            {
                _audioManager.PlayTrap();
            }
        }

        private void BeginActive()
        {
            _state = State.Active;
            _timer = activeDuration;
            if (emitterRenderer != null)
            {
                emitterRenderer.color = new Color(1f, 0.32f, 0.24f, 1f);
            }

            if (beamObject != null)
            {
                beamObject.SetActive(true);
            }

            if (beamHazardCollider != null)
            {
                beamHazardCollider.enabled = true;
            }
        }

        private void BeginCooldown()
        {
            _state = State.Cooldown;
            _timer = cooldownDuration;
            SetEmitterIdleVisual();
            if (beamObject != null)
            {
                beamObject.SetActive(false);
            }

            if (beamHazardCollider != null)
            {
                beamHazardCollider.enabled = false;
            }
        }

        private void SetEmitterIdleVisual()
        {
            if (emitterRenderer != null)
            {
                emitterRenderer.color = new Color(0.65f, 0.75f, 0.85f, 1f);
            }
        }

        public void ResetState()
        {
            _state = State.Idle;
            _timer = mode == ActivationMode.PeriodicCycle ? initialDelay : 0f;
            SetEmitterIdleVisual();

            if (beamObject != null)
            {
                beamObject.SetActive(false);
            }

            if (beamHazardCollider != null)
            {
                beamHazardCollider.enabled = false;
            }
        }
    }
}
