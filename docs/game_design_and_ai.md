# Game Design, Balancing & AI Specification

## 1. Core Gameplay Constants (v1.0 Tuning)
| Parameter | Value | Notes |
| :--- | :--- | :--- |
| **Hider Walk Speed** | `3.8 m/s` | Silent (0m noise radius) |
| **Hider Sprint Speed** | `6.2 m/s` | Drains stamina; emits `5.5m` noise ripple |
| **Seeker Base Speed** | `4.6 m/s` | Faster than Hider walk, slower than sprint |
| **Seeker Chase Speed** | `5.8 m/s` | Triggered when Hider is inside vision cone |
| **Stamina Max / Drain / Regen** | `100` / `25 per sec` / `15 per sec` | 1.5s regen delay after depletion |
| **Seeker Vision Cone (Day)** | `75°` angle, `11.0 m` range | Blocked by solid walls & tall props |
| **Seeker Vision Cone (Dusk)** | `60°` angle, `9.5 m` range | Flashlight beam illuminates hiding spots |
| **Dhap Tag Radius** | `2.2 m` | Requires `0.6s` channel or instant tap |

## 2. Sound Ripple Radii
- **Hider Sprint Footsteps**: `5.5 m` (every 0.4s)
- **Dry Leaves / Creaky Plank**: `8.0 m`
- **Startled Stray Dog Bark**: `11.0 m` (12s cooldown)
- **Thrown Pebble Distraction**: `10.0 m` at impact point (8s cooldown)

## 3. AI Finite State Machines (FSM)
### Seeker AI
1. **`Counting`**: Stationary at *Dhap* facing wall for `countdown_duration_sec`.
2. **`Patrolling`**: Navigates weighted waypoints via NavMesh, prioritizing high-value hiding spots (`concealment_rating > 0.7`) without reading hidden player coordinates.
3. **`Investigating`**: Triggered upon receiving a Sound Ripple event inside hearing range (`14m`). Moves to noise origin and performs a 360° look-around.
4. **`Chasing`**: Triggered when a non-concealed Hider enters the vision cone. Pursues until tag range (`1.3m`) or line-of-sight is lost for `3.5s`.

### Hider AI
1. **`Scattering`**: Moves away from *Dhap* along diverging NavMesh paths during countdown.
2. **`Hiding`**: Enters nearest unoccupied `HidingSpot` before countdown hits `2s`.
3. **`Relocating`**: If Seeker approaches within `5m` and concealment is `< 0.8`, sneaks to secondary cover when Seeker's vision cone faces away.
4. **`DashingForDhap`**: Triggered when Seeker is `> 16m` away from *Dhap* and at least 1 teammate is captured (or timer `< 20s`).

## 4. Dual-Currency Economy & Progression
- **Mohar Coins (Soft Currency)**: Earned every match (`50` participation, `+100` win, `+40` per teammate rescued). Used for Common/Rare outfits, *Dhaka Topi* variants, and disguises.
- **Asharfi Gems (Hard Currency)**: Earned via 3-star milestones, seasonal leaderboards, or optional IAP. Used for Epic/Festival cosmetics (e.g., *Lakhey Mask*, *Tihar Lantern Trail*).
- **Fair Play Rule**: Cosmetic stat modifiers are capped at `±5%` (e.g., `0.95x` noise radius) so skill and map knowledge always dominate.

## 5. 60-Second Interactive Tutorial (FTUE)
- **0–15s**: Move with virtual joystick into a *Gagri* pot while Seeker counts.
- **15–35s**: Seeker walks past; prompt teaches pebble throw distraction.
- **35–60s**: Sprint to the *Dhap* tree and tap the *Dhap* button to rescue an AI friend and win.
