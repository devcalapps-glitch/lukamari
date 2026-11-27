using UnityEngine;

namespace Lukamari.Sound
{
    /// <summary>
    /// Categories of gameplay sound ripples matching docs/game_design_and_ai.md
    /// and docs/lukamari_data_schemas.json.
    /// </summary>
    public enum SoundSourceType : byte
    {
        SPRINT_FOOTSTEP = 0,
        DRY_LEAVES = 1,
        CREAKY_PLANK = 2,
        CHICKEN_FLOCK = 3,
        STRAY_DOG = 4,
        THROWN_PEBBLE = 5
    }

    /// <summary>
    /// Zero-allocation value payload broadcast when a sound ripple occurs.
    /// </summary>
    public readonly struct SoundRippleEvent
    {
        public readonly Vector3 Origin;
        public readonly float Radius;
        public readonly SoundSourceType SourceType;
        public readonly int EmitterInstanceId;

        public SoundRippleEvent(Vector3 origin, float radius, SoundSourceType sourceType, int emitterInstanceId = 0)
        {
            Origin = origin;
            Radius = radius;
            SourceType = sourceType;
            EmitterInstanceId = emitterInstanceId;
        }
    }
}
