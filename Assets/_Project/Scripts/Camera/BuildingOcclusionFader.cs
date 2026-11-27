using System.Collections.Generic;
using UnityEngine;

namespace Lukamari.CameraSystem
{
    /// <summary>
    /// Casts a non-allocating sphere ray from the isometric camera to the tracked character
    /// and fades any OccludableArchitecture obstructing the view.
    /// </summary>
    public sealed class BuildingOcclusionFader : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 targetOffset = new Vector3(0f, 1.0f, 0f);
        [SerializeField] private LayerMask occluderLayers = ~0;
        [SerializeField] private float castRadius = 0.45f;

        private const int MaxHits = 16;
        private readonly RaycastHit[] _hitBuffer = new RaycastHit[MaxHits];
        private readonly HashSet<OccludableArchitecture> _currentlyOccluding = new HashSet<OccludableArchitecture>();
        private readonly HashSet<OccludableArchitecture> _nextOccluding = new HashSet<OccludableArchitecture>();
        private readonly List<OccludableArchitecture> _toRestore = new List<OccludableArchitecture>(MaxHits);

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
        }

        private void LateUpdate()
        {
            if (target == null)
            {
                return;
            }

            Vector3 origin = transform.position;
            Vector3 destination = target.position + targetOffset;
            Vector3 delta = destination - origin;
            float distance = delta.magnitude;

            _nextOccluding.Clear();

            if (distance > 0.01f)
            {
                Vector3 direction = delta / distance;
                int hitCount = Physics.SphereCastNonAlloc(
                    origin,
                    castRadius,
                    direction,
                    _hitBuffer,
                    distance,
                    occluderLayers,
                    QueryTriggerInteraction.Ignore);

                for (int i = 0; i < hitCount; i++)
                {
                    Collider col = _hitBuffer[i].collider;
                    if (col == null)
                    {
                        continue;
                    }

                    OccludableArchitecture arch = col.GetComponentInParent<OccludableArchitecture>();
                    if (arch != null)
                    {
                        _nextOccluding.Add(arch);
                        arch.SetOccluding(true);
                    }
                }
            }

            // Restore any architecture that is no longer between camera and target
            _toRestore.Clear();
            foreach (OccludableArchitecture prev in _currentlyOccluding)
            {
                if (prev != null && !_nextOccluding.Contains(prev))
                {
                    prev.SetOccluding(false);
                    _toRestore.Add(prev);
                }
            }

            for (int i = 0; i < _toRestore.Count; i++)
            {
                _currentlyOccluding.Remove(_toRestore[i]);
            }

            foreach (OccludableArchitecture next in _nextOccluding)
            {
                _currentlyOccluding.Add(next);
            }
        }
    }
}
