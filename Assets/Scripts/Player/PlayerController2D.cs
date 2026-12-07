using UnityEngine;

namespace EchoFault.Player
{
    /// <summary>
    /// Precision 2D platformer controller for the Wanderer.
    /// Collects input in Update and applies physics-based movement in FixedUpdate.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(CapsuleCollider2D), typeof(SpriteRenderer))]
    public class PlayerController2D : MonoBehaviour
    {
        [Header("Horizontal Movement")]
        [Tooltip("Maximum horizontal speed in units per second.")]
        [SerializeField] private float moveSpeed = 180f;

        [Tooltip("Horizontal acceleration when input is held (units/s^2).")]
        [SerializeField] private float acceleration = 1400f;

        [Tooltip("Horizontal deceleration when no input is held (units/s^2).")]
        [SerializeField] private float friction = 1800f;

        [Header("Jump & Gravity")]
        [Tooltip("Initial upward velocity when jumping (units/s).")]
        [SerializeField] private float jumpVelocity = 360f;

        [Tooltip("Downward gravitational acceleration (units/s^2).")]
        [SerializeField] private float gravity = 980f;

        [Tooltip("Maximum downward fall speed (units/s).")]
        [SerializeField] private float maxFallSpeed = 600f;

        [Header("Jump Forgiveness")]
        [Tooltip("Grace period after leaving a ledge during which jumping is still allowed (seconds).")]
        [SerializeField] private float coyoteTime = 0.10f;

        [Tooltip("Time before landing during which a jump press is remembered (seconds).")]
        [SerializeField] private float jumpBufferTime = 0.12f;

        [Header("Ground Detection")]
        [Tooltip("Layers considered solid ground for jumping and landing.")]
        [SerializeField] private LayerMask groundLayer;

        [Tooltip("Height of the ground-check overlap box below the collider's feet.")]
        [SerializeField] private float groundCheckHeight = 2f;

        [Tooltip("Horizontal inset from the collider edges to prevent wall-snagging false positives.")]
        [SerializeField] private float groundCheckInset = 1f;

        private Rigidbody2D _rb;
        private CapsuleCollider2D _collider;
        private SpriteRenderer _spriteRenderer;

        private float _moveInput;
        private float _touchMoveInput;
        private float _coyoteTimer;
        private float _jumpBufferTimer;
        private bool _isGrounded;

        public bool IsGrounded => _isGrounded;
        public Vector2 CurrentVelocity => _rb != null ? _rb.velocity : Vector2.zero;
        public float CoyoteTimer => _coyoteTimer;
        public float JumpBufferTimer => _jumpBufferTimer;

        /// <summary>
        /// Sets the horizontal movement input coming from touch controls (-1 to 1).
        /// Combined with keyboard input in Update so both input methods work seamlessly.
        /// </summary>
        public void SetTouchMoveInput(float horizontal)
        {
            _touchMoveInput = Mathf.Clamp(horizontal, -1f, 1f);
        }

        /// <summary>
        /// Triggers a buffered jump request from either keyboard or touch input.
        /// </summary>
        public void RequestJump()
        {
            if (Time.timeScale <= 0f)
            {
                return;
            }

            _jumpBufferTimer = jumpBufferTime;
        }

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _collider = GetComponent<CapsuleCollider2D>();
            _spriteRenderer = GetComponent<SpriteRenderer>();

            ConfigureRigidbody();
        }

        private void Reset()
        {
            _rb = GetComponent<Rigidbody2D>();
            if (_rb != null)
            {
                ConfigureRigidbody();
            }

            int groundLayerIndex = LayerMask.NameToLayer("Ground");
            if (groundLayerIndex >= 0)
            {
                groundLayer = 1 << groundLayerIndex;
            }
        }

        private void ConfigureRigidbody()
        {
            _rb.bodyType = RigidbodyType2D.Dynamic;
            _rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            // Gravity is applied manually in FixedUpdate so the Inspector value (units/s^2)
            // directly controls vertical acceleration without conflicting with Physics2D.gravity.
            _rb.gravityScale = 0f;
            _rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            _rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        }

        private void Update()
        {
            // Ignore gameplay input while paused so buffered jumps do not trigger on unpause.
            if (Time.timeScale <= 0f)
            {
                _moveInput = 0f;
                return;
            }

            bool leftHeld = Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow);
            bool rightHeld = Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow);
            float keyboardInput = (rightHeld ? 1f : 0f) - (leftHeld ? 1f : 0f);
            _moveInput = Mathf.Clamp(keyboardInput + _touchMoveInput, -1f, 1f);

            if (_moveInput != 0f && _spriteRenderer != null)
            {
                _spriteRenderer.flipX = _moveInput < 0f;
            }

            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
            {
                RequestJump();
            }
        }

        private void FixedUpdate()
        {
            float dt = Time.fixedDeltaTime;
            Vector2 velocity = _rb.velocity;

            UpdateGroundState(velocity.y, dt);
            velocity.x = CalculateHorizontalVelocity(velocity.x, dt);
            velocity.y = CalculateVerticalVelocity(velocity.y, dt);

            _rb.velocity = velocity;
        }

        private void UpdateGroundState(float verticalVelocity, float dt)
        {
            _isGrounded = CheckGrounded();

            // Refresh coyote time only when grounded and not moving upward (prevents
            // re-triggering a jump on the very first frame after takeoff).
            if (_isGrounded && verticalVelocity <= 0.01f)
            {
                _coyoteTimer = coyoteTime;
            }
            else
            {
                _coyoteTimer = Mathf.Max(0f, _coyoteTimer - dt);
            }

            if (_jumpBufferTimer > 0f)
            {
                _jumpBufferTimer = Mathf.Max(0f, _jumpBufferTimer - dt);
            }
        }

        private float CalculateHorizontalVelocity(float currentX, float dt)
        {
            if (_moveInput != 0f)
            {
                float targetX = _moveInput * moveSpeed;
                return Mathf.MoveTowards(currentX, targetX, acceleration * dt);
            }

            return Mathf.MoveTowards(currentX, 0f, friction * dt);
        }

        private float CalculateVerticalVelocity(float currentY, float dt)
        {
            // Execute jump if a jump input is buffered and coyote time is still active.
            if (_jumpBufferTimer > 0f && _coyoteTimer > 0f)
            {
                _jumpBufferTimer = 0f;
                _coyoteTimer = 0f;
                _isGrounded = false;
                return jumpVelocity;
            }

            if (!_isGrounded)
            {
                currentY -= gravity * dt;
                if (currentY < -maxFallSpeed)
                {
                    currentY = -maxFallSpeed;
                }
            }
            else if (currentY < 0f)
            {
                // Keep a tiny downward velocity or zero out residual fall speed on ground.
                currentY = 0f;
            }

            return currentY;
        }

        private bool CheckGrounded()
        {
            Bounds bounds = _collider.bounds;
            float checkWidth = Mathf.Max(1f, bounds.size.x - groundCheckInset * 2f);
            Vector2 checkSize = new Vector2(checkWidth, groundCheckHeight);
            Vector2 checkCenter = new Vector2(bounds.center.x, bounds.min.y - groundCheckHeight * 0.5f);

            // Single-hit OverlapBox avoids array allocations in FixedUpdate.
            return Physics2D.OverlapBox(checkCenter, checkSize, 0f, groundLayer) != null;
        }

        private void OnDrawGizmosSelected()
        {
            if (_collider == null)
            {
                _collider = GetComponent<CapsuleCollider2D>();
            }

            if (_collider == null)
            {
                return;
            }

            Bounds bounds = _collider.bounds;
            float checkWidth = Mathf.Max(1f, bounds.size.x - groundCheckInset * 2f);
            Vector2 checkSize = new Vector2(checkWidth, groundCheckHeight);
            Vector2 checkCenter = new Vector2(bounds.center.x, bounds.min.y - groundCheckHeight * 0.5f);

            Gizmos.color = _isGrounded ? Color.green : Color.red;
            Gizmos.DrawWireCube(checkCenter, checkSize);
        }
    }
}
