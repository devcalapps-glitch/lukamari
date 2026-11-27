using System.Collections.Generic;

namespace Lukamari.UI
{
    /// <summary>
    /// Localization-first string table supporting English (en) and Nepali (ne)
    /// for Noto Sans / Noto Sans Devanagari UI rendering.
    /// </summary>
    public static class LocalizationService
    {
        public static string CurrentLanguage { get; private set; } = "en";

        private static readonly Dictionary<string, (string en, string ne)> Table =
            new Dictionary<string, (string en, string ne)>
            {
                { "hud_dhap_banner", ("DHAP!", "धाप!") },
                { "hud_countdown_title", ("HIDE!", "लुक!") },
                { "hud_rescued", ("TEAMMATES RESCUED!", "साथीहरू बचिए!") },
                { "hud_hiders_win", ("HIDERS WIN!", "लुक्नेहरू जिते!") },
                { "hud_seeker_wins", ("SEEKER WINS!", "चोर जित्यो!") },
                { "btn_hide", ("HIDE", "लुक") },
                { "btn_dhap", ("DHAP", "धाप") },
                { "btn_sprint", ("SPRINT", "दौड") },
                { "btn_pebble", ("PEBBLE", "ढुङ्गा") }
            };

        public static void SetLanguage(string langCode)
        {
            CurrentLanguage = langCode == "ne" ? "ne" : "en";
        }

        public static string Get(string key)
        {
            if (Table.TryGetValue(key, out (string en, string ne) entry))
            {
                return CurrentLanguage == "ne" ? entry.ne : entry.en;
            }

            return key;
        }
    }
}
