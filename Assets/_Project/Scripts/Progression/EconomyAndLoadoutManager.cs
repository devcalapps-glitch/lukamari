using System;
using UnityEngine;

namespace Lukamari.Progression
{
    /// <summary>
    /// Manages Mohar (soft currency), Asharfi (hard currency), match rewards,
    /// and cosmetic unlocks/loadouts (docs/game_design_and_ai.md).
    /// </summary>
    public sealed class EconomyAndLoadoutManager : MonoBehaviour
    {
        public const int MoharParticipationReward = 50;
        public const int MoharWinBonus = 100;
        public const int MoharPerRescueBonus = 40;

        public PlayerProfileData Profile { get; private set; }

        public event Action<int, int> OnCurrenciesChanged;
        public event Action<string> OnCosmeticUnlocked;

        private void Awake()
        {
            Profile = EncryptedProfileSaveService.LoadLocalOrCreate();
        }

        public int GrantMatchRewards(bool wonMatch, int teammatesRescued, bool wasHider)
        {
            int moharEarned = MoharParticipationReward
                + (wonMatch ? MoharWinBonus : 0)
                + (Mathf.Max(0, teammatesRescued) * MoharPerRescueBonus);

            Profile.currencies.mohar_coins += moharEarned;
            Profile.stats.matches_played++;
            Profile.stats.teammates_rescued += Mathf.Max(0, teammatesRescued);

            if (wonMatch)
            {
                if (wasHider) Profile.stats.hider_wins++;
                else Profile.stats.seeker_wins++;
            }

            EncryptedProfileSaveService.SaveLocal(Profile);
            OnCurrenciesChanged?.Invoke(Profile.currencies.mohar_coins, Profile.currencies.asharfi_gems);
            return moharEarned;
        }

        public bool TryPurchaseCosmeticWithMohar(string itemId, int price)
        {
            if (string.IsNullOrEmpty(itemId) || price < 0 || IsItemUnlocked(itemId))
            {
                return false;
            }

            if (Profile.currencies.mohar_coins < price)
            {
                return false;
            }

            Profile.currencies.mohar_coins -= price;
            Profile.unlocked_item_ids.Add(itemId);
            EncryptedProfileSaveService.SaveLocal(Profile);

            OnCurrenciesChanged?.Invoke(Profile.currencies.mohar_coins, Profile.currencies.asharfi_gems);
            OnCosmeticUnlocked?.Invoke(itemId);
            return true;
        }

        public bool TryPurchaseCosmeticWithAsharfi(string itemId, int price)
        {
            if (string.IsNullOrEmpty(itemId) || price < 0 || IsItemUnlocked(itemId))
            {
                return false;
            }

            if (Profile.currencies.asharfi_gems < price)
            {
                return false;
            }

            Profile.currencies.asharfi_gems -= price;
            Profile.unlocked_item_ids.Add(itemId);
            EncryptedProfileSaveService.SaveLocal(Profile);

            OnCurrenciesChanged?.Invoke(Profile.currencies.mohar_coins, Profile.currencies.asharfi_gems);
            OnCosmeticUnlocked?.Invoke(itemId);
            return true;
        }

        public bool IsItemUnlocked(string itemId)
        {
            return Profile != null && Profile.unlocked_item_ids.Contains(itemId);
        }

        public void RecordLevelStars(string levelId, int starsEarned)
        {
            if (string.IsNullOrEmpty(levelId))
            {
                return;
            }

            int clamped = Mathf.Clamp(starsEarned, 0, 3);
            for (int i = 0; i < Profile.level_progress.Count; i++)
            {
                if (Profile.level_progress[i].level_id == levelId)
                {
                    Profile.level_progress[i].stars_earned = Mathf.Max(Profile.level_progress[i].stars_earned, clamped);
                    EncryptedProfileSaveService.SaveLocal(Profile);
                    return;
                }
            }

            Profile.level_progress.Add(new LevelProgressData { level_id = levelId, stars_earned = clamped });
            EncryptedProfileSaveService.SaveLocal(Profile);
        }
    }
}
