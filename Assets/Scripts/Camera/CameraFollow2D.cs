using UnityEngine;

namespace EchoFault.CameraSystem
{
    /// <summary>
    /// Smooth 2D camera-follow controller using LateUpdate.
    /// Designed to be extendable for future fixed-screen puzzle rooms.
    /// </summary>
    public class CameraFollow2D : MonoBehaviour
    {
        public enum CameraMode
        {
            FollowTarget,
            FixedRoom
        }

        [Header("Target")]
        [Tooltip("Transform to follow (typically the Wanderer).")]
        [SerializeField] private Transform target;

        [Tooltip("World-space offset applied relative to the target.")]
        [SerializeField] private Vector2 offset = new Vector2(0f, 16f);

        [Header("Smoothing")]
        [Tooltip("Approximate time to reach the target. Lower values reduce lag.")]
        [SerializeField] private float smoothTime = 0.12f;

        [Header("Level Bounds")]
        [SerializeField] private bool useBounds = false;
        [SerializeField] private Vector2 minBounds = new Vector2(-1000f, -500f);
        [SerializeField] private Vector2 maxBounds = new Vector2(1000f, 500f);

        [SerializeField] private CameraMode mode = CameraMode.FollowTarget;

        private Camera _camera;
        private Vector3 _velocity;
        private Vector2 _fixedRoomCenter;

        public CameraMode Mode => mode;

        private void Awake()
        {
            _camera = GetComponent<Camera>();
        }

        public void SetBounds(Vector2 min, Vector2 max)
        {
            minBounds = min;
            maxBounds = max;
            useBounds = true;
        }

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
        }

        /// <summary>
        /// Locks the camera to a fixed room center (for future puzzle rooms).
        /// </summary>
        public void SetFixedRoom(Vector2 roomCenter)
        {
            _fixedRoomCenter = roomCenter;
            mode = CameraMode.FixedRoom;
        }

        /// <summary>
        /// Returns the camera to smooth target-following mode.
        /// </summary>
        public void ClearFixedRoom()
        {
            mode = CameraMode.FollowTarget;
        }

        private void LateUpdate()
        {
            Vector3 desiredPosition;

            if (mode == CameraMode.FixedRoom)
            {
                desiredPosition = new Vector3(_fixedRoomCenter.x, _fixedRoomCenter.y, transform.position.z);
            }
            else
            {
                if (target == null)
                {
                    return;
                }

                desiredPosition = new Vector3(
                    target.position.x + offset.x,
                    target.position.y + offset.y,
                    transform.position.z
                );
            }

            Vector3 nextPosition = Vector3.SmoothDamp(
                transform.position,
                desiredPosition,
                ref _velocity,
                smoothTime
            );

            if (useBounds)
            {
                nextPosition = ClampToBounds(nextPosition);
            }

            transform.position = nextPosition;
        }

        private Vector3 ClampToBounds(Vector3 pos)
        {
            float halfHeight = _camera != null && _camera.orthographic ? _camera.orthographicSize : 135f;
            float aspect = _camera != null ? _camera.aspect : (16f / 9f);
            float halfWidth = halfHeight * aspect;

            float minX = minBounds.x + halfWidth;
            float maxX = maxBounds.x - halfWidth;
            float minY = minBounds.y + halfHeight;
            float maxY = maxBounds.y - halfHeight;

            pos.x = minX <= maxX ? Mathf.Clamp(pos.x, minX, maxX) : (minBounds.x + maxBounds.x) * 0.5f;
            pos.y = minY <= maxY ? Mathf.Clamp(pos.y, minY, maxY) : (minBounds.y + maxBounds.y) * 0.5f;
            return pos;
        }
    }
}
