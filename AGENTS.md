# AGENTS.md — Lukamari Mobile Game Development Guide

## Project Overview
**Lukamari (लुकामारी)** is a culturally authentic 2.5D isometric stealth-action mobile game inspired by the traditional Nepali game of Hide-and-Seek. Built in **Unity 6 (URP)** for Android and iOS, it features a unified single-player offline campaign and 1v4 online/private-room multiplayer.

## Architecture & Documentation Map
Before modifying systems or creating assets, consult the relevant specification in `/docs/`:
- **`docs/product.md`**: Core gameplay loop, unified single/multiplayer architecture, UX rules, color palette, typography, and animation guide.
- **`docs/game_design_and_ai.md`**: Movement/vision/stamina constants, sound ripple radii, Seeker & Hider AI Finite State Machines, dual-currency economy, and 60s FTUE tutorial.
- **`docs/technical_and_liveops.md`**: Unity 6 mobile performance budgets, Host-Authoritative Relay networking, seamless AI bot backfill, AES-256 save sync, and Remote Config.
- **`docs/audio_and_ui_assets.md`**: Adaptive Bansuri/Madal music stems, Nepali voice cues, surface foley list, HUD wireframes, and Devanagari font setup.
- **`docs/launch_and_compliance.md`**: ASO store copy, screenshot/trailer storyboard, COPPA/GDPR-K compliance, and soft-launch KPIs.
- **`docs/lukamari_data_schemas.json`**: Master JSON schema and sample payloads for levels, cosmetics, player profiles, and multiplayer state.

## Engineering Standards
1. **Unified Gameplay Interfaces**: Never duplicate logic for Single-Player vs. Multiplayer. Both modes must drive characters through a shared `IInputProvider` (`LocalPlayerInput`, `AIControllerInput`, `NetworkInput`).
2. **Mobile 60 FPS Performance**: Target mid-range Android devices (4GB RAM). Avoid per-frame heap allocations (`new`, LINQ, string concatenation) inside `Update()` or `FixedUpdate()`. Pool all VFX, sound ripples, and UI indicators.
3. **Localization First**: All player-facing strings must support English (`en`) and Nepali (`ne`) via localization keys using Noto Sans Devanagari fallback fonts.

## Step-by-Step Build Backlog
1. **Core Movement & Isometric Camera**: Implement virtual joystick movement, sprint stamina, and 2.5D isometric camera follow with building transparency occlusion.
2. **Vision Cones & Stealth Detection**: Build Seeker stencil/mesh vision cones, line-of-sight raycasts, and hiding spot concealment (`GAGRI_POT`, `LAUNDRY_LINE`, `CHAUTARI_BUSH`).
3. **Sound Ripple System**: Implement pooled visual/audio noise rings triggered by sprinting, dry leaves, stray dogs, and thrown pebbles.
4. **Dhap (Home Base) & Tag Mechanics**: Implement the 15-second Nepali countdown, Hider capture state, and high-stakes *Dhap* rescue/instant-win interaction.
5. **AI State Machines**: Implement Seeker (`Counting -> Patrolling -> Investigating -> Chasing`) and Hider (`Scattering -> Hiding -> Relocating -> DashingForDhap`) bots.
6. **JSON Level Loader**: Build a runtime parser loading `LevelConfig` payloads from `docs/lukamari_data_schemas.json`.
7. **Unity Gaming Services (UGS) Multiplayer**: Integrate Lobby (4-digit room codes), Relay, Netcode for GameObjects, and seamless bot backfill.
8. **Meta Progression & UI**: Implement offline encrypted save profiles, *Mohar*/*Asharfi* economy, cosmetic loadouts, and HUD.
