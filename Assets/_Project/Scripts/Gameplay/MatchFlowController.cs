using System;
using System.Collections.Generic;
using Lukamari.Movement;
using UnityEngine;

namespace Lukamari.Gameplay
{
    /// <summary>
    /// Orchestrates the 3-minute Lukamari round:
    /// 1) 15s Nepali Countdown (Seeker locked at Dhap, Hiders scatter)
    /// 2) 165s Hunt & Sneak (capture, Dhap rescue, or Dhap instant-win)
    /// 3) Match End with MatchWinReason.
    /// </summary>
    public sealed class MatchFlowController : MonoBehaviour
    {
        [Header("Round Timing (v1.0)")]
        [SerializeField] private float roundDurationSec = 180f;
        [SerializeField] private float countdownDurationSec = 15f;

        [Header("Scene References")]
        [SerializeField] private DhapBase dhapBase;
        [SerializeField] private CharacterMotor seekerMotor;
        [SerializeField] private List<HiderMatchParticipant> hiders = new List<HiderMatchParticipant>(4);

        private float _phaseTimer;
        private int _lastCountdownSecond = -1;
        private int _totalRescues;

        public MatchPhase Phase { get; private set; } = MatchPhase.WaitingToStart;
        public MatchWinReason WinReason { get; private set; } = MatchWinReason.None;
        public float PhaseTimeRemaining => Mathf.Max(0f, _phaseTimer);
        public int TotalRescues => _totalRescues;

        public event Action<MatchPhase> OnPhaseChanged;
        public event Action<int> OnCountdownTick;
        public event Action<HiderMatchParticipant> OnHiderCaptured;
        public event Action<int> OnTeammatesRescued;
        public event Action<MatchWinReason> OnMatchEnded;

        public void Configure(float totalRoundSec, float countdownSec)
        {
            roundDurationSec = Mathf.Max(30f, totalRoundSec);
            countdownDurationSec = Mathf.Clamp(countdownSec, 5f, roundDurationSec - 10f);
        }

        public void RegisterHider(HiderMatchParticipant hider)
        {
            if (hider != null && !hiders.Contains(hider))
            {
                hiders.Add(hider);
            }
        }

        public void StartMatch()
        {
            WinReason = MatchWinReason.None;
            _totalRescues = 0;

            for (int i = 0; i < hiders.Count; i++)
            {
                if (hiders[i] != null)
                {
                    hiders[i].ResetForMatch();
                }
            }

            SetSeekerMovementEnabled(false);

            Phase = MatchPhase.Countdown;
            _phaseTimer = countdownDurationSec;
            _lastCountdownSecond = Mathf.CeilToInt(_phaseTimer);

            OnPhaseChanged?.Invoke(Phase);
            OnCountdownTick?.Invoke(_lastCountdownSecond);
        }

        private void Update()
        {
            if (Phase == MatchPhase.WaitingToStart || Phase == MatchPhase.Ended)
            {
                return;
            }

            _phaseTimer -= Time.deltaTime;

            if (Phase == MatchPhase.Countdown)
            {
                int currentSec = Mathf.CeilToInt(Mathf.Max(0f, _phaseTimer));
                if (currentSec != _lastCountdownSecond)
                {
                    _lastCountdownSecond = currentSec;
                    OnCountdownTick?.Invoke(currentSec);
                }

                if (_phaseTimer <= 0f)
                {
                    BeginHuntPhase();
                }
            }
            else if (Phase == MatchPhase.HuntAndSneak)
            {
                if (_phaseTimer <= 0f)
                {
                    EndMatch(MatchWinReason.HidersSurvivedTimer);
                }
            }
        }

        private void BeginHuntPhase()
        {
            Phase = MatchPhase.HuntAndSneak;
            _phaseTimer = Mathf.Max(1f, roundDurationSec - countdownDurationSec);
            SetSeekerMovementEnabled(true);
            OnPhaseChanged?.Invoke(Phase);
        }

        public void NotifyHiderTagged(HiderMatchParticipant hider)
        {
            if (Phase != MatchPhase.HuntAndSneak || hider == null || hider.IsCaptured)
            {
                return;
            }

            int capturedCountBefore = CountCapturedHiders();
            Vector3 slotPos = dhapBase != null
                ? dhapBase.GetCapturedSlotPosition(capturedCountBefore)
                : transform.position;

            hider.Capture(slotPos);
            OnHiderCaptured?.Invoke(hider);

            if (AreAllHidersCaptured())
            {
                EndMatch(MatchWinReason.SeekerCapturedAll);
            }
        }

        /// <summary>
        /// Processes a completed Dhap tag by an active Hider.
        /// Rescues all captured teammates if any exist; otherwise awards an instant Hider win.
        /// </summary>
        public int HandleDhapTagged(HiderMatchParticipant tagger)
        {
            if (Phase != MatchPhase.HuntAndSneak || tagger == null || tagger.IsCaptured)
            {
                return 0;
            }

            int rescued = 0;
            for (int i = 0; i < hiders.Count; i++)
            {
                HiderMatchParticipant h = hiders[i];
                if (h != null && h.IsCaptured)
                {
                    h.Rescue();
                    rescued++;
                }
            }

            if (rescued > 0)
            {
                _totalRescues += rescued;
                OnTeammatesRescued?.Invoke(rescued);
                return rescued;
            }

            // No teammates captured -> high-stakes instant solo bonus win!
            EndMatch(MatchWinReason.HiderDhapInstantWin);
            return 0;
        }

        private int CountCapturedHiders()
        {
            int count = 0;
            for (int i = 0; i < hiders.Count; i++)
            {
                if (hiders[i] != null && hiders[i].IsCaptured)
                {
                    count++;
                }
            }

            return count;
        }

        private bool AreAllHidersCaptured()
        {
            if (hiders.Count == 0)
            {
                return false;
            }

            for (int i = 0; i < hiders.Count; i++)
            {
                if (hiders[i] != null && !hiders[i].IsCaptured)
                {
                    return false;
                }
            }

            return true;
        }

        private void EndMatch(MatchWinReason reason)
        {
            Phase = MatchPhase.Ended;
            WinReason = reason;
            SetSeekerMovementEnabled(false);

            OnPhaseChanged?.Invoke(Phase);
            OnMatchEnded?.Invoke(reason);
        }

        private void SetSeekerMovementEnabled(bool enabledState)
        {
            if (seekerMotor != null)
            {
                seekerMotor.enabled = enabledState;
            }
        }
    }
}
