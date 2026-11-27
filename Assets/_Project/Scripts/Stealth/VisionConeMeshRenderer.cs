using UnityEngine;

namespace Lukamari.Stealth
{
    /// <summary>
    /// Renders the Seeker's vision cone as a dynamic mesh clipped against solid obstacles.
    /// Pre-allocates vertex and triangle buffers for zero per-frame heap allocations on mobile.
    /// </summary>
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public sealed class VisionConeMeshRenderer : MonoBehaviour
    {
        [SerializeField] private SeekerVisionCone visionCone;
        [SerializeField, Range(12, 72)] private int rayCount = 36;
        [SerializeField] private float groundYOffset = 0.08f;

        private Mesh _mesh;
        private Vector3[] _vertices;
        private int[] _triangles;

        private void Awake()
        {
            if (visionCone == null)
            {
                visionCone = GetComponentInParent<SeekerVisionCone>();
            }

            _mesh = new Mesh { name = "SeekerVisionConeMesh" };
            _mesh.MarkDynamic();
            GetComponent<MeshFilter>().sharedMesh = _mesh;

            _vertices = new Vector3[rayCount + 2];
            _triangles = new int[rayCount * 3];

            for (int i = 0; i < rayCount; i++)
            {
                int triIdx = i * 3;
                _triangles[triIdx] = 0;
                _triangles[triIdx + 1] = i + 1;
                _triangles[triIdx + 2] = i + 2;
            }
        }

        private void LateUpdate()
        {
            if (visionCone == null)
            {
                return;
            }

            RebuildMesh();
        }

        private void RebuildMesh()
        {
            float range = visionCone.CurrentViewRange;
            float coneAngle = visionCone.CurrentConeAngle;
            float halfAngle = coneAngle * 0.5f;
            float angleStep = coneAngle / rayCount;
            LayerMask obstacleMask = visionCone.ObstacleLayers;

            Vector3 worldOrigin = transform.position;
            _vertices[0] = new Vector3(0f, groundYOffset, 0f);

            for (int i = 0; i <= rayCount; i++)
            {
                float currentAngle = -halfAngle + (angleStep * i);
                Vector3 localDir = Quaternion.Euler(0f, currentAngle, 0f) * Vector3.forward;
                Vector3 worldDir = transform.TransformDirection(localDir);

                float dist = range;
                if (Physics.Raycast(worldOrigin, worldDir, out RaycastHit hit, range, obstacleMask, QueryTriggerInteraction.Ignore))
                {
                    dist = hit.distance;
                }

                _vertices[i + 1] = new Vector3(localDir.x * dist, groundYOffset, localDir.z * dist);
            }

            _mesh.Clear();
            _mesh.vertices = _vertices;
            _mesh.triangles = _triangles;
            _mesh.RecalculateBounds();
        }
    }
}
