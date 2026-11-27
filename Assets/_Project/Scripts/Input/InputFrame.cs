using UnityEngine;

namespace Lukamari.Input
{
    /// <summary>
    /// Immutable per-tick input snapshot shared across Local, AI, and Network (20 Hz) providers.
    /// Value type to guarantee zero heap allocations.
    /// </summary>
    public readonly struct InputFrame
    {
        public readonly Vector2 Move;
        public readonly bool Sprint;
        public readonly bool Interact;

        public InputFrame(Vector2 move, bool sprint, bool interact)
        {
            Move = move.sqrMagnitude > 1f ? move.normalized : move;
            Sprint = sprint;
            Interact = interact;
        }

        public static readonly InputFrame Empty = new InputFrame(Vector2.zero, false, false);
    }
}
