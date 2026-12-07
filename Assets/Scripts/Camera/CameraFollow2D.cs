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

        [SerializeField] private CameraMode mode = CameraMode.FollowTarget;

        private Vector3 _velocity;
        private Vector2 _fixedRoomCenter;

        public CameraMode Mode => mode;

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

            transform.position = Vector3.SmoothDamp(
                transform.position,
                desiredPosition,
                ref _velocity,
                smoothTime
            );
        }
    }
}
