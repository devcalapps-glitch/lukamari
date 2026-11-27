using System;
using System.Collections.Generic;
using Lukamari.AI;
using Lukamari.Gameplay;
using Lukamari.Sound;
using Lukamari.Stealth;
using UnityEngine;

namespace Lukamari.Levels
{
    /// <summary>
    /// Runtime JSON level parser and spawner for LevelConfig payloads.
    /// </summary>
    public sealed class LevelLoader : MonoBehaviour
    {
        [Header("Dependencies")]
        [SerializeField] private LevelPrefabCatalog prefabCatalog;
        [SerializeField] private Transform levelRoot;
        [SerializeField] private MatchFlowController matchFlow;
        [SerializeField] private SeekerVisionCone seekerVisionCone;
        [SerializeField] private SeekerAIController seekerAI;
        [SerializeField] private List<HiderAIController> hiderAIs = new List<HiderAIController>(4);

        private readonly List<HidingSpot> _spawnedSpots = new List<HidingSpot>(32);
        private readonly List<EnvironmentalNoiseHazard> _spawnedHazards = new List<EnvironmentalNoiseHazard>(16);

        public LevelConfigData CurrentLevel { get; private set; }
        public DhapBase SpawnedDhapBase { get; private set; }
        public IReadOnlyList<HidingSpot> SpawnedHidingSpots => _spawnedSpots;
        public IReadOnlyList<EnvironmentalNoiseHazard> SpawnedHazards => _spawnedHazards;

        public event Action<LevelConfigData> OnLevelLoaded;

        public bool LoadFromTextAsset(TextAsset jsonAsset)
        {
            if (jsonAsset == null)
            {
                Debug.LogError("[LevelLoader] JSON TextAsset is null.");
                return false;
            }

            return LoadFromJson(jsonAsset.text);
        }

        public bool LoadFromJson(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                Debug.LogError("[LevelLoader] JSON payload is empty.");
                return false;
            }

            LevelConfigData data = JsonUtility.FromJson<LevelConfigData>(json);
            if (data == null || string.IsNullOrEmpty(data.level_id))
            {
                Debug.LogError("[LevelLoader] Failed to parse LevelConfigData.");
                return false;
            }

            LoadLevel(data);
            return true;
        }

        public void LoadLevel(LevelConfigData data)
        {
            ClearCurrentLevel();
            CurrentLevel = data;

            Transform parent = levelRoot != null ? levelRoot : transform;

            // 1. Configure MatchFlow timing
            if (matchFlow != null)
            {
                matchFlow.Configure(data.round_duration_sec, data.countdown_duration_sec);
            }

            // 2. Configure Seeker Vision TimeOfDay
            if (seekerVisionCone != null && Enum.TryParse(data.time_of_day, true, out TimeOfDay parsedTime))
            {
                seekerVisionCone.SetTimeOfDay(parsedTime);
            }

            // 3. Spawn Dhap Home Base
            if (data.dhap_base != null && prefabCatalog != null)
            {
                DhapBase dhapPrefab = prefabCatalog.GetDhapPrefab(data.dhap_base.asset_id);
                if (dhapPrefab != null)
                {
                    SpawnedDhapBase = Instantiate(
                        dhapPrefab,
                        data.dhap_base.position.ToWorldPosition(),
                        Quaternion.identity,
                        parent);
                    SpawnedDhapBase.Configure(data.dhap_base.interaction_radius);
                }
            }

            // 4. Spawn Hiding Spots
            if (data.hiding_spots != null && prefabCatalog != null)
            {
                for (int i = 0; i < data.hiding_spots.Length; i++)
                {
                    HidingSpotData spotData = data.hiding_spots[i];
                    if (spotData == null)
                    {
                        continue;
                    }

                    if (!Enum.TryParse(spotData.type, true, out HidingSpotType spotType))
                    {
                        spotType = HidingSpotType.GAGRI_POT;
                    }

                    HidingSpot prefab = prefabCatalog.GetHidingSpotPrefab(spotType);
                    if (prefab == null)
                    {
                        continue;
                    }

                    HidingSpot instance = Instantiate(
                        prefab,
                        spotData.position.ToWorldPosition(),
                        Quaternion.identity,
                        parent);
                    instance.Configure(
                        spotData.spot_id,
                        spotType,
                        spotData.capacity,
                        spotData.concealment_rating,
                        spotData.allows_peek);
                    _spawnedSpots.Add(instance);
                }
            }

            // 5. Spawn Environmental Hazards
            if (data.hazards_and_interactables != null && prefabCatalog != null)
            {
                for (int i = 0; i < data.hazards_and_interactables.Length; i++)
                {
                    HazardData hazardData = data.hazards_and_interactables[i];
                    if (hazardData == null)
                    {
                        continue;
                    }

                    if (!Enum.TryParse(hazardData.type, true, out SoundSourceType hazardType))
                    {
                        // PEBBLE_PILE or unknown types are skipped here if not a SoundSourceType hazard
                        continue;
                    }

                    EnvironmentalNoiseHazard prefab = prefabCatalog.GetHazardPrefab(hazardType);
                    if (prefab == null)
                    {
                        continue;
                    }

                    EnvironmentalNoiseHazard instance = Instantiate(
                        prefab,
                        hazardData.position.ToWorldPosition(),
                        Quaternion.identity,
                        parent);
                    instance.Configure(
                        hazardData.entity_id,
                        hazardType,
                        hazardData.noise_radius,
                        hazardData.cooldown_sec);
                    _spawnedHazards.Add(instance);
                }
            }

            // 6. Wire AI controllers with spawned hiding spots
            if (seekerAI != null)
            {
                seekerAI.SetPatrolSpots(_spawnedSpots);
            }

            for (int i = 0; i < hiderAIs.Count; i++)
            {
                if (hiderAIs[i] != null)
                {
                    hiderAIs[i].SetHidingSpots(_spawnedSpots);
                }
            }

            OnLevelLoaded?.Invoke(data);
        }

        public Vector3 GetSeekerSpawnPosition()
        {
            if (CurrentLevel != null && CurrentLevel.spawn_points != null)
            {
                return CurrentLevel.spawn_points.seeker.ToWorldPosition();
            }

            return Vector3.zero;
        }

        public Vector3 GetHiderSpawnPosition(int hiderIndex)
        {
            if (CurrentLevel != null &&
                CurrentLevel.spawn_points != null &&
                CurrentLevel.spawn_points.hiders != null &&
                CurrentLevel.spawn_points.hiders.Length > 0)
            {
                int safeIndex = Mathf.Abs(hiderIndex) % CurrentLevel.spawn_points.hiders.Length;
                return CurrentLevel.spawn_points.hiders[safeIndex].ToWorldPosition();
            }

            return Vector3.zero;
        }

        public void ClearCurrentLevel()
        {
            if (SpawnedDhapBase != null)
            {
                Destroy(SpawnedDhapBase.gameObject);
                SpawnedDhapBase = null;
            }

            for (int i = 0; i < _spawnedSpots.Count; i++)
            {
                if (_spawnedSpots[i] != null)
                {
                    Destroy(_spawnedSpots[i].gameObject);
                }
            }

            _spawnedSpots.Clear();

            for (int i = 0; i < _spawnedHazards.Count; i++)
            {
                if (_spawnedHazards[i] != null)
                {
                    Destroy(_spawnedHazards[i].gameObject);
                }
            }

            _spawnedHazards.Clear();
            CurrentLevel = null;
        }
    }
}
