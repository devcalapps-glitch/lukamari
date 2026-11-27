using Lukamari.Gameplay;
using Lukamari.Movement;
using UnityEngine;
using UnityEngine.UI;

namespace Lukamari.UI
{
    /// <summary>
    /// Mobile HUD controller for stamina bar, countdown/round timer, Dhap banner,
    /// and 6m Seeker proximity heartbeat vignette.
    /// Avoids per-frame string allocations by updating timer text only when whole seconds change.
    /// </summary>
    public sealed class MatchHudController : MonoBehaviour
    {
        [Header("Gameplay References")]
        [SerializeField] private MatchFlowController matchFlow;
        [SerializeField] private CharacterMotor localPlayerMotor;
        [SerializeField] private Transform seekerTransform;
        [SerializeField] private float heartbeatRange = 6.0f;

        [Header("UI Elements")]
        [SerializeField] private Image staminaFillImage;
        [SerializeField] private Text timerText;
        [SerializeField] private Text bannerText;
        [SerializeField] private CanvasGroup heartbeatVignetteGroup;

        private int _lastDisplayedSeconds = -1;

        private void OnEnable()
        {
            if (matchFlow != null)
            {
                matchFlow.OnCountdownTick += HandleCountdownTick;
                matchFlow.OnTeammatesRescued += HandleTeammatesRescued;
                matchFlow.OnMatchEnded += HandleMatchEnded;
            }

            if (localPlayerMotor != null && localPlayerMotor.Stamina != null)
            {
                localPlayerMotor.Stamina.OnNormalizedStaminaChanged += HandleStaminaChanged;
            }
        }

        private void OnDisable()
        {
            if (matchFlow != null)
            {
                matchFlow.OnCountdownTick -= HandleCountdownTick;
                matchFlow.OnTeammatesRescued -= HandleTeammatesRescued;
                matchFlow.OnMatchEnded -= HandleMatchEnded;
            }

            if (localPlayerMotor != null && localPlayerMotor.Stamina != null)
            {
                localPlayerMotor.Stamina.OnNormalizedStaminaChanged -= HandleStaminaChanged;
            }
        }

        private void Update()
        {
            UpdateTimerDisplay();
            UpdateHeartbeatVignette();
        }

        private void HandleStaminaChanged(float normalized)
        {
            if (staminaFillImage != null)
            {
                staminaFillImage.fillAmount = normalized;
            }
        }

        private void HandleCountdownTick(int secondsRemaining)
        {
            if (bannerText != null)
            {
                bannerText.text = secondsRemaining > 0
                    ? LocalizationService.Get("hud_countdown_title")
                    : string.Empty;
            }
        }

        private void HandleTeammatesRescued(int count)
        {
            if (bannerText != null)
            {
                bannerText.text = LocalizationService.Get("hud_dhap_banner");
            }
        }

        private void HandleMatchEnded(MatchWinReason reason)
        {
            if (bannerText == null)
            {
                return;
            }

            bannerText.text = reason == MatchWinReason.SeekerCapturedAll
                ? LocalizationService.Get("hud_seeker_wins")
                : LocalizationService.Get("hud_hiders_win");
        }

        private void UpdateTimerDisplay()
        {
            if (matchFlow == null || timerText == null)
            {
                return;
            }

            int wholeSeconds = Mathf.CeilToInt(matchFlow.PhaseTimeRemaining);
            if (wholeSeconds == _lastDisplayedSeconds)
            {
                return;
            }

            _lastDisplayedSeconds = wholeSeconds;
            int mins = wholeSeconds / 60;
            int secs = wholeSeconds % 60;
            timerText.text = $"{mins:00}:{secs:00}";
        }

        private void UpdateHeartbeatVignette()
        {
            if (heartbeatVignetteGroup == null || localPlayerMotor == null || seekerTransform == null)
            {
                return;
            }

            if (localPlayerMotor.transform == seekerTransform)
            {
                heartbeatVignetteGroup.alpha = 0f;
                return;
            }

            Vector3 delta = seekerTransform.position - localPlayerMotor.transform.position;
            delta.y = 0f;
            float dist = delta.magnitude;

            if (dist < heartbeatRange)
            {
                float intensity = 1f - (dist / heartbeatRange);
                float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * 8f);
                heartbeatVignetteGroup.alpha = intensity * pulse * 0.7f;
            }
            else
            {
                heartbeatVignetteGroup.alpha = 0f;
            }
        }
    }
}
