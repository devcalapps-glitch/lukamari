using Lukamari.Core;
using Lukamari.Movement;
using UnityEngine;

namespace Lukamari.Gameplay
{
    /// <summary>
    /// Allows the Seeker to tag non-captured Hiders within 1.3m during HuntAndSneak.
    /// Zero per-frame heap allocations.
    /// </summary>
    [RequireComponent(typeof(CharacterMotor))]
    public sealed class SeekerTagController : MonoBehaviour
    {
        [Header("Tagging (v1.0)")]
        [SerializeField] private float tagRange = 1.3f;
        [SerializeField] private LayerMask hiderLayers = ~0;
        [SerializeField] private MatchFlowController matchFlow;

        private const int MaxCandidates = 8;
        private readonly Collider[] _overlapBuffer = new Collider[MaxCandidates];
        private CharacterMotor _motor;

        public float TagRange => tagRange;

        private void Awake()
        {
            _motor = GetComponent<CharacterMotor>();
        }

        private void Update()
        {
            if (_motor == null || _motor.Role != GameRole.Seeker)
            {
                return;
            }

            if (matchFlow == null || matchFlow.Phase != MatchPhase.HuntAndSneak)
            {
                return;
            }

            int count = Physics.OverlapSphereNonAlloc(
                transform.position,
                tagRange,
                _overlapBuffer,
                hiderLayers,
                QueryTriggerInteraction.Ignore);

            for (int i = 0; i < count; i++)
            {
                Collider col = _overlapBuffer[i];
                if (col == null)
                {
                    continue;
                }

                HiderMatchParticipant hider = col.GetComponentInParent<HiderMatchParticipant>();
                if (hider == null || hider.IsCaptured || hider.IsHidden)
                {
                    continue;
                }

                matchFlow.NotifyHiderTagged(hider);
            }
        }
    }
}
