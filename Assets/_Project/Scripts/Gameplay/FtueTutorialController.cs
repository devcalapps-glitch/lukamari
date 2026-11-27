using System;
using Lukamari.Sound;
using Lukamari.Stealth;
using UnityEngine;

namespace Lukamari.Gameplay
{
    public enum FtueStep : byte
    {
        None = 0,
        HideInGagri = 1,
        ThrowPebbleDistraction = 2,
        SprintAndTagDhap = 3,
        Completed = 4
    }

    /// <summary>
    /// 60-second interactive tutorial (FTUE) from docs/game_design_and_ai.md:
    /// 1) 0-15s: Move into a Gagri pot while Seeker counts.
    /// 2) 15-35s: Throw a pebble distraction as Seeker walks past.
    /// 3) 35-60s: Sprint to the Dhap tree and tag it to rescue an AI friend and win.
    /// </summary>
    public sealed class FtueTutorialController : MonoBehaviour
    {
        [SerializeField] private HiderStealthController playerStealth;
        [SerializeField] private PebbleThrower playerPebbleThrower;
        [SerializeField] private DhapBase dhapBase;

        public FtueStep CurrentStep { get; private set; } = FtueStep.None;

        public event Action<FtueStep> OnStepChanged;
        public event Action OnTutorialCompleted;

        private void OnEnable()
        {
            if (playerStealth != null)
            {
                playerStealth.OnEnteredHidingSpot += HandleEnteredSpot;
            }

            if (playerPebbleThrower != null)
            {
                playerPebbleThrower.OnPebbleLanded += HandlePebbleLanded;
            }

            if (dhapBase != null)
            {
                dhapBase.OnDhapTagCompleted += HandleDhapTagged;
            }
        }

        private void OnDisable()
        {
            if (playerStealth != null)
            {
                playerStealth.OnEnteredHidingSpot -= HandleEnteredSpot;
            }

            if (playerPebbleThrower != null)
            {
                playerPebbleThrower.OnPebbleLanded -= HandlePebbleLanded;
            }

            if (dhapBase != null)
            {
                dhapBase.OnDhapTagCompleted -= HandleDhapTagged;
            }
        }

        public void BeginTutorial()
        {
            AdvanceTo(FtueStep.HideInGagri);
        }

        private void HandleEnteredSpot(HidingSpot spot)
        {
            if (CurrentStep == FtueStep.HideInGagri)
            {
                AdvanceTo(FtueStep.ThrowPebbleDistraction);
            }
        }

        private void HandlePebbleLanded(Vector3 _)
        {
            if (CurrentStep == FtueStep.ThrowPebbleDistraction)
            {
                AdvanceTo(FtueStep.SprintAndTagDhap);
            }
        }

        private void HandleDhapTagged(HiderMatchParticipant _, int __)
        {
            if (CurrentStep == FtueStep.SprintAndTagDhap)
            {
                AdvanceTo(FtueStep.Completed);
                OnTutorialCompleted?.Invoke();
            }
        }

        private void AdvanceTo(FtueStep nextStep)
        {
            CurrentStep = nextStep;
            OnStepChanged?.Invoke(nextStep);
        }
    }
}
