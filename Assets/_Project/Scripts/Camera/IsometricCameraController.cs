using UnityEngine;

namespace Lukamari.CameraSystem
{
    /// <summary>
    /// Fixed 45-degree 2.5D isometric camera with smooth target tracking.
    /// Zero per-frame allocations.
    /// </summary>
    public sealed class IsometricCameraController : MonoBehaviour
    {
        [Header("Target")]
        [SerializeField] private Transform target;

        [Header("Isometric Framing")]
        [SerializeField] private Vector3 offset = new Vector3(-10f, 14f, -10f);
        [SerializeField] private Vector3 eulerAngles = new Vector3(45f, 45f, 0f);

        [Header("Smoothing")]
        [SerializeField] private float smoothTime = 0.14f;

        private Vector3 _currentVelocity;

        public Transform Target => target;

        private void OnValidate()
        {
            transform.rotation = Quaternion.Euler(eulerAngles);
        }

        private void LateUpdate()
        {
            if (target == null)
            {
                return;
            }

            Vector3 desiredPosition = target.position + offset;
            transform.position = Vector3.SmoothDamp(
                transform.position,
                desiredPosition,
                ref _currentVelocity,
                smoothTime);
            transform.rotation = Quaternion.Euler(eulerAngles);
        }

        public void SetTarget(Transform newTarget, bool snapImmediately = false)
        {
            target = newTarget;
            if (snapImmediately && target != null)
            {
                _currentVelocity = Vector3.zero;
                transform.position = target.position + offset;
                transform.rotation = Quaternion.Euler(eulerAngles);
            }
        }
    }
}
