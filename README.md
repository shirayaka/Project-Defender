# Project Defender

[![Unity](https://img.shields.io/badge/Unity-6000.0.75f1-000000?style=for-the-badge&logo=unity&logoColor=white)](https://unity.com/)
[![Language](https://img.shields.io/badge/Language-C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)](#how-to-run)
[![Platform](https://img.shields.io/badge/Platform-Windows%20PC-0078D6?style=for-the-badge&logo=windows&logoColor=white)](#how-to-run)
[![GDD](https://img.shields.io/badge/Game%20Design%20Document-Google%20Docs-4285F4?style=for-the-badge&logo=googledocs&logoColor=white)](https://docs.google.com/document/d/1bhgemMiW3FflYZGpOzYFm1VDbe4XZQ7fxU3MBejwPy8/edit?usp=sharing)

> **Game Design Document (GDD):** [Read the full Project Defender GDD on Google Docs](https://docs.google.com/document/d/1bhgemMiW3FflYZGpOzYFm1VDbe4XZQ7fxU3MBejwPy8/edit?usp=sharing)

## Game Overview

**Project Defender** is a 2D tactical base-builder and wave-defense prototype built in Unity. Across **5 escalating phases**, the player acts as a battlefield commander who must expand their defensive perimeter, recruit armored squads within a tight Gold budget, and watch their formations hold the line against incoming enemy waves.

The core loop alternates between two tightly connected phases:

1. **Build Phase (Preparation & Economy)**
   - The battlefield contains **10 tactical deployment plots** — **3 plots start unlocked** and **7 start locked**.
   - The player starts with **1,500 Gold** and faces an immediate economic trade-off: spend Gold to **unlock additional plots** (starting at **500 Gold** and scaling by **+250 Gold** per unlock) to widen formation capacity, or invest directly into **stronger squads** on existing plots.
   - Deployed squads can also be **sold** between waves for a **50% proportional refund** based on surviving units, freeing up both Gold and plot space to adapt to upcoming threats.

2. **Defense Phase (Wave Combat)**
   - Clicking **Start Wave** deploys the incoming enemy formation and activates autonomous combat AI for both sides.
   - Player and enemy units independently acquire targets, maneuver with ally-separation steering, rotate their turrets, and exchange fire.
   - Destroying enemy units awards Gold immediately (**+250 Gold** per Armored Car, **+750 Gold** per Tank, **+2,500 Gold** per Artillery Barrage), directly feeding into the next Build Phase.

### Unit Roster

Each unit archetype serves a distinct strategic role and is configured via ScriptableObjects:

| Squad | Units / Squad | Cost (Gold) | HP / Unit | Damage / Shot | Fire Cooldown | Range | Role |
| :--- | :---: | :---: | :---: | :---: | :---: | :---: | :--- |
| **Armored Car Squad** | 3 | 500 | 1,200 | 90–150 | 2.0s | Short (200) | Fast, affordable skirmisher for early defense and soaking pressure. |
| **Tank Squad** | 2 | 1,000 | 3,600 | 150–210 | 3.0s | Medium (290) | Heavy armored frontline bruiser with high durability and strong firepower. |
| **Artillery Barrage** | 1 | 2,500 | 1,000 | 350–550 | 5.0s | Full Map | Stationary long-range heavy cannon with high burst damage and low HP. |

### Wave Progression (5 Cycles)

- **Phase 1:** 1× Armored Car Squad *(3 enemy units)*
- **Phase 2:** 3× Armored Car Squads *(9 enemy units)*
- **Phase 3:** 2× Armored Car Squads + 1× Tank Squad *(8 enemy units)*
- **Phase 4:** 3× Armored Car Squads + 1× Tank Squad *(11 enemy units)*
- **Phase 5:** 2× Armored Car Squads + 2× Tank Squads + 1× Artillery Barrage *(11 enemy units)*

### Win & Lose Conditions

- **Win Condition:** Survive and eliminate all **5 enemy waves** to reach the **All Phase Completed** victory screen.
- **Lose Condition:** All deployed player units are destroyed during a wave (**Failed** screen). The player can click **Retry** to reset unit positions/health and restore their pre-wave Gold snapshot to re-attempt the current phase.

---

## How to Run

- **Engine & version used:** Unity `6000.0.75f1` (Unity 6 — 2D URP) / C#
- **Build location:** `/Build/Project Defender/Project-Defender.exe`

### Running the Windows Build
1. Navigate to `Build/Project Defender/` in this repository.
2. Keep `Project-Defender.exe` in the same folder as `Project-Defender_Data/`, `UnityPlayer.dll`, `MonoBleedingEdge/`, and `D3D12/`.
3. Double-click `Project-Defender.exe` to launch the game.
   - *Recommended display resolution:* **1920×1080 (16:9)** fullscreen (see Known Issues regarding Canvas scaling).

### Running from the Unity Editor
1. Open **Unity Hub** and add the project root folder using **Unity Editor `6000.0.75f1`**.
2. Open the main scene at `Assets/Scenes/SampleScene.unity`.
3. Set the Game view aspect ratio/resolution to **1920×1080** and press **Play**.

### Controls
- **Left Click (Locked Plot):** Open the Plot Purchase prompt to unlock a new deployment slot.
- **Left Click (Unlocked Plot):** Open the Troop Buy Menu to recruit a squad onto that plot.
- **Mouse Hover (Troop Cards):** Trigger the card stat preview animation.
- **Left Click (Deployed Squad):** Open the Sell Squad confirmation menu.
- **Start Wave / Next / Retry:** Advance through build and defense phases using the on-screen buttons.

### Third-Party Assets & Packages
- **Gameplay Code:** 100% custom C# (`Assets/Scripts/`). No third-party gameplay, AI, or FSM frameworks were used.
- **Packages:** Built-in Unity packages only (Universal RP 2D, uGUI / TextMeshPro, 2D Feature Set, Input System).
- **Visuals & Fonts:** 2D unit/environment sprites (`Assets/Sprites/`) and the open-source **Silkscreen** pixel font (`Assets/Fonts/`).

---

## Technical Decisions

### 1. Data-Driven Unit Architecture (`TroopsScriptableObject`)
All combat, movement, economy, and targeting parameters (`MinDamage`, `MaxDamage`, `attCooldown`, `attackRange`, `detectRange`, `loseRange`, `stopDistance`, `Health`, `Cost`, `Mspeed`, `bodyTurnSpeed`, `turretTurnSpeed`, `spriteAngleOffset`, `bulletSpeed`, and `prefabs`) are stored in `TroopsScriptableObject` assets (`Assets/Scripts/Resources/`).
- **Why:** Both player and enemy variants across all three unit archetypes share the exact same `AIPlayer` combat script while remaining independently tunable in the Inspector (for example, `Armored Car Enemy` deals slightly lower damage than the player's `Armored Car`, and `Artillery Barrage` achieves stationary long-range turret behavior purely through data: `Mspeed = 0`, `bodyTurnSpeed = 0`, and full-map `stopDistance`).

### 2. Custom Lightweight 3-State AI & Physics2D Steering (`AIPlayer`)
Rather than importing a pre-built FSM or navigation library, each combat unit runs a focused 3-state machine (`Idle`, `Chase`, `Attack`) split cleanly between decision logic in `Update()` and physics motion in `FixedUpdate()`:
- **Throttled Target Scanning:** Nearest-target acquisition (`Physics2D.OverlapCircleAll` filtered by `targetMask`) runs on a `0.2s` timer instead of every frame to avoid unnecessary physics queries.
- **Decoupled Hull & Turret Rotation:** The turret tracks targets continuously via `Quaternion.RotateTowards` and only fires once aligned within a `5°` cone (`Mathf.DeltaAngle < 5f`), while the chassis turns via `Rigidbody2D.MoveRotation` and only accelerates forward when facing within `30°` of the target. This gives vehicles believable turning arcs and prevents instant snap-shooting.
- **Boids-Style Ally Separation:** `Separation()` samples nearby friendly colliders (`allyMask`) within `separationRadius` and applies an inverse-distance repulsion vector (`away.normalized / d`) in both `Chase` and `Attack` states so multi-unit squads spread out naturally instead of stacking on top of one another.

### 3. Phase Lifecycle, Visual Wave Authoring & Anti-Exploit Retries (`GameplayHandler`, `ResetPosition`, `KillingReward`)
- **Pre-Authored Wave Containers:** Waves 1–5 are structured as inactive scene groups in `GameplayHandler.waveEnemies`, allowing enemy squad composition and starting formations to be arranged visually in the Scene view and activated sequentially per phase.
- **Cached Transform/Component Resets:** `ResetPosition` caches each unit's starting position, rotation, collider, turret pivot, and health slider in `Awake()`. Between phases or on retry, units reset cleanly in place without reloading the scene or reallocating every squad.
- **Retry Exploit Prevention:** When a wave begins, `GameplayHandler.StartWave()` snapshots `currentGold = playerManager.PlayerGold`. If the player loses and retries (`RestartPhase()`), Gold is restored to that pre-wave snapshot, and `KillingReward` guards payouts with an `isRewardClaimed` flag so players cannot farm infinite Gold by killing a few enemies and intentionally failing a wave.

### 4. Decoupled Squad Economy (`SquadBehaviour`)
When an individual vehicle dies, its `AIPlayer` component disables itself (`enabled = false`) and sets `troopsState = false`. To keep squad-level management clean, `SquadBehaviour` sits on the squad root prefab to inspect surviving squad members and calculate a fair sell refund:

```csharp
currentPrice = Mathf.RoundToInt((troopsScriptableObject.Cost * alive) / (2f * maxUnits));
```

This ensures selling a depleted squad returns Gold proportional to its remaining units rather than a flat refund.

### 5. Deliberate Scope Trade-Offs (What Was Intentionally Not Built)
To stay disciplined within the 5–7 day window and guarantee a playable 5-phase loop, several shortcuts were deliberately taken:
- **Canvas-Space Battlefield (`RectTransform` + `Physics2D`):** Battlefield plots, squads, and projectiles live inside the uGUI `Canvas` so plots, health `Slider`s, and click/hover interactions work out of the box without building a separate world-space raycast and health-bar projection layer.
- **No Projectile Object Pooling:** `BulletDamage` uses `Instantiate`/`Destroy` because unit counts per wave stay small (up to ~20–25 active units).
- **Polling Win/Loss Checks in `Update()`:** As noted in `GameplayHandler.cs`, `CheckStateTroops()` and `CheckStateEnemies()` were left in `Update()` rather than refactored into per-hit/on-death events to prioritize completing the full 5-wave loop first.
- **Single Gameplay Scene & No Audio/VFX:** Skipped a main menu, audio pipeline, and particle effects to focus engineering time on core build-to-defense system interactions.

---

## What I Would Do With More Time

If given an extra 2–3 days, I would prioritize the following improvements in order:

1. **Refactor to an Event-Driven Health & Combat Architecture**
   - Extract unit HP out of `UnityEngine.UI.Slider` into a dedicated `Health` component exposing `OnHealthChanged` and `OnDeath` C# events.
   - Remove per-frame `GetComponentsInChildren<AIPlayer>` scans from `GameplayHandler.Update()` and `KillingReward.Update()`, reacting directly to unit death events for win/loss checks and kill rewards.

2. **Separate World-Space Simulation from Screen-Space UI**
   - Move battlefield units, plots, and projectiles to World Space (`SpriteRenderer` + orthographic camera) and switch the HUD Canvas to `Scale With Screen Size (1920×1080)` so gameplay physics and UI layout work reliably across all screen resolutions and aspect ratios.

3. **Dynamic UI Binding, Complete Navigation Flow & Run Summary**
   - Populate Buy Menu stat cards dynamically from each unit's `TroopsScriptableObject` so UI stats never drift from actual balance data.
   - Wire up `Exit` (`Application.Quit()`), **Play Again** (scene reload), Main Menu, and Pause functionality.
   - Add a **Run Summary** screen on victory/defeat showing waves cleared, squads purchased/sold, units lost, and total Gold earned.

4. **Projectile Object Pooling & Combat Feedback (VFX / SFX)**
   - Pool `BulletDamage` instances to eliminate runtime GC allocations during heavy Phase 4–5 firefights.
   - Add turret recoil, muzzle flashes, impact sparks, unit destruction explosions, and audio cues (shots, hits, gold gain, phase transition) for stronger cause-and-effect readability.

5. **Deeper Tactical & Economic Mechanics**
   - Add a **Next Wave Preview** panel during the Build Phase so players can see incoming enemy types and deliberately counter-build (e.g., buying Tanks against Armored Cars or Artillery for late waves).
   - Introduce a second resource (such as **Supply/Power**) or **Squad Repair / Upgrade** actions between waves, plus drag-and-drop repositioning across unlocked plots.

---

## Known Issues

The following bugs and incomplete features are present in the current build:

**Exact-Gold Plot Purchase Fails (`Plot State.cs`):** `PlotState.BuyPlot()` checks `PlayerGold > PlotPrice` instead of `>=`, so having the exact Gold needed to unlock a plot (e.g., 500 Gold for a 500 Gold plot) incorrectly shows *"Gold not enough"*.
**Retry Phase Side Effects (`GameplayHandler.cs` & `KillingReward.cs`):** On `RestartPhase()`, `KillingReward.isRewardClaimed` is not reset to `false` (so enemies defeated during a failed attempt will not award Gold again when killed on the retry, even though Gold was rolled back to the pre-wave snapshot), and the active enemy wave GameObject remains visible on the field during the retry preparation window.
**Out-of-Sync Buy Menu Stat Cards:** The hover stat cards in `Buy Menu` display hardcoded scene text rather than reading from `TroopsScriptableObject` (for example, Armored Car shows `Damage: 15-25`, Tank shows `Cost: 1500 Gold`, and Artillery Barrage duplicates Tank's card text instead of showing its actual `Cost: 2500` and `Damage: 350-550`).
**Occupied Plots Can Still Be Clicked (`Plot State.cs` & `GameplayHandler.cs`):** Because `PlotState.ActiveState()` is disabled and `OnWaveDone()` re-enables all plot `Image` components, clicking an already-occupied plot can reopen the Troop Buy Menu and allow stacking another squad onto the same plot.
**Selling Squads Does Not Refresh Cached Lists (`SquadBehaviour.cs`):** `SaleSquad()` destroys the squad without calling `GameplayHandler.RefreshPlots()`. If a player sells all deployed squads, the `Start Wave` button remains visible and pressing it will not activate the enemy wave cleanly.
**Unwired End-Screen Exit / Replay Buttons:** The `Exit` buttons on `Success UI`, `Failed UI`, and `Completed Phase` currently have no `OnClick` listeners assigned, and clicking `Next` on `Completed Phase` does not restart the game (use `Alt + F4` to close the standalone `.exe`).
**Per-Frame Polling & Fixed `1920×1080` Layout:** `GameplayHandler.Update()` polls `CheckStateTroops()` and `CheckStateEnemies()` every frame (and `allTroopsOffTriggered` is set without gating subsequent frames). Additionally, the Canvas uses `Constant Pixel Size`, so resolutions lower than `1920×1080` may clip the battlefield or UI.
**No Audio or Particle VFX:** Sound effects, background music, and explosion/muzzle effects are not yet implemented.
