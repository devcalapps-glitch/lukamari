namespace Lukamari.Stealth
{
    /// <summary>
    /// Matches docs/lukamari_data_schemas.json hiding_spots[].type.
    /// </summary>
    public enum HidingSpotType : byte
    {
        GAGRI_POT = 0,
        DOKO_BASKET = 1,
        LAUNDRY_LINE = 2,
        CHAUTARI_BUSH = 3,
        WOOD_STACK = 4,
        TEMPLE_PILLAR = 5
    }

    /// <summary>
    /// Matches docs/lukamari_data_schemas.json time_of_day.
    /// </summary>
    public enum TimeOfDay : byte
    {
        MORNING_GOLD = 0,
        AFTERNOON_BRIGHT = 1,
        DUSK_LANTERN = 2,
        NIGHT_MOON = 3
    }
}
