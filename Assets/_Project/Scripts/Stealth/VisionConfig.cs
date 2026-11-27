using UnityEngine;

namespace Lukamari.Stealth
{
    /// <summary>
    /// Seeker vision cone tuning constants (v1.0 defaults from docs/game_design_and_ai.md and docs/product.md).
    /// </summary>
    [CreateAssetMenu(fileName = "VisionConfig", menuName = "Lukamari/Config/Vision Config")]
    public sealed class VisionConfig : ScriptableObject
    {
        [Header("Day Vision Cone (Morning / Afternoon)")]
        [Tooltip("Full cone angle in degrees (default: 75°).")]
        public float dayConeAngle = 75f;

        [Tooltip("Vision range in meters (default: 11.0m).")]
        public float dayViewRange = 11.0f;

        [Header("Dusk / Night Vision Cone (Flashlight Beam)")]
        [Tooltip("Full cone angle in degrees (default: 60°).")]
        public float duskConeAngle = 60f;

        [Tooltip("Vision range in meters (default: 9.5m).")]
        public float duskViewRange = 9.5f;

        [Tooltip("In Dusk/Night mode, flashlight can spot Hiders in spots with concealment below this threshold when close.")]
        [Range(0f, 1f)]
        public float duskFlashlightRevealThreshold = 0.75f;

        [Tooltip("Distance within which Dusk flashlight reveals partially concealed Hiders.")]
        public float duskFlashlightRevealRange = 5.5f;

        [Header("Visuals & Audio Proximity")]
        [Tooltip("Alert Crimson (#E63946) at 35% opacity from docs/product.md.")]
        public Color coneColor = new Color(0.902f, 0.224f, 0.275f, 0.35f);

        [Tooltip("Distance at which Hiders experience pulsing vignette heartbeat (default: 6.0m).")]
        public float heartbeatProximityRange = 6.0f;

        public float GetConeAngle(TimeOfDay timeOfDay)
        {
            return (timeOfDay == TimeOfDay.DUSK_LANTERN || timeOfDay == TimeOfDay.NIGHT_MOON)
                ? duskConeAngle
                : dayConeAngle;
        }

        public float GetViewRange(TimeOfDay timeOfDay)
        {
            return (timeOfDay == TimeOfDay.DUSK_LANTERN || timeOfDay == TimeOfDay.NIGHT_MOON)
                ? duskViewRange
                : dayViewRange;
        }

        public bool IsFlashlightMode(TimeOfDay timeOfDay)
        {
            return timeOfDay == TimeOfDay.DUSK_LANTERN || timeOfDay == TimeOfDay.NIGHT_MOON;
        }
    }
}
