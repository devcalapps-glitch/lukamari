using Lukamari.Progression;
using NUnit.Framework;

namespace Lukamari.Tests
{
    public sealed class ProfileMergeTests
    {
        [Test]
        public void MergeTakesMaxStarsPerLevelAndUnionsUnlockedItems()
        {
            PlayerProfileData local = new PlayerProfileData
            {
                player_id = "p1",
                last_updated_utc = 200
            };
            local.level_progress.Add(new LevelProgressData { level_id = "lvl_ktm_courtyard_01", stars_earned = 3 });
            local.level_progress.Add(new LevelProgressData { level_id = "lvl_pkr_lakeside_01", stars_earned = 1 });
            local.unlocked_item_ids.Add("dhaka_topi_classic");

            PlayerProfileData cloud = new PlayerProfileData
            {
                player_id = "p1",
                last_updated_utc = 100
            };
            cloud.level_progress.Add(new LevelProgressData { level_id = "lvl_ktm_courtyard_01", stars_earned = 2 });
            cloud.level_progress.Add(new LevelProgressData { level_id = "lvl_pkr_lakeside_01", stars_earned = 3 });
            cloud.unlocked_item_ids.Add("lakhey_mask");

            PlayerProfileData merged = EncryptedProfileSaveService.MergeProfiles(local, cloud);

            Assert.Contains("dhaka_topi_classic", merged.unlocked_item_ids);
            Assert.Contains("lakhey_mask", merged.unlocked_item_ids);

            int ktmStars = merged.level_progress.Find(x => x.level_id == "lvl_ktm_courtyard_01").stars_earned;
            int pkrStars = merged.level_progress.Find(x => x.level_id == "lvl_pkr_lakeside_01").stars_earned;
            Assert.AreEqual(3, ktmStars);
            Assert.AreEqual(3, pkrStars);
        }
    }
}
