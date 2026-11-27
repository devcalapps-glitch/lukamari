using UnityEngine;
using UnityEngine.AI;

namespace Lukamari.AI
{
    /// <summary>
    /// Reusable NavMesh path helper that avoids per-frame allocations by caching
    /// a single NavMeshPath and corner buffer.
    /// </summary>
    public sealed class NavMeshSteeringHelper
    {
        private const int MaxCorners = 32;
        private readonly NavMeshPath _path = new NavMeshPath();
        private readonly Vector3[] _corners = new Vector3[MaxCorners];
        private int _cornerCount;
        private int _currentCornerIndex;
        private float _nextRepathTime;

        public bool HasPath => _cornerCount > 0 && _currentCornerIndex < _cornerCount;

        public void ClearPath()
        {
            _cornerCount = 0;
            _currentCornerIndex = 0;
        }

        /// <summary>
        /// Recalculates the NavMesh path at most every repathIntervalSec and returns
        /// the horizontal steering direction toward the next corner.
        /// </summary>
        public Vector3 GetSteeringDirection(
            Vector3 currentPosition,
            Vector3 destination,
            float repathIntervalSec = 0.35f,
            float cornerArrivalDist = 0.45f)
        {
            if (Time.time >= _nextRepathTime || !HasPath)
            {
                _nextRepathTime = Time.time + repathIntervalSec;
                if (NavMesh.CalculatePath(currentPosition, destination, NavMesh.AllAreas, _path))
                {
                    _cornerCount = _path.GetCornersNonAlloc(_corners);
                    _currentCornerIndex = _cornerCount > 1 ? 1 : 0;
                }
                else
                {
                    _cornerCount = 0;
                }
            }

            if (!HasPath)
            {
                // Fallback direct steering if NavMesh is not baked yet
                Vector3 direct = destination - currentPosition;
                direct.y = 0f;
                return direct.sqrMagnitude > 0.01f ? direct.normalized : Vector3.zero;
            }

            float arrivalSqr = cornerArrivalDist * cornerArrivalDist;
            while (_currentCornerIndex < _cornerCount)
            {
                Vector3 toCorner = _corners[_currentCornerIndex] - currentPosition;
                toCorner.y = 0f;
                if (toCorner.sqrMagnitude <= arrivalSqr)
                {
                    _currentCornerIndex++;
                }
                else
                {
                    return toCorner.normalized;
                }
            }

            return Vector3.zero;
        }
    }
}
