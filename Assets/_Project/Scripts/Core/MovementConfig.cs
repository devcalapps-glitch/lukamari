using UnityEngine;

namespace Lukamari.Core
{
    /// <summary>
    /// Tuning constants for character movement and stamina (v1.0 defaults from docs/game_design_and_ai.md).
    /// </summary>
    [CreateAssetMenu(fileName = "MovementConfig", menuName = "Lukamari/Config/Movement Config")]
    public sealed class MovementConfig : ScriptableObject
    {
        [Header("Hider Speeds (m/s)")]
        [Tooltip("Silent walk speed (0m noise radius).")]
        public float hiderWalkSpeed = 3.8f;

        [Tooltip("Sprint speed; drains stamina and emits noise ripples.")]
        public float hiderSprintSpeed = 6.2f;

        [Header("Seeker Speeds (m/s)")]
        [Tooltip("Base patrol speed; faster than Hider walk, slower than Hider sprint.")]
        public float seekerBaseSpeed = 4.6f;

        [Tooltip("Chase speed when a Hider is spotted inside the vision cone.")]
        public float seekerChaseSpeed = 5.8f;

        [Header("Stamina")]
        public float maxStamina = 100f;
        public float staminaDrainPerSec = 25f;
        public float staminaRegenPerSec = 15f;

        [Tooltip("Delay in seconds before stamina regenerates after full depletion.")]
        public float depletionRegenDelaySec = 1.5f;

        [Header("Rotation & Acceleration")]
        public float rotationSpeedDegPerSec = 720f;
        public float gravity = -20f;

        [Header("Sprint Noise")]
        [Tooltip("Seconds between sprint footstep sound ripples.")]
        public float sprintRippleIntervalSec = 0.4f;

        [Tooltip("Radius in meters of sprint footstep sound ripples.")]
        public float sprintRippleRadius = 5.5f;
    }
}
