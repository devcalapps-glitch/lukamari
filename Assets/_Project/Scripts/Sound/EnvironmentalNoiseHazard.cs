using Lukamari.Core;
using Lukamari.Movement;
using UnityEngine;

namespace Lukamari.Sound
{
    /// <summary>
    /// Environmental noise hazard (Dry Leaves 8.0m, Creaky Plank 8.0m, Chicken Flock, Stray Dog 11.0m / 12s cooldown).
    /// Triggered when a moving character enters its trigger collider.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public sealed class EnvironmentalNoiseHazard : MonoBehaviour
    {
        [Header("Schema Metadata")]
        [SerializeField] private string entityId;
        [SerializeField] private SoundSourceType sourceType = SoundSourceType.DRY_LEAVES;
        [SerializeField] private float noiseRadius = 8.0f;
        [SerializeField] private float cooldownSec = 3.0f;
        [SerializeField] private bool triggerOnlyForHiders = true;

        private float _nextTriggerTime;

        public string EntityId => entityId;
        public SoundSourceType SourceType => sourceType;
        public float NoiseRadius => noiseRadius;
        public float CooldownSec => cooldownSec;

        public void Configure(string id, SoundSourceType type, float radius, float cooldown)
        {
            entityId = id;
            sourceType = type;
            noiseRadius = radius;
            cooldownSec = cooldown;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (Time.time < _nextTriggerTime || SoundRippleManager.Instance == null)
            {
                return;
            }

            CharacterMotor motor = other.GetComponentInParent<CharacterMotor>();
            if (motor == null)
            {
                return;
            }

            if (triggerOnlyForHiders && motor.Role != GameRole.Hider)
            {
                return;
            }

            _nextTriggerTime = Time.time + cooldownSec;
            SoundRippleManager.Instance.EmitRipple(
                transform.position,
                noiseRadius,
                sourceType,
                motor.gameObject.GetInstanceID());
        }
    }
}
