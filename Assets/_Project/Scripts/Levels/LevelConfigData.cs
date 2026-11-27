using System;
using UnityEngine;

namespace Lukamari.Levels
{
    /// <summary>
    /// Serializable DTOs matching docs/lukamari_data_schemas.json -> schemas.LevelConfig.
    /// Compatible with Unity's JsonUtility.FromJson<LevelConfigData>(json).
    /// </summary>
    [Serializable]
    public sealed class LevelConfigData
    {
        public string level_id;
        public LocalizedTextData name;
        public string region;
        public string time_of_day;
        public string[] supported_modes;
        public int round_duration_sec = 180;
        public int countdown_duration_sec = 15;
        public DhapBaseData dhap_base;
        public SpawnPointsData spawn_points;
        public HidingSpotData[] hiding_spots;
        public HazardData[] hazards_and_interactables;
        public StarObjectiveData[] star_objectives;
    }

    [Serializable]
    public struct LocalizedTextData
    {
        public string en;
        public string ne;

        public string Get(string languageCode)
        {
            if (languageCode == "ne" && !string.IsNullOrEmpty(ne))
            {
                return ne;
            }

            return en;
        }
    }

    [Serializable]
    public struct Vec2Data
    {
        public float x;
        public float y;

        /// <summary>
        /// Converts 2D level schema coordinates (x, y) to 3D isometric ground coordinates (x, 0, y).
        /// </summary>
        public Vector3 ToWorldPosition(float groundY = 0f)
        {
            return new Vector3(x, groundY, y);
        }
    }

    [Serializable]
    public sealed class DhapBaseData
    {
        public Vec2Data position;
        public float interaction_radius = 2.2f;
        public string asset_id;
    }

    [Serializable]
    public sealed class SpawnPointsData
    {
        public Vec2Data seeker;
        public Vec2Data[] hiders;
    }

    [Serializable]
    public sealed class HidingSpotData
    {
        public string spot_id;
        public string type;
        public Vec2Data position;
        public int capacity = 1;
        public float concealment_rating = 0.85f;
        public bool allows_peek = true;
    }

    [Serializable]
    public sealed class HazardData
    {
        public string entity_id;
        public string type;
        public Vec2Data position;
        public float noise_radius = 8.0f;
        public float cooldown_sec = 5.0f;
    }

    [Serializable]
    public sealed class StarObjectiveData
    {
        public int star_index;
        public string condition_type;
        public int target_value;
        public LocalizedTextData description;
    }
}
