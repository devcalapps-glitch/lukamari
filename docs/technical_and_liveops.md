# Technical Architecture & LiveOps Guide

## 1. Target Hardware & Engine Setup
- **Engine**: Unity 6 LTS (URP 2D/3D Hybrid Renderer)
- **Minimum Spec**: Android 9.0+, 3GB RAM, OpenGL ES 3.1 / Vulkan; iOS 14.0+ (iPhone 8 and newer).
- **Frame Rate Target**: Locked `60 FPS` on mid-tier devices (`Application.targetFrameRate = 60`), `30 FPS` battery-saver toggle in settings.
- **Build Size Budget**: `< 85 MB` initial APK/AAB download using Addressables for regional map packs.

## 2. Multiplayer Networking (1v4 Host-Authoritative Relay)
- **Transport**: Unity Transport Package (UTP) over **Unity Relay** (eliminates dedicated server hosting costs at launch).
- **Topology**: Room creator acts as Listen-Server Host; clients send input vectors (`Vector2 move`, `bool sprint`, `bool interact`) at `20 Hz`. Host validates positions, vision cones, and tags, broadcasting snapshots at `20 Hz` with client-side interpolation.
- **Seamless Bot Backfill**: Every player slot (`0..4`) binds to an `IInputProvider`. If a client drops (`OnClientDisconnect`), the host hot-swaps that slot's provider to `AIControllerInput` within 1 frame so the match never aborts.

## 3. Offline-First Save & Cloud Sync
- **Local Persistence**: `PlayerProfile` serialized to JSON and encrypted with AES-256 + device-bound salt.
- **Conflict Resolution**: On login/reconnect, compare `localProfile.lastUpdatedUtc` and `cloudProfile.lastUpdatedUtc`. Merge `level_progress` by taking `Math.Max(local.stars_earned, cloud.stars_earned)` per level, and union `unlocked_item_ids` so offline progress is never lost.

## 4. Anti-Cheat & Security Guardrails
- Host validates movement delta per tick (`distance <= maxSpeed * deltaTime * 1.15f`) to block speed hacks.
- Hiding spot occupancy is authoritative on the Host; clients cannot query coordinates of Hiders in `HIDDEN` state until spotted.

## 5. Telemetry & Remote Config
- **Key Analytics Events**: `match_start`, `match_end` (win_reason, duration), `dhap_tag_attempt` (success/fail), `tutorial_step_complete`, `cosmetic_unlocked`.
- **Remote Config Keys**: `seeker_base_speed`, `hider_sprint_speed`, `round_duration_sec`, `coin_win_reward`, `interstitial_ad_cooldown_sec`.
