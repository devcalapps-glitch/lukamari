using System;
using UnityEngine;

namespace Lukamari.Sound
{
    /// <summary>
    /// Thrown Pebble distraction ability for Hiders.
    /// Emits a 10.0m sound ripple at the impact point with an 8.0s cooldown (docs/game_design_and_ai.md).
    /// </summary>
    public sealed class PebbleThrower : MonoBehaviour
    {
        [Header("Tuning (v1.0)")]
        [SerializeField] private float throwRange = 7.5f;
        [SerializeField] private float noiseRadius = 10.0f;
        [SerializeField] private float cooldownSec = 8.0f;
        [SerializeField] private LayerMask obstacleLayers = ~0;

        private float _nextAvailableTime;
        private int _instanceId;

        public bool IsReady => Time.time >= _nextAvailableTime;
        public float CooldownRemaining => Mathf.Max(0f, _nextAvailableTime - Time.time);
        public float CooldownNormalized => cooldownSec > 0f ? Mathf.Clamp01(CooldownRemaining / cooldownSec) : 0f;

        public event Action<Vector3> OnPebbleLanded;

        private void Awake()
        {
            _instanceId = gameObject.GetInstanceID();
        }

        /// <summary>
        /// Throws a pebble along the character's forward vector up to throwRange (clipped by walls).
        /// </summary>
        public bool TryThrowForward()
        {
            Vector3 origin = transform.position + Vector3.up * 0.8f;
            Vector3 dir = transform.forward;
            dir.y = 0f;
            dir.Normalize();

            float dist = throwRange;
            if (Physics.Raycast(origin, dir, out RaycastHit hit, throwRange, obstacleLayers, QueryTriggerInteraction.Ignore))
            {
                dist = Mathf.Max(0.5f, hit.distance - 0.3f);
            }

            Vector3 impactPoint = transform.position + dir * dist;
            return TryThrowAt(impactPoint);
        }

        public bool TryThrowAt(Vector3 targetWorldPosition)
        {
            if (!IsReady)
            {
                return false;
            }

            Vector3 delta = targetWorldPosition - transform.position;
            delta.y = 0f;
            if (delta.magnitude > throwRange)
            {
                targetWorldPosition = transform.position + delta.normalized * throwRange;
            }

            _nextAvailableTime = Time.time + cooldownSec;

            if (SoundRippleManager.Instance != null)
            {
                SoundRippleManager.Instance.EmitRipple(
                    targetWorldPosition,
                    noiseRadius,
                    SoundSourceType.THROWN_PEBBLE,
                    _instanceId);
            }

            OnPebbleLanded?.Invoke(targetWorldPosition);
            return true;
        }
    }
}
