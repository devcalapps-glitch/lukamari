using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace Lukamari.Progression
{
    [Serializable]
    public sealed class PlayerProfileData
    {
        public string player_id;
        public string display_name = "Player";
        public int level = 1;
        public int xp;
        public CurrencyWalletData currencies = new CurrencyWalletData();
        public PlayerStatsData stats = new PlayerStatsData();
        public List<LevelProgressData> level_progress = new List<LevelProgressData>();
        public List<string> unlocked_item_ids = new List<string>();
        public EquippedLoadoutData equipped_loadout = new EquippedLoadoutData();
        public long last_updated_utc;
    }

    [Serializable]
    public sealed class CurrencyWalletData
    {
        public int mohar_coins;
        public int asharfi_gems;
    }

    [Serializable]
    public sealed class PlayerStatsData
    {
        public int matches_played;
        public int hider_wins;
        public int seeker_wins;
        public int dhap_tags;
        public int teammates_rescued;
    }

    [Serializable]
    public sealed class LevelProgressData
    {
        public string level_id;
        public int stars_earned;
    }

    [Serializable]
    public sealed class EquippedLoadoutData
    {
        public string character_id = "char_default";
        public string headwear_id = "";
        public string outfit_id = "";
        public string disguise_prop_id = "";
        public string dhap_emote_id = "";
    }

    /// <summary>
    /// Offline-first AES-256 encrypted profile persistence with timestamp-based cloud merge
    /// (docs/technical_and_liveops.md).
    /// </summary>
    public static class EncryptedProfileSaveService
    {
        private const string SaveFileName = "lukamari_profile.sav";
        private static readonly byte[] AppPepper = Encoding.UTF8.GetBytes("Lukamari_Nepali_HideAndSeek_v1");

        private static string SavePath => Path.Combine(Application.persistentDataPath, SaveFileName);

        public static PlayerProfileData LoadLocalOrCreate()
        {
            if (!File.Exists(SavePath))
            {
                return CreateNewProfile();
            }

            try
            {
                byte[] encryptedBytes = File.ReadAllBytes(SavePath);
                string json = DecryptAes256(encryptedBytes);
                PlayerProfileData profile = JsonUtility.FromJson<PlayerProfileData>(json);
                return profile ?? CreateNewProfile();
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[EncryptedProfileSaveService] Failed to load save, creating fresh profile: {ex.Message}");
                return CreateNewProfile();
            }
        }

        public static void SaveLocal(PlayerProfileData profile)
        {
            if (profile == null)
            {
                return;
            }

            profile.last_updated_utc = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            string json = JsonUtility.ToJson(profile);
            byte[] encrypted = EncryptAes256(json);
            File.WriteAllBytes(SavePath, encrypted);
        }

        /// <summary>
        /// Merges local and cloud profiles without losing offline progress:
        /// - Takes Math.Max(stars_earned) per level_id
        /// - Unions unlocked_item_ids
        /// - Takes newer profile for display_name, loadout, currencies, and stats.
        /// </summary>
        public static PlayerProfileData MergeProfiles(PlayerProfileData local, PlayerProfileData cloud)
        {
            if (local == null) return cloud ?? CreateNewProfile();
            if (cloud == null) return local;

            PlayerProfileData primary = local.last_updated_utc >= cloud.last_updated_utc ? local : cloud;
            PlayerProfileData secondary = ReferenceEquals(primary, local) ? cloud : local;

            // Merge level_progress by max stars per level
            Dictionary<string, int> maxStars = new Dictionary<string, int>();
            AddLevelProgress(maxStars, primary.level_progress);
            AddLevelProgress(maxStars, secondary.level_progress);

            primary.level_progress.Clear();
            foreach (KeyValuePair<string, int> kvp in maxStars)
            {
                primary.level_progress.Add(new LevelProgressData
                {
                    level_id = kvp.Key,
                    stars_earned = kvp.Value
                });
            }

            // Union unlocked_item_ids
            HashSet<string> unlocked = new HashSet<string>(primary.unlocked_item_ids);
            for (int i = 0; i < secondary.unlocked_item_ids.Count; i++)
            {
                unlocked.Add(secondary.unlocked_item_ids[i]);
            }

            primary.unlocked_item_ids.Clear();
            foreach (string id in unlocked)
            {
                primary.unlocked_item_ids.Add(id);
            }

            primary.last_updated_utc = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            return primary;
        }

        private static void AddLevelProgress(Dictionary<string, int> map, List<LevelProgressData> list)
        {
            if (list == null) return;
            for (int i = 0; i < list.Count; i++)
            {
                LevelProgressData entry = list[i];
                if (entry == null || string.IsNullOrEmpty(entry.level_id)) continue;

                if (map.TryGetValue(entry.level_id, out int existing))
                {
                    map[entry.level_id] = Math.Max(existing, entry.stars_earned);
                }
                else
                {
                    map[entry.level_id] = entry.stars_earned;
                }
            }
        }

        private static PlayerProfileData CreateNewProfile()
        {
            return new PlayerProfileData
            {
                player_id = Guid.NewGuid().ToString(),
                last_updated_utc = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
            };
        }

        private static byte[] DeriveKey()
        {
            byte[] deviceSalt = Encoding.UTF8.GetBytes(SystemInfo.deviceUniqueIdentifier ?? "fallback_device");
            using (Rfc2898DeriveBytes kdf = new Rfc2898DeriveBytes(AppPepper, deviceSalt, 10000, HashAlgorithmName.SHA256))
            {
                return kdf.GetBytes(32); // AES-256
            }
        }

        private static byte[] EncryptAes256(string plainText)
        {
            using (Aes aes = Aes.Create())
            {
                aes.KeySize = 256;
                aes.Key = DeriveKey();
                aes.GenerateIV();

                using (MemoryStream ms = new MemoryStream())
                {
                    ms.Write(aes.IV, 0, aes.IV.Length);
                    using (CryptoStream cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write))
                    using (StreamWriter sw = new StreamWriter(cs, Encoding.UTF8))
                    {
                        sw.Write(plainText);
                    }

                    return ms.ToArray();
                }
            }
        }

        private static string DecryptAes256(byte[] cipherWithIv)
        {
            using (Aes aes = Aes.Create())
            {
                aes.KeySize = 256;
                aes.Key = DeriveKey();

                byte[] iv = new byte[16];
                Buffer.BlockCopy(cipherWithIv, 0, iv, 0, iv.Length);
                aes.IV = iv;

                using (MemoryStream ms = new MemoryStream(cipherWithIv, iv.Length, cipherWithIv.Length - iv.Length))
                using (CryptoStream cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Read))
                using (StreamReader sr = new StreamReader(cs, Encoding.UTF8))
                {
                    return sr.ReadToEnd();
                }
            }
        }
    }
}
