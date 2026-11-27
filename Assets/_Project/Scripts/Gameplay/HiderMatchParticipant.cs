using System;
using Lukamari.Movement;
using Lukamari.Stealth;
using UnityEngine;

namespace Lukamari.Gameplay
{
    /// <summary>
    /// Tracks a Hider's capture/rescue state during a match.
    /// </summary>
    [RequireComponent(typeof(CharacterMotor))]
    public sealed class HiderMatchParticipant : MonoBehaviour
    {
        private CharacterMotor _motor;
        private CharacterController _characterController;
        private HiderStealthController _stealth;

        public HiderMatchState State { get; private set; } = HiderMatchState.Active;
        public bool IsCaptured => State == HiderMatchState.Captured;
        public bool IsHidden => _stealth != null && _stealth.IsHidden;

        public event Action<HiderMatchParticipant> OnCaptured;
        public event Action<HiderMatchParticipant> OnRescued;

        private void Awake()
        {
            _motor = GetComponent<CharacterMotor>();
            _characterController = GetComponent<CharacterController>();
            _stealth = GetComponent<HiderStealthController>();
        }

        public void Capture(Vector3 dhapPerimeterSlot)
        {
            if (State == HiderMatchState.Captured)
            {
                return;
            }

            if (_stealth != null && _stealth.IsHidden)
            {
                _stealth.ExitCurrentSpot();
            }

            State = HiderMatchState.Captured;
            SetControlEnabled(false);
            transform.position = dhapPerimeterSlot;

            OnCaptured?.Invoke(this);
        }

        public void Rescue()
        {
            if (State != HiderMatchState.Captured)
            {
                return;
            }

            State = HiderMatchState.Active;
            SetControlEnabled(true);

            OnRescued?.Invoke(this);
        }

        public void ResetForMatch()
        {
            if (_stealth != null && _stealth.IsHidden)
            {
                _stealth.ExitCurrentSpot();
            }

            State = HiderMatchState.Active;
            SetControlEnabled(true);
        }

        private void SetControlEnabled(bool enabledState)
        {
            if (_characterController != null)
            {
                _characterController.enabled = enabledState;
            }

            if (_motor != null)
            {
                _motor.enabled = enabledState;
            }
        }
    }
}
