# Audio, Localization & UI Asset Specification

## 1. Adaptive Music System
Dynamic 3-stem vertical mixing driven by distance between Seeker and local Hider:
- **Stem 1 (Exploration — Always On)**: Soft acoustic *Bansuri* (bamboo flute) melody with gentle ambient courtyard breeze.
- **Stem 2 (Tension — Seeker < 14m)**: Subtle *Madal* hand-drum rhythmic pulse fades in.
- **Stem 3 (Chase — Spotted / < 6m)**: Fast *Madal* tempo + *Sarangi* strings stinger.

## 2. Sound Effects & Nepali Voice Cues
- **Countdown Voice Lines (Child VO — Nepali)**: *"Ek, dui, tin, char, paanch... chha, saat, aath, nau, das... Aaye hai!"* ("Here I come!")
- **Action Cues**: *"Dhap!"* shout on base tag; clay resonance thud when entering *Gagri* pot; rustling bamboo for *Doko* disguise.
- **Surface Foley**: Stone courtyard footsteps, dry leaf crunch, wooden balcony creak, distant temple bell (*ghanta*), street dog bark.

## 3. HUD & Screen Wireframes
- **In-Game HUD**:
  - **Top-Left**: Match countdown timer (`02:45`) + Hider status icons (Active / Hidden / Captured count).
  - **Top-Right**: Pause button + Mini-compass pointing toward *Dhap* home base.
  - **Bottom-Left**: Floating virtual thumbstick (dynamic anchor within bottom-left quadrant).
  - **Bottom-Right**: Two ergonomic thumb buttons—Primary Context Action (**Hide / Disguise / Tag Dhap**) and Secondary (**Sprint / Throw Pebble**) wrapped by a circular stamina arc.

## 4. Localization & Font Pipeline
- Supported locales at launch: `en` (English) and `ne` (Nepali).
- Generate TextMeshPro Font Asset for **Noto Sans Devanagari** with full conjunct glyph support (*aksharas*) and fallback to **Baloo 2** for numerals and Latin text.
