using UnityEngine;

namespace Lukamari.Networking
{
    /// <summary>
    /// Host-authoritative movement delta validator (docs/technical_and_liveops.md).
    /// Blocks speed hacks by enforcing: distance <= maxSpeed * deltaTime * 1.15f.
    /// </summary>
    public static class AntiCheatMovementValidator
    {
        public const float ToleranceMultiplier = 1.15f;

        public static bool IsMovementDeltaValid(
            Vector3 previousPosition,
            Vector3 proposedPosition,
            float maxAllowedSpeed,
            float deltaTime)
        {
            if (deltaTime <= 0f)
            {
                return true;
            }

            Vector3 delta = proposedPosition - previousPosition;
            delta.y = 0f;

            float maxAllowedDistance = maxAllowedSpeed * deltaTime * ToleranceMultiplier;
            return delta.sqrMagnitude <= maxAllowedDistance * maxAllowedDistance;
        }

        public static Vector3 ClampToAllowedDistance(
            Vector3 previousPosition,
            Vector3 proposedPosition,
            float maxAllowedSpeed,
            float deltaTime)
        {
            if (IsMovementDeltaValid(previousPosition, proposedPosition, maxAllowedSpeed, deltaTime))
            {
                return proposedPosition;
            }

            Vector3 delta = proposedPosition - previousPosition;
            delta.y = 0f;
            float maxDist = maxAllowedSpeed * Mathf.Max(0f, deltaTime) * ToleranceMultiplier;
            Vector3 clampedHorizontal = delta.normalized * maxDist;

            return new Vector3(
                previousPosition.x + clampedHorizontal.x,
                proposedPosition.y,
                previousPosition.z + clampedHorizontal.z);
        }
    }
}
