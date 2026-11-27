using System;
using Lukamari.Core;
using Lukamari.Input;
using UnityEngine;

namespace Lukamari.Movement
{
    /// <summary>
    /// Unified character movement controller driven exclusively by IInputProvider.
    /// Supports both Single-Player and 1v4 Multiplayer, with 1-frame hot-swap for AI bot backfill.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class CharacterMotor : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] private MovementConfig config;
        [SerializeField] private GameRole role = GameRole.Hider;

        [Tooltip("Optional MonoBehaviour implementing IInputProvider assigned in Inspector.")]
        [SerializeField] private MonoBehaviour initialInputProviderBehaviour;

        [Tooltip("Y-axis yaw angle (degrees) of the isometric camera to align joystick movement.")]
        [SerializeField] private float isometricYawDegrees = 45f;

        private CharacterController _controller;
        private IInputProvider _inputProvider;
        private StaminaController _stamina;

        private Vector3 _isoForward;
        private Vector3 _isoRight;
        private float _verticalVelocity;
        private float _sprintRippleTimer;
        private bool _isChasing;

        public GameRole Role => role;
        public StaminaController Stamina => _stamina;
        public bool IsMoving { get; private set; }
        public bool IsSprinting { get; private set; }
        public Vector3 Velocity { get; private set; }

        /// <summary>
        /// Fired every sprintRippleIntervalSec (0.4s) while a Hider sprints.
        /// Parameters: (worldPosition, rippleRadiusMeters).
        /// </summary>
        public event Action<Vector3, float> OnSprintNoiseEmitted;

        /// <summary>
        /// Fired when the active IInputProvider triggers Interact.
        /// </summary>
        public event Action OnInteractPressed;

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();

            if (config == null)
            {
                config = ScriptableObject.CreateInstance<MovementConfig>();
            }

            _stamina = new StaminaController(config);
            CacheIsometricBasis(isometricYawDegrees);

            if (initialInputProviderBehaviour is IInputProvider provider)
            {
                _inputProvider = provider;
            }
        }

        /// <summary>
        /// Hot-swaps the input provider (e.g., NetworkInput -> AIControllerInput on disconnect).
        /// </summary>
        public void SetInputProvider(IInputProvider provider)
        {
            _inputProvider = provider;
        }

        public void SetRole(GameRole newRole)
        {
            role = newRole;
            _isChasing = false;
            _stamina?.ResetFull();
        }

        /// <summary>
        /// Called by Seeker vision/AI systems when a Hider is spotted in the vision cone.
        /// </summary>
        public void SetSeekerChasing(bool chasing)
        {
            _isChasing = chasing;
        }

        public void CacheIsometricBasis(float yawDegrees)
        {
            isometricYawDegrees = yawDegrees;
            Quaternion yawRotation = Quaternion.Euler(0f, yawDegrees, 0f);
            _isoForward = yawRotation * Vector3.forward;
            _isoRight = yawRotation * Vector3.right;
        }

        private void Update()
        {
            if (_inputProvider == null)
            {
                return;
            }

            float dt = Time.deltaTime;
            InputFrame input = _inputProvider.GetInput();

            if (input.Interact)
            {
                OnInteractPressed?.Invoke();
            }

            Vector3 moveDir = (_isoRight * input.Move.x) + (_isoForward * input.Move.y);
            float inputMag = moveDir.magnitude;
            IsMoving = inputMag > 0.01f;

            if (inputMag > 1f)
            {
                moveDir /= inputMag;
            }

            // Determine speed based on role, stamina, and chase state
            float targetSpeed;
            if (role == GameRole.Hider)
            {
                IsSprinting = _stamina.Tick(input.Sprint, IsMoving, dt);
                targetSpeed = IsSprinting ? config.hiderSprintSpeed : config.hiderWalkSpeed;
                TickSprintNoise(dt);
            }
            else
            {
                IsSprinting = _isChasing && IsMoving;
                targetSpeed = _isChasing ? config.seekerChaseSpeed : config.seekerBaseSpeed;
            }

            // Gravity
            if (_controller.isGrounded && _verticalVelocity < 0f)
            {
                _verticalVelocity = -2f;
            }
            else
            {
                _verticalVelocity += config.gravity * dt;
            }

            Vector3 horizontalVelocity = moveDir * targetSpeed;
            Velocity = new Vector3(horizontalVelocity.x, _verticalVelocity, horizontalVelocity.z);
            _controller.Move(Velocity * dt);

            // Smoothly rotate character toward movement direction
            if (IsMoving)
            {
                Quaternion targetRot = Quaternion.LookRotation(moveDir, Vector3.up);
                transform.rotation = Quaternion.RotateTowards(
                    transform.rotation,
                    targetRot,
                    config.rotationSpeedDegPerSec * dt);
            }
        }

        private void TickSprintNoise(float dt)
        {
            if (!IsSprinting)
            {
                _sprintRippleTimer = 0f;
                return;
            }

            _sprintRippleTimer -= dt;
            if (_sprintRippleTimer <= 0f)
            {
                _sprintRippleTimer = config.sprintRippleIntervalSec;
                OnSprintNoiseEmitted?.Invoke(transform.position, config.sprintRippleRadius);
            }
        }
    }
}
