using Lukamari.Input;
using UnityEngine;

namespace Lukamari.AI
{
    /// <summary>
    /// Unified IInputProvider driven by SeekerAIController or HiderAIController.
    /// Can be hot-swapped onto any CharacterMotor in 1 frame for seamless bot backfill.
    /// </summary>
    public sealed class AIControllerInput : MonoBehaviour, IInputProvider
    {
        [SerializeField] private float isometricYawDegrees = 45f;

        private Vector2 _move;
        private bool _sprint;
        private bool _interactQueued;
        private Vector3 _isoForward;
        private Vector3 _isoRight;

        private void Awake()
        {
            CacheIsometricBasis(isometricYawDegrees);
        }

        public void CacheIsometricBasis(float yawDegrees)
        {
            isometricYawDegrees = yawDegrees;
            Quaternion yawRot = Quaternion.Euler(0f, yawDegrees, 0f);
            _isoForward = yawRot * Vector3.forward;
            _isoRight = yawRot * Vector3.right;
        }

        /// <summary>
        /// Converts a world-space horizontal direction into the isometric 2D joystick space
        /// expected by CharacterMotor.
        /// </summary>
        public void SetWorldMoveDirection(Vector3 worldDirection, bool sprint)
        {
            worldDirection.y = 0f;
            float sqrMag = worldDirection.sqrMagnitude;
            if (sqrMag < 0.0001f)
            {
                _move = Vector2.zero;
                _sprint = false;
                return;
            }

            Vector3 dir = worldDirection / Mathf.Sqrt(sqrMag);
            _move = new Vector2(Vector3.Dot(dir, _isoRight), Vector3.Dot(dir, _isoForward));
            _sprint = sprint;
        }

        public void StopMoving()
        {
            _move = Vector2.zero;
            _sprint = false;
        }

        public void QueueInteract()
        {
            _interactQueued = true;
        }

        public InputFrame GetInput()
        {
            bool interact = _interactQueued;
            _interactQueued = false;
            return new InputFrame(_move, _sprint, interact);
        }
    }
}
