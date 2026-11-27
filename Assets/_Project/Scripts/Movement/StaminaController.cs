using System;
using Lukamari.Core;
using UnityEngine;

namespace Lukamari.Movement
{
    /// <summary>
    /// Manages sprint stamina drain, full-depletion cooldown (1.5s), and regeneration.
    /// Zero per-frame allocations.
    /// </summary>
    public sealed class StaminaController
    {
        private readonly MovementConfig _config;
        private float _currentStamina;
        private float _regenDelayTimer;
        private bool _isExhausted;

        public float CurrentStamina => _currentStamina;
        public float MaxStamina => _config.maxStamina;
        public float NormalizedStamina => _config.maxStamina > 0f ? _currentStamina / _config.maxStamina : 0f;
        public bool IsExhausted => _isExhausted;

        public event Action<float> OnNormalizedStaminaChanged;

        public StaminaController(MovementConfig config)
        {
            _config = config;
            _currentStamina = config.maxStamina;
        }

        /// <summary>
        /// Advances stamina by deltaTime and returns true if sprinting is actively permitted.
        /// </summary>
        public bool Tick(bool wantsSprint, bool isMoving, float deltaTime)
        {
            float previous = _currentStamina;
            bool isSprinting = false;

            if (wantsSprint && isMoving && !_isExhausted && _currentStamina > 0f)
            {
                isSprinting = true;
                _currentStamina -= _config.staminaDrainPerSec * deltaTime;

                if (_currentStamina <= 0f)
                {
                    _currentStamina = 0f;
                    _isExhausted = true;
                    _regenDelayTimer = _config.depletionRegenDelaySec;
                }
            }
            else
            {
                if (_regenDelayTimer > 0f)
                {
                    _regenDelayTimer -= deltaTime;
                }
                else if (_currentStamina < _config.maxStamina)
                {
                    _currentStamina += _config.staminaRegenPerSec * deltaTime;
                    if (_currentStamina >= _config.maxStamina)
                    {
                        _currentStamina = _config.maxStamina;
                    }

                    // Clear exhausted lock once stamina begins recovering past a small threshold
                    if (_isExhausted && _currentStamina >= _config.maxStamina * 0.2f)
                    {
                        _isExhausted = false;
                    }
                }
            }

            if (!Mathf.Approximately(previous, _currentStamina))
            {
                OnNormalizedStaminaChanged?.Invoke(NormalizedStamina);
            }

            return isSprinting;
        }

        public void ResetFull()
        {
            _currentStamina = _config.maxStamina;
            _regenDelayTimer = 0f;
            _isExhausted = false;
            OnNormalizedStaminaChanged?.Invoke(1f);
        }
    }
}
