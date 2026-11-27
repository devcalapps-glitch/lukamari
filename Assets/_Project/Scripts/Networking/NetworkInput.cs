using Lukamari.Input;
using UnityEngine;

namespace Lukamari.Networking
{
    /// <summary>
    /// Host-side IInputProvider for a remote human player slot.
    /// Updated at 20 Hz from client input packets; zero per-frame allocations.
    /// </summary>
    public sealed class NetworkInput : MonoBehaviour, IInputProvider
    {
        private Vector2 _move;
        private bool _sprint;
        private bool _interactQueued;
        private float _lastPacketTime;

        public ulong OwnerClientId { get; private set; }
        public float LastPacketTime => _lastPacketTime;

        public void BindClient(ulong clientId)
        {
            OwnerClientId = clientId;
            _move = Vector2.zero;
            _sprint = false;
            _interactQueued = false;
            _lastPacketTime = Time.time;
        }

        /// <summary>
        /// Called on the Host when a 20 Hz client input payload arrives.
        /// </summary>
        public void ApplyRemoteInput(Vector2 move, bool sprint, bool interact)
        {
            _move = move.sqrMagnitude > 1f ? move.normalized : move;
            _sprint = sprint;
            if (interact)
            {
                _interactQueued = true;
            }

            _lastPacketTime = Time.time;
        }

        public InputFrame GetInput()
        {
            bool interact = _interactQueued;
            _interactQueued = false;
            return new InputFrame(_move, _sprint, interact);
        }
    }
}
