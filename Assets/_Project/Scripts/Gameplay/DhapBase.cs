using System;
using UnityEngine;

namespace Lukamari.Gameplay
{
    /// <summary>
    /// The Dhap (Home Base — peepal tree, temple pillar, or painted wall).
    /// Active Hiders within 2.2m can tag Dhap (instant tap or 0.6s channel) to rescue
    /// all captured teammates or claim an instant solo bonus win.
    /// </summary>
    public sealed class DhapBase : MonoBehaviour
    {
        [Header("Tuning (v1.0)")]
        [SerializeField] private float interactionRadius = 2.2f;
        [SerializeField] private float channelDurationSec = 0.6f;
        [SerializeField] private bool allowInstantTap = true;

        [Header("Captured Perimeter Slots")]
        [SerializeField] private float capturedPerimeterRadius = 2.6f;
        [SerializeField] private MatchFlowController matchFlow;

        private HiderMatchParticipant _channelingHider;
        private float _channelTimer;

        public float InteractionRadius => interactionRadius;
        public float ChannelProgress => channelDurationSec > 0f ? Mathf.Clamp01(_channelTimer / channelDurationSec) : 1f;

        public event Action<HiderMatchParticipant, int> OnDhapTagCompleted;

        public void Configure(float radius)
        {
            interactionRadius = Mathf.Max(0.5f, radius);
        }

        public bool IsWithinRange(Vector3 worldPos)
        {
            Vector3 delta = worldPos - transform.position;
            delta.y = 0f;
            return delta.sqrMagnitude <= interactionRadius * interactionRadius;
        }

        /// <summary>
        /// Returns a deterministic waiting position around the Dhap perimeter for captured Hiders.
        /// </summary>
        public Vector3 GetCapturedSlotPosition(int slotIndex)
        {
            float angleDeg = (slotIndex % 4) * 90f + 45f;
            float rad = angleDeg * Mathf.Deg2Rad;
            Vector3 offset = new Vector3(Mathf.Cos(rad), 0f, Mathf.Sin(rad)) * capturedPerimeterRadius;
            return transform.position + offset;
        }

        /// <summary>
        /// Called when a Hider taps the Dhap / Interact button near the base.
        /// </summary>
        public bool TryTriggerDhapTag(HiderMatchParticipant hider)
        {
            if (hider == null || hider.IsCaptured || matchFlow == null || matchFlow.Phase != MatchPhase.HuntAndSneak)
            {
                return false;
            }

            if (!IsWithinRange(hider.transform.position))
            {
                return false;
            }

            if (allowInstantTap || channelDurationSec <= 0f)
            {
                CompleteTag(hider);
                return true;
            }

            _channelingHider = hider;
            _channelTimer = 0f;
            return true;
        }

        public void CancelChannel(HiderMatchParticipant hider)
        {
            if (_channelingHider == hider)
            {
                _channelingHider = null;
                _channelTimer = 0f;
            }
        }

        private void Update()
        {
            if (_channelingHider == null)
            {
                return;
            }

            if (_channelingHider.IsCaptured ||
                matchFlow == null ||
                matchFlow.Phase != MatchPhase.HuntAndSneak ||
                !IsWithinRange(_channelingHider.transform.position))
            {
                _channelingHider = null;
                _channelTimer = 0f;
                return;
            }

            _channelTimer += Time.deltaTime;
            if (_channelTimer >= channelDurationSec)
            {
                HiderMatchParticipant completedBy = _channelingHider;
                _channelingHider = null;
                _channelTimer = 0f;
                CompleteTag(completedBy);
            }
        }

        private void CompleteTag(HiderMatchParticipant hider)
        {
            int rescuedCount = matchFlow.HandleDhapTagged(hider);
            OnDhapTagCompleted?.Invoke(hider, rescuedCount);
        }
    }
}
