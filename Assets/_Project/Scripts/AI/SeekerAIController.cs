using System.Collections.Generic;
using Lukamari.Gameplay;
using Lukamari.Sound;
using Lukamari.Stealth;
using UnityEngine;

namespace Lukamari.AI
{
    public enum SeekerAIState : byte
    {
        Counting = 0,
        Patrolling = 1,
        Investigating = 2,
        Chasing = 3
    }

    /// <summary>
    /// Seeker AI FSM: Counting -> Patrolling -> Investigating -> Chasing (docs/game_design_and_ai.md).
    /// Prioritizes high-value hiding spots (concealment_rating > 0.7) without reading hidden player coordinates.
    /// </summary>
    [RequireComponent(typeof(AIControllerInput))]
    public sealed class SeekerAIController : MonoBehaviour
    {
        [Header("Scene References")]
        [SerializeField] private MatchFlowController matchFlow;
        [SerializeField] private SeekerVisionCone visionCone;
        [SerializeField] private List<HidingSpot> patrolHidingSpots = new List<HidingSpot>(16);

        [Header("Tuning (v1.0)")]
        [SerializeField] private float hearingRange = 14.0f;
        [SerializeField] private float lostLosMemorySec = 3.5f;
        [SerializeField] private float investigateLookAroundSec = 2.0f;
        [SerializeField] private float waypointArrivalDist = 1.4f;

        private AIControllerInput _aiInput;
        private readonly NavMeshSteeringHelper _steering = new NavMeshSteeringHelper();

        private SeekerAIState _state = SeekerAIState.Counting;
        private Vector3 _patrolTarget;
        private bool _hasPatrolTarget;

        private Vector3 _investigateOrigin;
        private float _investigateLookTimer;
        private bool _reachedInvestigateOrigin;

        private HiderStealthController _chaseTarget;
        private Vector3 _lastKnownTargetPos;
        private float _lostLosTimer;
        private bool _hasLineOfSightToTarget;

        public SeekerAIState State => _state;

        private void Awake()
        {
            _aiInput = GetComponent<AIControllerInput>();
            if (visionCone == null)
            {
                visionCone = GetComponent<SeekerVisionCone>();
            }
        }

        private void OnEnable()
        {
            if (visionCone != null)
            {
                visionCone.OnHiderSpotted += HandleHiderSpotted;
                visionCone.OnHiderLost += HandleHiderLost;
            }

            if (SoundRippleManager.Instance != null)
            {
                SoundRippleManager.Instance.OnSoundRippleEmitted += HandleSoundRipple;
            }
        }

        private void OnDisable()
        {
            if (visionCone != null)
            {
                visionCone.OnHiderSpotted -= HandleHiderSpotted;
                visionCone.OnHiderLost -= HandleHiderLost;
            }

            if (SoundRippleManager.Instance != null)
            {
                SoundRippleManager.Instance.OnSoundRippleEmitted -= HandleSoundRipple;
            }
        }

        public void SetPatrolSpots(IReadOnlyList<HidingSpot> spots)
        {
            patrolHidingSpots.Clear();
            if (spots == null)
            {
                return;
            }

            for (int i = 0; i < spots.Count; i++)
            {
                if (spots[i] != null)
                {
                    patrolHidingSpots.Add(spots[i]);
                }
            }
        }

        private void Update()
        {
            if (matchFlow != null && matchFlow.Phase != MatchPhase.HuntAndSneak)
            {
                _state = SeekerAIState.Counting;
                _aiInput.StopMoving();
                return;
            }

            if (_state == SeekerAIState.Counting)
            {
                _state = SeekerAIState.Patrolling;
                PickNextPatrolTarget();
            }

            switch (_state)
            {
                case SeekerAIState.Patrolling:
                    TickPatrolling();
                    break;
                case SeekerAIState.Investigating:
                    TickInvestigating();
                    break;
                case SeekerAIState.Chasing:
                    TickChasing();
                    break;
            }
        }

        private void TickPatrolling()
        {
            if (!_hasPatrolTarget)
            {
                PickNextPatrolTarget();
                if (!_hasPatrolTarget)
                {
                    _aiInput.StopMoving();
                    return;
                }
            }

            Vector3 toTarget = _patrolTarget - transform.position;
            toTarget.y = 0f;
            if (toTarget.sqrMagnitude <= waypointArrivalDist * waypointArrivalDist)
            {
                PickNextPatrolTarget();
                return;
            }

            Vector3 dir = _steering.GetSteeringDirection(transform.position, _patrolTarget);
            _aiInput.SetWorldMoveDirection(dir, false);
        }

        private void TickInvestigating()
        {
            if (!_reachedInvestigateOrigin)
            {
                Vector3 toNoise = _investigateOrigin - transform.position;
                toNoise.y = 0f;
                if (toNoise.sqrMagnitude <= waypointArrivalDist * waypointArrivalDist)
                {
                    _reachedInvestigateOrigin = true;
                    _investigateLookTimer = investigateLookAroundSec;
                    _aiInput.StopMoving();
                }
                else
                {
                    Vector3 dir = _steering.GetSteeringDirection(transform.position, _investigateOrigin);
                    _aiInput.SetWorldMoveDirection(dir, false);
                }
            }
            else
            {
                // 360-degree look-around at noise origin
                transform.Rotate(0f, (360f / investigateLookAroundSec) * Time.deltaTime, 0f);
                _investigateLookTimer -= Time.deltaTime;
                if (_investigateLookTimer <= 0f)
                {
                    _state = SeekerAIState.Patrolling;
                    PickNextPatrolTarget();
                }
            }
        }

        private void TickChasing()
        {
            if (_chaseTarget == null)
            {
                _state = SeekerAIState.Patrolling;
                PickNextPatrolTarget();
                return;
            }

            if (_hasLineOfSightToTarget)
            {
                _lastKnownTargetPos = _chaseTarget.transform.position;
                _lostLosTimer = lostLosMemorySec;
            }
            else
            {
                _lostLosTimer -= Time.deltaTime;
                if (_lostLosTimer <= 0f)
                {
                    _chaseTarget = null;
                    _state = SeekerAIState.Patrolling;
                    PickNextPatrolTarget();
                    return;
                }
            }

            Vector3 dir = _steering.GetSteeringDirection(transform.position, _lastKnownTargetPos, 0.2f);
            _aiInput.SetWorldMoveDirection(dir, true);
        }

        private void PickNextPatrolTarget()
        {
            if (patrolHidingSpots.Count == 0)
            {
                _hasPatrolTarget = false;
                return;
            }

            // Weighted selection prioritizing concealment_rating > 0.7 (never reads occupant coordinates)
            float totalWeight = 0f;
            for (int i = 0; i < patrolHidingSpots.Count; i++)
            {
                HidingSpot spot = patrolHidingSpots[i];
                if (spot == null)
                {
                    continue;
                }

                totalWeight += spot.ConcealmentRating > 0.7f ? 3f : 1f;
            }

            float roll = Random.Range(0f, totalWeight);
            float accum = 0f;
            for (int i = 0; i < patrolHidingSpots.Count; i++)
            {
                HidingSpot spot = patrolHidingSpots[i];
                if (spot == null)
                {
                    continue;
                }

                accum += spot.ConcealmentRating > 0.7f ? 3f : 1f;
                if (roll <= accum)
                {
                    _patrolTarget = spot.ExitPosition;
                    _hasPatrolTarget = true;
                    _steering.ClearPath();
                    return;
                }
            }
        }

        private void HandleHiderSpotted(HiderStealthController hider)
        {
            if (hider == null || (matchFlow != null && matchFlow.Phase != MatchPhase.HuntAndSneak))
            {
                return;
            }

            _chaseTarget = hider;
            _hasLineOfSightToTarget = true;
            _lastKnownTargetPos = hider.transform.position;
            _lostLosTimer = lostLosMemorySec;
            _state = SeekerAIState.Chasing;
        }

        private void HandleHiderLost(HiderStealthController hider)
        {
            if (hider == _chaseTarget)
            {
                _hasLineOfSightToTarget = false;
            }
        }

        private void HandleSoundRipple(SoundRippleEvent ripple)
        {
            if (matchFlow != null && matchFlow.Phase != MatchPhase.HuntAndSneak)
            {
                return;
            }

            if (_state == SeekerAIState.Chasing)
            {
                return;
            }

            Vector3 delta = ripple.Origin - transform.position;
            delta.y = 0f;
            float effectiveRange = Mathf.Min(hearingRange, ripple.Radius + 3.0f);
            if (delta.sqrMagnitude <= effectiveRange * effectiveRange)
            {
                _investigateOrigin = ripple.Origin;
                _reachedInvestigateOrigin = false;
                _steering.ClearPath();
                _state = SeekerAIState.Investigating;
            }
        }
    }
}
