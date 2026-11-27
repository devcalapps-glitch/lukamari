using System.Collections.Generic;
using UnityEngine;

namespace Lukamari.Stealth
{
    /// <summary>
    /// Interactive concealment prop (Gagri pot, Laundry line, Chautari bush, etc.).
    /// Occupancy is tracked authoritatively with zero per-frame allocations.
    /// </summary>
    public sealed class HidingSpot : MonoBehaviour
    {
        [Header("Schema Metadata")]
        [SerializeField] private string spotId;
        [SerializeField] private HidingSpotType spotType = HidingSpotType.GAGRI_POT;
        [SerializeField, Min(1)] private int capacity = 1;
        [SerializeField, Range(0f, 1f)] private float concealmentRating = 0.9f;
        [SerializeField] private bool allowsPeek = true;

        [Header("Anchors")]
        [SerializeField] private Transform hideAnchor;
        [SerializeField] private Transform exitAnchor;

        private readonly List<HiderStealthController> _occupants = new List<HiderStealthController>(2);

        public string SpotId => spotId;
        public HidingSpotType SpotType => spotType;
        public int Capacity => capacity;
        public float ConcealmentRating => concealmentRating;
        public bool AllowsPeek => allowsPeek;
        public int OccupantCount => _occupants.Count;
        public bool HasSpace => _occupants.Count < capacity;

        public Vector3 HidePosition => hideAnchor != null ? hideAnchor.position : transform.position;
        public Vector3 ExitPosition => exitAnchor != null ? exitAnchor.position : transform.position + transform.forward;

        public void Configure(string id, HidingSpotType type, int maxCapacity, float concealment, bool peek)
        {
            spotId = id;
            spotType = type;
            capacity = Mathf.Max(1, maxCapacity);
            concealmentRating = Mathf.Clamp01(concealment);
            allowsPeek = peek;
        }

        public bool TryEnter(HiderStealthController hider)
        {
            if (hider == null || !HasSpace || _occupants.Contains(hider))
            {
                return false;
            }

            _occupants.Add(hider);
            return true;
        }

        public void Exit(HiderStealthController hider)
        {
            if (hider == null)
            {
                return;
            }

            _occupants.Remove(hider);
        }
    }
}
