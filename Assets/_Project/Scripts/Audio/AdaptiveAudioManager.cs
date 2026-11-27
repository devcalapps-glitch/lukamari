using Lukamari.Gameplay;
using Lukamari.Sound;
using Lukamari.Stealth;
using UnityEngine;

namespace Lukamari.Audio
{
    /// <summary>
    /// 3-stem adaptive Nepali music mixer (Bansuri, Madal, Sarangi) + Nepali VO & foley cues
    /// (docs/audio_and_ui_assets.md). Zero per-frame allocations.
    /// </summary>
    public sealed class AdaptiveAudioManager : MonoBehaviour
    {
        [Header("Music Stems (Looping)")]
        [SerializeField] private AudioSource bansuriExplorationStem;
        [SerializeField] private AudioSource madalTensionStem;
        [SerializeField] private AudioSource sarangiChaseStem;
        [SerializeField] private float stemFadeSpeed = 2.5f;

        [Header("Proximity References")]
        [SerializeField] private Transform localPlayerTransform;
        [SerializeField] private Transform seekerTransform;
        [SerializeField] private SeekerVisionCone seekerVision;
        [SerializeField] private MatchFlowController matchFlow;

        [Header("Distance Thresholds")]
        [SerializeField] private float tensionDistance = 14.0f;
        [SerializeField] private float chaseDistance = 6.0f;

        [Header("One-Shot SFX & Nepali VO")]
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioClip dhapShoutClip;
        [SerializeField] private AudioClip gagriEnterClip;
        [SerializeField] private AudioClip dokoRustleClip;
        [SerializeField] private AudioClip[] nepaliCountdownClips; // Index 0 = "Aaye hai!", 1..15 = "Ek..Pandhra"

        private void OnEnable()
        {
            if (matchFlow != null)
            {
                matchFlow.OnCountdownTick += HandleCountdownTick;
                matchFlow.OnTeammatesRescued += HandleDhapCue;
            }
        }

        private void OnDisable()
        {
            if (matchFlow != null)
            {
                matchFlow.OnCountdownTick -= HandleCountdownTick;
                matchFlow.OnTeammatesRescued -= HandleDhapCue;
            }
        }

        private void Update()
        {
            UpdateMusicStems(Time.deltaTime);
        }

        private void UpdateMusicStems(float dt)
        {
            float targetBansuri = 0.85f;
            float targetMadal = 0f;
            float targetSarangi = 0f;

            if (localPlayerTransform != null && seekerTransform != null && localPlayerTransform != seekerTransform)
            {
                Vector3 delta = seekerTransform.position - localPlayerTransform.position;
                delta.y = 0f;
                float dist = delta.magnitude;
                bool isSpotted = seekerVision != null && seekerVision.VisibleHiderCount > 0;

                if (dist < tensionDistance)
                {
                    targetMadal = Mathf.Clamp01(1f - (dist / tensionDistance)) * 0.85f;
                }

                if (isSpotted || dist < chaseDistance)
                {
                    targetSarangi = 0.9f;
                    targetMadal = 0.95f;
                }
            }

            FadeStem(bansuriExplorationStem, targetBansuri, dt);
            FadeStem(madalTensionStem, targetMadal, dt);
            FadeStem(sarangiChaseStem, targetSarangi, dt);
        }

        private void FadeStem(AudioSource stem, float targetVolume, float dt)
        {
            if (stem == null)
            {
                return;
            }

            stem.volume = Mathf.MoveTowards(stem.volume, targetVolume, stemFadeSpeed * dt);
        }

        private void HandleCountdownTick(int secondsRemaining)
        {
            if (sfxSource == null || nepaliCountdownClips == null || nepaliCountdownClips.Length == 0)
            {
                return;
            }

            if (secondsRemaining >= 0 && secondsRemaining < nepaliCountdownClips.Length)
            {
                AudioClip clip = nepaliCountdownClips[secondsRemaining];
                if (clip != null)
                {
                    sfxSource.PlayOneShot(clip);
                }
            }
        }

        private void HandleDhapCue(int _)
        {
            PlayOneShot(dhapShoutClip);
        }

        public void PlayHidingSpotSfx(HidingSpotType type)
        {
            if (type == HidingSpotType.GAGRI_POT)
            {
                PlayOneShot(gagriEnterClip);
            }
            else if (type == HidingSpotType.DOKO_BASKET)
            {
                PlayOneShot(dokoRustleClip);
            }
        }

        public void PlayOneShot(AudioClip clip)
        {
            if (sfxSource != null && clip != null)
            {
                sfxSource.PlayOneShot(clip);
            }
        }
    }
}
