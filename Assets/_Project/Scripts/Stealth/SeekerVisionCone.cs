using System;
using System.Collections.Generic;
using Lukamari.Movement;
using UnityEngine;

namespace Lukamari.Stealth
{
    /// <summary>
    /// Seeker line-of-sight detection inside the Day/Dusk vision cone.
    /// Uses non-allocating OverlapSphereNonAlloc and Raycast checks.
    /// </summary>
    public sealed class SeekerVisionCone : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] private VisionConfig config;
        [SerializeField] private TimeOfDay timeOfDay = TimeOfDay.MORNING_GOLD;
        [SerializeField] private float eyeHeight = 1.2f;

        [Header("Layers")]
        [SerializeField] private LayerMask hiderLayers = ~0;
        [SerializeField] private LayerMask obstacleLayers = ~0;

        [Header("References")]
        [SerializeField] private CharacterMotor seekerMotor;

        private const int MaxCandidates = 16;
        private readonly Collider[] _overlapBuffer = new Collider[MaxCandidates];
        private readonly HashSet<HiderStealthController> _visibleHiders = new HashSet<HiderStealthController>();
        private readonly HashSet<HiderStealthController> _nextVisible = new HashSet<HiderStealthController>();
        private readonly List<HiderStealthController> _lostBuffer = new List<HiderStealthController>(MaxCandidates);

        public VisionConfig Config => config;
        public TimeOfDay CurrentTimeOfDay => timeOfDay;
        public float CurrentConeAngle => config != null ? config.GetConeAngle(timeOfDay) : 75f;
        public float CurrentViewRange => config != null ? config.GetViewRange(timeOfDay) : 11f;
        public LayerMask ObstacleLayers => obstacleLayers;
        public int VisibleHiderCount => _visibleHiders.Count;

        public event Action<HiderStealthController> OnHiderSpotted;
        public event Action<HiderStealthController> OnHiderLost;

        private void Awake()
        {
            if (config == null)
            {
                config = ScriptableObject.CreateInstance<VisionConfig>();
            }

            if (seekerMotor == null)
            {
                seekerMotor = GetComponent<CharacterMotor>();
            }
        }

        public void SetTimeOfDay(TimeOfDay newTimeOfDay)
        {
            timeOfDay = newTimeOfDay;
        }

        private void Update()
        {
            ScanForHiders();
        }

        private void ScanForHiders()
        {
            float range = CurrentViewRange;
            float halfAngleCos = Mathf.Cos(CurrentConeAngle * 0.5f * Mathf.Deg2Rad);
            bool isFlashlight = config.IsFlashlightMode(timeOfDay);

            Vector3 eyeOrigin = transform.position + Vector3.up * eyeHeight;
            Vector3 forwardFlat = transform.forward;
            forwardFlat.y = 0f;
            forwardFlat.Normalize();

            _nextVisible.Clear();

            int hitCount = Physics.OverlapSphereNonAlloc(
                transform.position,
                range,
                _overlapBuffer,
                hiderLayers,
                QueryTriggerInteraction.Ignore);

            for (int i = 0; i < hitCount; i++)
            {
                Collider col = _overlapBuffer[i];
                if (col == null)
                {
                    continue;
                }

                HiderStealthController hider = col.GetComponentInParent<HiderStealthController>();
                if (hider == null || hider.gameObject == gameObject)
                {
                    continue;
                }

                Vector3 targetPos = hider.transform.position + Vector3.up * eyeHeight;
                Vector3 toTarget = targetPos - eyeOrigin;
                float distance = toTarget.magnitude;
                if (distance > range || distance < 0.01f)
                {
                    continue;
                }

                // Concealment check: hidden Hiders are invisible unless Dusk flashlight reveals low-concealment cover
                if (hider.IsHidden)
                {
                    bool revealedByFlashlight = isFlashlight
                        && distance <= config.duskFlashlightRevealRange
                        && hider.CurrentConcealmentRating < config.duskFlashlightRevealThreshold;

                    if (!revealedByFlashlight)
                    {
                        continue;
                    }
                }

                Vector3 flatDir = new Vector3(toTarget.x, 0f, toTarget.z).normalized;
                if (Vector3.Dot(forwardFlat, flatDir) < halfAngleCos)
                {
                    continue;
                }

                // Line-of-sight check against solid walls & tall props
                if (!Physics.Raycast(eyeOrigin, toTarget / distance, distance, obstacleLayers, QueryTriggerInteraction.Ignore))
                {
                    _nextVisible.Add(hider);
                    if (_visibleHiders.Add(hider))
                    {
                        OnHiderSpotted?.Invoke(hider);
                    }
                }
            }

            // Detect Hiders that exited vision
            _lostBuffer.Clear();
            foreach (HiderStealthController prev in _visibleHiders)
            {
                if (prev == null || !_nextVisible.Contains(prev))
                {
                    _lostBuffer.Add(prev);
                }
            }

            for (int i = 0; i < _lostBuffer.Count; i++)
            {
                HiderStealthController lost = _lostBuffer[i];
                _visibleHiders.Remove(lost);
                if (lost != null)
                {
                    OnHiderLost?.Invoke(lost);
                }
            }

            if (seekerMotor != null)
            {
                seekerMotor.SetSeekerChasing(_visibleHiders.Count > 0);
            }
        }
    }
}
