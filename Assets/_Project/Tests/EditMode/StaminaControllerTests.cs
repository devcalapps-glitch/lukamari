using Lukamari.Core;
using Lukamari.Movement;
using NUnit.Framework;
using UnityEngine;

namespace Lukamari.Tests
{
    public sealed class StaminaControllerTests
    {
        private MovementConfig _config;
        private StaminaController _stamina;

        [SetUp]
        public void SetUp()
        {
            _config = ScriptableObject.CreateInstance<MovementConfig>();
            _stamina = new StaminaController(_config);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_config);
        }

        [Test]
        public void SprintDrainsStaminaAtConfiguredRate()
        {
            bool sprinting = _stamina.Tick(wantsSprint: true, isMoving: true, deltaTime: 1.0f);
            Assert.IsTrue(sprinting);
            Assert.AreEqual(75f, _stamina.CurrentStamina, 0.01f);
        }

        [Test]
        public void FullDepletionTriggersRegenDelayBeforeRecovering()
        {
            // Drain 100 stamina over 4 seconds (25/sec)
            _stamina.Tick(true, true, 4.0f);
            Assert.AreEqual(0f, _stamina.CurrentStamina, 0.01f);
            Assert.IsTrue(_stamina.IsExhausted);

            // During 1.5s delay, stamina should remain 0
            _stamina.Tick(false, false, 1.0f);
            Assert.AreEqual(0f, _stamina.CurrentStamina, 0.01f);

            // After delay expires, regen at 15/sec resumes
            _stamina.Tick(false, false, 0.5f);
            _stamina.Tick(false, false, 1.0f);
            Assert.AreEqual(15f, _stamina.CurrentStamina, 0.01f);
        }
    }
}
