using System;
using Lukamari.Gameplay;
using Lukamari.Sound;
using Lukamari.Stealth;
using UnityEngine;

namespace Lukamari.Levels
{
    /// <summary>
    /// Maps schema asset_ids and enum types to runtime prefabs for LevelLoader.
    /// </summary>
    [CreateAssetMenu(fileName = "LevelPrefabCatalog", menuName = "Lukamari/Config/Level Prefab Catalog")]
    public sealed class LevelPrefabCatalog : ScriptableObject
    {
        [Serializable]
        public struct HidingSpotEntry
        {
            public HidingSpotType type;
            public HidingSpot prefab;
        }

        [Serializable]
        public struct HazardEntry
        {
            public SoundSourceType type;
            public EnvironmentalNoiseHazard prefab;
        }

        [Serializable]
        public struct DhapEntry
        {
            public string assetId;
            public DhapBase prefab;
        }

        [Header("Dhap Home Base")]
        [SerializeField] private DhapBase defaultDhapPrefab;
        [SerializeField] private DhapEntry[] dhapPrefabs;

        [Header("Hiding Spots")]
        [SerializeField] private HidingSpot defaultHidingSpotPrefab;
        [SerializeField] private HidingSpotEntry[] hidingSpotPrefabs;

        [Header("Environmental Hazards")]
        [SerializeField] private EnvironmentalNoiseHazard defaultHazardPrefab;
        [SerializeField] private HazardEntry[] hazardPrefabs;

        public DhapBase GetDhapPrefab(string assetId)
        {
            if (dhapPrefabs != null && !string.IsNullOrEmpty(assetId))
            {
                for (int i = 0; i < dhapPrefabs.Length; i++)
                {
                    if (dhapPrefabs[i].assetId == assetId && dhapPrefabs[i].prefab != null)
                    {
                        return dhapPrefabs[i].prefab;
                    }
                }
            }

            return defaultDhapPrefab;
        }

        public HidingSpot GetHidingSpotPrefab(HidingSpotType type)
        {
            if (hidingSpotPrefabs != null)
            {
                for (int i = 0; i < hidingSpotPrefabs.Length; i++)
                {
                    if (hidingSpotPrefabs[i].type == type && hidingSpotPrefabs[i].prefab != null)
                    {
                        return hidingSpotPrefabs[i].prefab;
                    }
                }
            }

            return defaultHidingSpotPrefab;
        }

        public EnvironmentalNoiseHazard GetHazardPrefab(SoundSourceType type)
        {
            if (hazardPrefabs != null)
            {
                for (int i = 0; i < hazardPrefabs.Length; i++)
                {
                    if (hazardPrefabs[i].type == type && hazardPrefabs[i].prefab != null)
                    {
                        return hazardPrefabs[i].prefab;
                    }
                }
            }

            return defaultHazardPrefab;
        }
    }
}
