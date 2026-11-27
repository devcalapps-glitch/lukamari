using System;
using Lukamari.Core;
using Lukamari.Movement;
using UnityEngine;

namespace Lukamari.Stealth
{
    /// <summary>
    /// Manages a Hider's concealed state inside a HidingSpot.
    /// Listens to CharacterMotor.OnInteractPressed and uses non-allocating sphere overlaps.
    /// </summary>
    [RequireComponent(typeof(CharacterMotor))]
    public sealed class HiderStealthController : MonoBehaviour
    {
        [Header("Interaction")]
        [SerializeField] private float interactRadius = 1.8f;
        [SerializeField] private LayerMask hidingSpotLayers = ~0;

        [Tooltip("Optional visual root to hide/shrink when diving into a Gagri pot or Doko basket.")]
        [SerializeField] private GameObject characterVisualRoot;

        private const int MaxSpotCandidates = 8;
        private readonly Collider[] _overlapBuffer = new Collider[MaxSpotCandidates];

        private CharacterMotor _motor;
        private CharacterController _characterController;

        public bool IsHidden { get; private set; }
        public HidingSpot CurrentSpot { get; private set; }
        public float CurrentConcealmentRating => IsHidden && CurrentSpot != null ? CurrentSpot.ConcealmentRating : 0f;

        public event Action<HidingSpot> OnEnteredHidingSpot;
        public event Action<HidingSpot> OnExitedHidingSpot;

        private void Awake()
        {
            _motor = GetComponent<CharacterMotor>();
            _characterController = GetComponent<CharacterController>();
        }

        private void OnEnable()
        {
            if (_motor != null)
            {
                _motor.OnInteractPressed += HandleInteractPressed;
            }
        }

        private void OnDisable()
        {
            if (_motor != null)
            {
                _motor.OnInteractPressed -= HandleInteractPressed;
            }
        }

        private void HandleInteractPressed()
        {
            if (_motor.Role != GameRole.Hider)
            {
                return;
            }

            if (IsHidden)
            {
                ExitCurrentSpot();
            }
            else
            {
                HidingSpot nearest = FindNearestAvailableSpot();
                if (nearest != null)
                {
                    TryEnterSpot(nearest);
                }
            }
        }

        public bool TryEnterSpot(HidingSpot spot)
        {
            if (IsHidden || spot == null || !spot.TryEnter(this))
            {
                return false;
            }

            CurrentSpot = spot;
            IsHidden = true;

            SetMovementEnabled(false);
            transform.position = spot.HidePosition;

            if (characterVisualRoot != null &&
                (spot.SpotType == HidingSpotType.GAGRI_POT || spot.SpotType == HidingSpotType.DOKO_BASKET))
            {
                characterVisualRoot.SetActive(false);
            }

            OnEnteredHidingSpot?.Invoke(spot);
            return true;
        }

        public void ExitCurrentSpot()
        {
            if (!IsHidden || CurrentSpot == null)
            {
                return;
            }

            HidingSpot exitedSpot = CurrentSpot;
            exitedSpot.Exit(this);

            IsHidden = false;
            CurrentSpot = null;

            transform.position = exitedSpot.ExitPosition;
            SetMovementEnabled(true);

            if (characterVisualRoot != null)
            {
                characterVisualRoot.SetActive(true);
            }

            OnExitedHidingSpot?.Invoke(exitedSpot);
        }

        private HidingSpot FindNearestAvailableSpot()
        {
            int count = Physics.OverlapSphereNonAlloc(
                transform.position,
                interactRadius,
                _overlapBuffer,
                hidingSpotLayers,
                QueryTriggerInteraction.Collide);

            HidingSpot best = null;
            float bestSqrDist = float.MaxValue;
            Vector3 myPos = transform.position;

            for (int i = 0; i < count; i++)
            {
                Collider col = _overlapBuffer[i];
                if (col == null)
                {
                    continue;
                }

                HidingSpot spot = col.GetComponentInParent<HidingSpot>();
                if (spot == null || !spot.HasSpace)
                {
                    continue;
                }

                float sqrDist = (spot.transform.position - myPos).sqrMagnitude;
                if (sqrDist < bestSqrDist)
                {
                    bestSqrDist = sqrDist;
                    best = spot;
                }
            }

            return best;
        }

        private void SetMovementEnabled(bool enabledState)
        {
            if (_characterController != null)
            {
                _characterController.enabled = enabledState;
            }

            if (_motor != null)
            {
                _motor.enabled = enabledState;
            }
        }
    }
}
