# Borrowed Identity

A **2D action-platformer** built in **Unity (URP)** featuring multi-level progression, UI Toolkit menus and HUD, ScriptableObject-driven items and weapons, three distinct enemy archetypes, and a multi-pattern boss fight.

> **Portfolio Note (Frozen Snapshot):** This repository is intentionally kept untouched as it was at final submission (high school final project). The bulk of the game—combat, enemies, boss encounter, save system, UI, and level flow—was built solo under a tight deadline. I'm keeping the code as-is so I can look back on it later and track how my engineering instincts evolve.

---

## Gameplay Highlights

* **Multi-Level Progression:** Six playable levels plus a dedicated boss arena (`BossLevel`) and main menu, with randomized level-order generation and door-based transitions.
* **Fluid 2D Movement:** Coyote time, double jump, directional dash with trail/invulnerability frames, variable fall gravity, and drop-through two-way platforms.
* **Weapons & Items:** Equip two weapons at a time with slot switching, melee/ranged combat hooks, loot chests, breakable environment objects, and stat-boosting items (health, damage, defense).
* **Enemies & Boss Fight:**
  * **Grunt:** Ground patrolling, platform-aware player pursuit, melee attacks, and hurt/stun reactions.
  * **Mage:** Ranged enemy firing homing projectiles (`Projectile1`).
  * **Tank:** Heavy melee enemy with a dash attack.
  * **Boss (`Boss_1`):** Arena boss that paces between attack windows and fires telegraphed laser patterns across single, adjacent, or opposite sides of the arena with randomized safe gaps.
* **UI Toolkit Interface:** Custom-styled menus (Main Menu, Pause, Inventory, Settings) with resolution, fullscreen, V-Sync, and AudioMixer volume controls persisted via `PlayerPrefs`.

---

## Architecture & Technical Choices

The codebase is organized into **Assembly Definitions (`.asmdef`)** around a shared `Core` layer:

* `Scripts/Core/` — Interfaces (`IDamageable`, `IHealable`), base classes (`WeaponBase`, `ProjectileBase`), `SFXManager`, `PlayerDeathEvent` (ScriptableObject event channel), `SaveSystem` + AES `EncryptionTool`, and ScriptableObject databases (`ItemsDataBase`, `WeaponDatabase`, `LevelDatabase`, `PlayerDataSO`).
* `Scripts/Player/` — `PlayerMovement`, `PlayerData`, `CombatModule`, `CameraFollow` (with per-area axis locking), chests, doors, weapon/item pickups.
* `Scripts/NPCs/Enemys/` — `EnemyBase`, `Grunt`, `Mage`, `Tank`, `PlatformCollider`, `IMovementModule`, and `Boss_1` / `Beam`.
* `Scripts/Environment/` — `BreakableObjects`, `DamageArea`, `Vines`.
* `Scripts/UI/` — `MainMenuUIController` and `UIController` (UI Toolkit `.uxml`/`.uss` driven).

### Why It's Built This Way
* **Decoupling:** Gameplay modules communicate through `Core` interfaces (`IDamageable`, `IHealable`) and ScriptableObject events (`PlayerDeathEvent`) so enemies, player combat, and environment hazards don't need direct references to each other's concrete classes.
* **Data-Driven Content:** Weapons, items, and level order are stored in ScriptableObject databases, making it quick to add new content during crunch without hardcoding IDs everywhere.
* **Atomic Save Writes:** `SaveSystem` writes encrypted JSON to a temp file before replacing the main save file to reduce the risk of corrupted saves.

---

## Known Rough Edges & What I'd Refactor Today

Since this repo is preserved, a few known rough edges remain in the code:

* **Boss & Enemy Polish:** `Boss_1.BeforeDeath()` accidentally applies damage to the player; `Tank.DashCooldown()` needs `StartCoroutine(...)` and `Tank.DashingHitbox()` multiplies position by direction instead of adding an offset.
* **Error Handling & Guards:** Several `try/catch` blocks swallow exceptions in trigger/UI lookups, `DamageArea` can mutate a list during `foreach`, and `PlayerData.ChangeLevel` / `Update` could use extra bounds/null guards.
* **Duplication & Stubs:** `Grunt`, `Mage`, and `Tank` share duplicated state/grounding logic that could be unified under `IMovementModule`, and UI controllers duplicate audio/resolution settings logic. A few scratch/placeholder scripts (`tempScript.cs`, `Test.cs`, `EventManager.cs`, `PlayerAttack.cs`) are also left over from rapid prototyping.
* **Repo Assets:** Unused third-party sprites/audio and scratch scenes exist alongside the active levels.

---

## Controls

* **Move:** `A` / `D`
* **Jump / Double Jump:** `Space`
* **Drop Through Platform:** `S` + `Space`
* **Dash:** `Shift`
* **Attack:** `Left Click`
* **Switch Weapon:** `1` / `2`
* **Interact / Open Chest / Pick Up:** `E`
* **Inventory / Pause:** `Tab` / `Esc`
* **Longer diagonal dashes** `(At first it was a bug but I decided to keep it as a feature.)`

---

## Getting Started

1. Clone the repository and open the root folder in **Unity** (URP 2D project).
2. Open `Assets/Scenes/MainMenu.unity` (or `Level1.unity` / `BossLevel.unity` directly).
3. Press **Play** in the Editor.

---

## Third-Party Assets

* *Hero Knight - Pixel Art*
* *Tiny Swords (Free Pack)*
* *Cave Platformer Tileset*
* *Animated Chests* & *Mecha-stone Golem*
* Audio tracks and SFX under `Assets/Sounds/`

---

## Author

**Luka Kovačević** — Unity / C# Developer