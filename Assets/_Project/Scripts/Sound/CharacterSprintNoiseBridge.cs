using Lukamari.Movement;
using UnityEngine;

namespace Lukamari.Sound
{
    /// <summary>
    /// Bridges CharacterMotor.OnSprintNoiseEmitted to SoundRippleManager,
    /// applying optional cosmetic noise_radius_mult modifiers (capped at +/-5% per Fair Play rule).
    /// </summary>
    [RequireComponent(typeof(CharacterMotor))]
    public sealed class CharacterSprintNoiseBridge : MonoBehaviour
    {
        [SerializeField, Range(0.95f, 1.05f)] private float noiseRadiusMultiplier = 1.0f;

        private CharacterMotor _motor;
        private int _instanceId;

        private void Awake()
        {
            _motor = GetComponent<CharacterMotor>();
            _instanceId = gameObject.GetInstanceID();
        }

        private void OnEnable()
        {
            if (_motor != null)
            {
                _motor.OnSprintNoiseEmitted += HandleSprintNoise;
            }
        }

        private void OnDisable()
        {
            if (_motor != null)
            {
                _motor.OnSprintNoiseEmitted -= HandleSprintNoise;
            }
        }

        public void SetNoiseRadiusMultiplier(float multiplier)
        {
            noiseRadiusMultiplier = Mathf.Clamp(multiplier, 0.95f, 1.05f);
        }

        private void HandleSprintNoise(Vector3 position, float baseRadius)
        {
            if (SoundRippleManager.Instance == null)
            {
                return;
            }

            SoundRippleManager.Instance.EmitRipple(
                position,
                baseRadius * noiseRadiusMultiplier,
                SoundSourceType.SPRINT_FOOTSTEP,
                _instanceId);
        }
    }
}
