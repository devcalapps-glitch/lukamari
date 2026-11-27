using UnityEngine;

namespace Lukamari.Input
{
    /// <summary>
    /// Reads local mobile UI controls (VirtualJoystick + action buttons) with optional
    /// keyboard fallback for Unity Editor playtesting.
    /// </summary>
    public sealed class LocalPlayerInput : MonoBehaviour, IInputProvider
    {
        [SerializeField] private VirtualJoystick virtualJoystick;
        [SerializeField] private bool enableKeyboardFallback = true;

        private bool _sprintButtonHeld;
        private bool _interactButtonQueued;

        /// <summary>
        /// Hook up to the Sprint UI button's PointerDown / PointerUp events.
        /// </summary>
        public void SetSprintHeld(bool isHeld)
        {
            _sprintButtonHeld = isHeld;
        }

        /// <summary>
        /// Hook up to the Context Action (Hide / Dhap / Throw) UI button's OnClick event.
        /// </summary>
        public void TriggerInteract()
        {
            _interactButtonQueued = true;
        }

        public InputFrame GetInput()
        {
            Vector2 move = virtualJoystick != null ? virtualJoystick.Direction : Vector2.zero;
            bool sprint = _sprintButtonHeld;
            bool interact = _interactButtonQueued;
            _interactButtonQueued = false;

#if UNITY_EDITOR || UNITY_STANDALONE
            if (enableKeyboardFallback && move.sqrMagnitude < 0.001f)
            {
                float x = UnityEngine.Input.GetAxisRaw("Horizontal");
                float y = UnityEngine.Input.GetAxisRaw("Vertical");
                move = new Vector2(x, y);
            }

            if (enableKeyboardFallback)
            {
                if (UnityEngine.Input.GetKey(KeyCode.LeftShift) || UnityEngine.Input.GetKey(KeyCode.RightShift))
                {
                    sprint = true;
                }

                if (UnityEngine.Input.GetKeyDown(KeyCode.E) || UnityEngine.Input.GetKeyDown(KeyCode.Space))
                {
                    interact = true;
                }
            }
#endif

            return new InputFrame(move, sprint, interact);
        }
    }
}
