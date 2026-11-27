using System.Collections.Generic;
using Lukamari.Gameplay;
using Lukamari.Stealth;
using UnityEngine;

namespace Lukamari.AI
{
    public enum HiderAIState : byte
    {
        Scattering = 0,
        Hiding = 1,
        Relocating = 2,
        DashingForDhap = 3
    }

    /// <summary>
    /// Hider AI FSM: Scattering -> Hiding -> Relocating -> DashingForDhap (docs/game_design_and_ai.md).
    /// Drives CharacterMotor through AIControllerInput.
    /// </summary>
    [RequireComponent(typeof(AIControllerInput))]
    public sealed class HiderAIController : MonoBehaviour
    {
        [Header("Scene References")]
        [SerializeField] private MatchFlowController matchFlow;
        [SerializeField] private DhapBase dhapBase;
        [SerializeField] private Transform seekerTransform;
        [SerializeField] private HiderStealthController stealthController;
        [SerializeField] private HiderMatchParticipant participant;
        [SerializeField] private List<HidingSpot> availableSpots = new List<HidingSpot>(16);

        [Header("Tuning (v1.0)")]
        [SerializeField] private float relocateSeekerProximity = 5.0f;
        [SerializeField] private float relocateConcealmentThreshold = 0.8f;
        [SerializeField] private float dashSeekerMinDistFromDhap = 16.0f;
        [SerializeField] private float dashUrgentTimerSec = 20.0f;
        [SerializeField] private float spotInteractDist = 1.6f;

        private AIControllerInput _aiInput;
        private readonly NavMeshSteeringHelper _steering = new NavMeshSteeringHelper();

        private HiderAIState _state = HiderAIState.Scattering;
        private HidingSpot _targetSpot;

        public HiderAIState State => _state;

        private void Awake()
        {
            _aiInput = GetComponent<AIControllerInput>();
            if (stealthController == null)
            {
                stealthController = GetComponent<HiderStealthController>();
            }

            if (participant == null)
            {
                participant = GetComponent<HiderMatchParticipant>();
            }
        }

        public void SetHidingSpots(IReadOnlyList<HidingSpot> spots)
        {
            availableSpots.Clear();
            if (spots == null)
            {
                return;
            }

            for (int i = 0; i < spots.Count; i++)
            {
                if (spots[i] != null)
                {
                    availableSpots.Add(spots[i]);
                }
            }
        }

        private void Update()
        {
            if (participant != null && participant.IsCaptured)
            {
                _aiInput.StopMoving();
                return;
            }

            if (matchFlow == null || matchFlow.Phase == MatchPhase.WaitingToStart || matchFlow.Phase == MatchPhase.Ended)
            {
                _aiInput.StopMoving();
                return;
            }

            if (matchFlow.Phase == MatchPhase.Countdown)
            {
                TickScattering();
                return;
            }

            // HuntAndSneak phase
            if (_state != HiderAIState.DashingForDhap && ShouldDashForDhap())
            {
                BeginDashForDhap();
            }

            switch (_state)
            {
                case HiderAIState.Scattering:
                    TickScattering();
                    break;
                case HiderAIState.Hiding:
                    TickHiding();
                    break;
                case HiderAIState.Relocating:
                    TickRelocating();
                    break;
                case HiderAIState.DashingForDhap:
                    TickDashingForDhap();
                    break;
            }
        }

        private void TickScattering()
        {
            if (_targetSpot == null || !_targetSpot.HasSpace)
            {
                _targetSpot = FindBestUnoccupiedSpot(excludeCurrent: false);
                _steering.ClearPath();
            }

            if (_targetSpot == null)
            {
                _aiInput.StopMoving();
                return;
            }

            Vector3 toSpot = _targetSpot.transform.position - transform.position;
            toSpot.y = 0f;
            if (toSpot.sqrMagnitude <= spotInteractDist * spotInteractDist)
            {
                _aiInput.StopMoving();
                _aiInput.QueueInteract();
                _state = HiderAIState.Hiding;
                return;
            }

            // Sprint during countdown to reach cover before timer hits 2s
            bool sprint = matchFlow.Phase == MatchPhase.Countdown;
            Vector3 dir = _steering.GetSteeringDirection(transform.position, _targetSpot.transform.position);
            _aiInput.SetWorldMoveDirection(dir, sprint);
        }

        private void TickHiding()
        {
            _aiInput.StopMoving();

            if (stealthController == null || !stealthController.IsHidden)
            {
                _state = HiderAIState.Scattering;
                return;
            }

            // Relocate if Seeker is within 5m, concealment < 0.8, and Seeker is facing away
            if (seekerTransform != null && stealthController.CurrentConcealmentRating < relocateConcealmentThreshold)
            {
                Vector3 toMe = transform.position - seekerTransform.position;
                toMe.y = 0f;
                if (toMe.sqrMagnitude <= relocateSeekerProximity * relocateSeekerProximity)
                {
                    Vector3 seekerForward = seekerTransform.forward;
                    seekerForward.y = 0f;
                    if (Vector3.Dot(seekerForward.normalized, toMe.normalized) < 0f)
                    {
                        _targetSpot = FindBestUnoccupiedSpot(excludeCurrent: true);
                        if (_targetSpot != null)
                        {
                            stealthController.ExitCurrentSpot();
                            _steering.ClearPath();
                            _state = HiderAIState.Relocating;
                        }
                    }
                }
            }
        }

        private void TickRelocating()
        {
            if (_targetSpot == null || !_targetSpot.HasSpace)
            {
                _targetSpot = FindBestUnoccupiedSpot(excludeCurrent: true);
                if (_targetSpot == null)
                {
                    _state = HiderAIState.Scattering;
                    return;
                }
            }

            Vector3 toSpot = _targetSpot.transform.position - transform.position;
            toSpot.y = 0f;
            if (toSpot.sqrMagnitude <= spotInteractDist * spotInteractDist)
            {
                _aiInput.StopMoving();
                _aiInput.QueueInteract();
                _state = HiderAIState.Hiding;
                return;
            }

            // Sneak (do not sprint) when relocating to avoid sound ripples
            Vector3 dir = _steering.GetSteeringDirection(transform.position, _targetSpot.transform.position);
            _aiInput.SetWorldMoveDirection(dir, false);
        }

        private void BeginDashForDhap()
        {
            if (stealthController != null && stealthController.IsHidden)
            {
                stealthController.ExitCurrentSpot();
            }

            _steering.ClearPath();
            _state = HiderAIState.DashingForDhap;
        }

        private void TickDashingForDhap()
        {
            if (dhapBase == null)
            {
                _state = HiderAIState.Scattering;
                return;
            }

            if (dhapBase.IsWithinRange(transform.position))
            {
                _aiInput.StopMoving();
                dhapBase.TryTriggerDhapTag(participant);
                _state = HiderAIState.Scattering;
                return;
            }

            Vector3 dir = _steering.GetSteeringDirection(transform.position, dhapBase.transform.position, 0.25f);
            _aiInput.SetWorldMoveDirection(dir, true);
        }

        private bool ShouldDashForDhap()
        {
            if (dhapBase == null || seekerTransform == null || matchFlow == null)
            {
                return false;
            }

            Vector3 seekerToDhap = dhapBase.transform.position - seekerTransform.position;
            seekerToDhap.y = 0f;
            if (seekerToDhap.sqrMagnitude <= dashSeekerMinDistFromDhap * dashSeekerMinDistFromDhap)
            {
                return false;
            }

            return matchFlow.PhaseTimeRemaining < dashUrgentTimerSec;
        }

        private HidingSpot FindBestUnoccupiedSpot(bool excludeCurrent)
        {
            HidingSpot current = stealthController != null ? stealthController.CurrentSpot : null;
            HidingSpot best = null;
            float bestScore = float.MinValue;
            Vector3 myPos = transform.position;

            for (int i = 0; i < availableSpots.Count; i++)
            {
                HidingSpot spot = availableSpots[i];
                if (spot == null || !spot.HasSpace)
                {
                    continue;
                }

                if (excludeCurrent && spot == current)
                {
                    continue;
                }

                float dist = Vector3.Distance(myPos, spot.transform.position);
                float score = (spot.ConcealmentRating * 10f) - dist;
                if (score > bestScore)
                {
                    bestScore = score;
                    best = spot;
                }
            }

            return best;
        }
    }
}
