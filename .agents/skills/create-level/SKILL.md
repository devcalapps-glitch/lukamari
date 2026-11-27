---
name: create-level
description: Generates a complete, balanced Lukamari level JSON file conforming to docs/lukamari_data_schemas.json and docs/game_design_and_ai.md.
---

# Create Lukamari Level Skill

When invoked (e.g., `/create-level`), generate a new playable level configuration JSON file for **Lukamari** by following these exact steps:

1. **Read Reference Specs**:
   - Inspect `docs/lukamari_data_schemas.json` for the exact `LevelConfig` schema structure.
   - Inspect `docs/game_design_and_ai.md` for movement speeds, vision cone distances, and sound ripple radii.
2. **Gather or Infer Parameters**:
   - If the user didn't specify a region or time of day, choose an iconic Nepali setting (`KATHMANDU_TOLE`, `POKHARA_LAKESIDE`, `MUSTANG_VILLAGE`, or `CHITWAN_EDGE`) and lighting (`MORNING_GOLD`, `AFTERNOON_BRIGHT`, `DUSK_LANTERN`, or `NIGHT_MOON`).
3. **Apply Spatial Balancing Rules**:
   - Place `dhap_base` near one edge or central landmark, with `spawn_points.seeker` within `2.0m` of the `dhap_base`.
   - Place 4 `spawn_points.hiders` at least `14.0m` away from the `dhap_base`.
   - Ensure at least 6–8 `hiding_spots` (`GAGRI_POT`, `DOKO_BASKET`, `LAUNDRY_LINE`, `CHAUTARI_BUSH`, `WOOD_STACK`, `TEMPLE_PILLAR`) are spaced so no open area lacks cover within `6.0m`.
   - Place 2–4 `hazards_and_interactables` (`STRAY_DOG`, `DRY_LEAVES`, `PEBBLE_PILE`, `CREAKY_PLANK`) along high-value shortcut routes to create stealth risk-reward decisions.
   - Include localized English (`en`) and accurate Nepali (`ne`) Devanagari strings for the level name and all 3 `star_objectives`.
4. **Output & Validate**:
   - Save the generated JSON file under `Assets/StreamingAssets/Levels/<level_id>.json` (or `docs/levels/<level_id>.json` if Unity folders are not yet initialized) and verify valid JSON syntax.
