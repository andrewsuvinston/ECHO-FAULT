using UnityEngine;
using EchoFault.Systems;

namespace EchoFault.Player
{
    /// <summary>
    /// Observes PlayerController2D state transitions to trigger jump and landing SFX
    /// without altering the core movement controller.
    /// </summary>
    [RequireComponent(typeof(PlayerController2D))]
    public class PlayerAudioFeedback : MonoBehaviour
    {
        [SerializeField] private AudioManager audioManager;

        private PlayerController2D _controller;
        private bool _wasGrounded;
        private float _previousVerticalVelocity;

        private void Awake()
        {
            _controller = GetComponent<PlayerController2D>();
            if (audioManager == null)
            {
                audioManager = FindObjectOfType<AudioManager>();
            }
        }

        private void Start()
        {
            _wasGrounded = _controller.IsGrounded;
        }

        private void FixedUpdate()
        {
            if (audioManager == null || _controller == null)
            {
                return;
            }

            bool isGrounded = _controller.IsGrounded;
            float vy = _controller.CurrentVelocity.y;

            // Detect jump takeoff
            if (!isGrounded && vy > 180f && _previousVerticalVelocity <= 50f)
            {
                audioManager.PlayJump();
            }
            // Detect landing after falling
            else if (isGrounded && !_wasGrounded && _previousVerticalVelocity < -40f)
            {
                audioManager.PlayLand();
            }

            _wasGrounded = isGrounded;
            _previousVerticalVelocity = vy;
        }
    }
}
