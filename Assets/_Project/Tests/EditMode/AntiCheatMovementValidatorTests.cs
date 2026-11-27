using Lukamari.Networking;
using NUnit.Framework;
using UnityEngine;

namespace Lukamari.Tests
{
    public sealed class AntiCheatMovementValidatorTests
    {
        [Test]
        public void AllowsMovementWithinSpeedPlusTolerance()
        {
            Vector3 prev = Vector3.zero;
            // Max sprint 6.2 m/s over 0.05s = 0.31m; with 1.15x tolerance = 0.3565m
            Vector3 validNext = new Vector3(0.35f, 0f, 0f);
            Assert.IsTrue(AntiCheatMovementValidator.IsMovementDeltaValid(prev, validNext, 6.2f, 0.05f));
        }

        [Test]
        public void RejectsAndClampsSpeedHackDelta()
        {
            Vector3 prev = Vector3.zero;
            Vector3 hackedNext = new Vector3(5.0f, 0f, 0f);

            Assert.IsFalse(AntiCheatMovementValidator.IsMovementDeltaValid(prev, hackedNext, 6.2f, 0.05f));

            Vector3 clamped = AntiCheatMovementValidator.ClampToAllowedDistance(prev, hackedNext, 6.2f, 0.05f);
            Assert.AreEqual(6.2f * 0.05f * AntiCheatMovementValidator.ToleranceMultiplier, clamped.x, 0.001f);
        }
    }
}
