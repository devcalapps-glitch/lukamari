# Product Specification — Lukamari (लुकामारी)

## 1. Vision & Core Concept
**Lukamari** brings the beloved Nepali childhood game of Hide-and-Seek to mobile devices in a cozy, stylized 2.5D isometric world. Players experience quick 3-minute rounds set across Kathmandu courtyards, Pokhara lakesides, and Himalayan villages—playable both **100% offline** in Single-Player and **online/locally** in 1v4 Multiplayer.

## 2. Core Features
### Unified Gameplay Loop (1 Seeker vs. 3–4 Hiders)
1. **Countdown Phase (15s)**: The Seeker (*Chor*) covers their eyes at the *Dhap* (home base—a peepal tree, temple pillar, or painted wall) and counts aloud in Nepali (*"Ek, dui, tin..."*) while Hiders scatter.
2. **Hunt & Sneak Phase (165s)**:
   - Hiders conceal themselves inside traditional props (*Gagri* clay water pots, *Doko* bamboo baskets, drying laundry lines, *Chautari* bushes) or use prop disguises.
   - **The Dhap Mechanic**: Hiders can survive until the timer expires, OR risk a sprint back to tag the *Dhap*—either rescuing all captured teammates or claiming an instant solo bonus win.
3. **Capture & Rescue**: Spotting and tagging a Hider sends them to wait at the *Dhap* perimeter until a teammate tags the base to free them.

### Dual Game Modes
- **Single-Player (*Tole* Campaign)**: Stage-based progression across iconic Nepali regions with 3-star challenges (*Win without sprinting*, *Rescue 2 friends*, *Tag Dhap under 90s*). Fully offline.
- **Multiplayer (*Pasal* Party & Quick Match)**: 1v4 matchmaking plus 4-digit private room codes for friends and family. Disconnected players are seamlessly replaced by AI bots.

## 3. Technical Architecture (Frontend & Backend)
- **Frontend**: Unity 6 (Universal Render Pipeline), C#, TextMeshPro with Noto Sans Devanagari, New Input System (virtual left-thumb joystick + 2 context action buttons).
- **Backend & Services**:
  - **Unity Gaming Services (UGS)**: Authentication (Anonymous + Google Play / Apple Sign-In), Lobby (4-digit room codes), Relay (P2P NAT traversal without dedicated server costs), Cloud Save, and Remote Config.
  - **Local Storage**: Encrypted JSON save file (`Application.persistentDataPath`) with timestamp-based cloud merge on reconnect.

## 4. Design & Level Guidelines
- **Camera**: Fixed 45-degree isometric angle with dynamic wall/roof fade shader when characters walk behind architecture.
- **Sightlines & Cover**: Every open courtyard must offer at least 2 cover objects within a 1.5-second sprint radius.
- **Risk-Reward Sound**: Sprinting, stepping on dry leaves, or startling street dogs emits visible concentric sound ripples that alert the Seeker.

## 5. Styling Guide
- **Color Palette**:
  - Terracotta Brick: `#C85A32`
  - Marigold Gold: `#F4A226`
  - Himalayan Slate Blue: `#2E4057`
  - Courtyard Stone: `#D9D2C5`
  - Lantern Warm Glow: `#FFE082`
  - Alert Crimson (Vision Cone): `#E63946` (35% opacity)
- **Typography**:
  - Headings: *Baloo 2* (rounded, playful)
  - Body / Nepali Script: *Noto Sans* & *Noto Sans Devanagari*

## 6. Animation Guide
- **Characters**: Exaggerated squash-and-stretch idle breathing; tip-toe crouch walk when sneaking; comedic dust-cloud puff when diving into a *Gagri* pot.
- **UI & Feedback**: Spring-physics popups for *"DHAP!"* banners; expanding radial rings for sound ripples; pulsing vignette heartbeat when the Seeker enters within 6 meters.
