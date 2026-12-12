# Mutation Survivor 2.0 — Game Design Document

**Status:** Design blueprint. Items marked Pending or Proposed need design approval. This is a from-scratch reimagining; the original game is reference material only.

**Revision 2026-12-09:** the visual and technical direction changed from 2D to **2.5D** (stylized 3D world, fixed orthographic directly-overhead camera, gameplay on the XZ ground plane). **Gameplay scope, content targets and design pillars are unchanged.** Changes are marked in the text and listed in section 11.

## 1. Vision and pillars

A test subject fights mutated organisms inside a biological containment facility. The player manually navigates a fixed top-down arena while weapons acquire targets automatically; optional manual aiming provides added control. Experience, weapon choices, upgrades, mutations, and fusion shape each run.

Pillars: readable combat under pressure; meaningful build choices; escalating waves with four major boss milestones; satisfying biological mutation fantasy; clear presentation across Windows and Android, with Web feasibility evaluated early.

**Genre:** top-down roguelike arena survival shooter, presented in 2.5D. **Art (revised 2026-12-09):** stylized 3D characters, enemies, bosses, weapons, environments and effects, seen from a fixed overhead orthographic camera. *Superseded: hybrid pixel-art characters with modern 2D environments/effects.*

## 2. Campaign

The campaign contains 20 waves. Boss encounters occur at waves 5, 10, 15, and 20. Defeating the final boss is the intended victory condition. Enemy archetypes and elite variants escalate pressure. Experience and upgrade progression, combo and rewards, and run statistics support the campaign. Exact duration, wave completion rules, inter-wave flow, and spawn pacing are **Pending**.

## 3. Player and combat

Manual player movement is confirmed. Camera is fixed, orthographic and **directly overhead** (looking straight down; not isometric, not tilted, not rotating). Gameplay happens primarily on the **XZ ground plane** with **Y as the vertical axis**; all distances, ranges and radii are world units on that plane (1 unit = 1 metre, Proposed), and legacy pixel values are references only. Hybrid combat is confirmed: automatic target acquisition with optional manual aiming. Interim owner-selected combat defaults (Proposed, 2026-12-08; see TECHNICAL_DECISIONS P25 and P31) are placeholders for implementation, not design approval. Exact target priorities, aim override controls, movement feel, dash availability and behavior, damage order, and defensive-stat rules are **Pending**.

## 4. Content targets

These established concepts remain in scope; the list does not assert that Unity assets or behaviors exist yet.

### Weapons (12 concepts)

Pistol, SMG, Shotgun, Laser Gun, Rocket Launcher, Flamethrower, Cryo Gun, Tesla Coil, Boomerang, Plasma Cannon, Attack Drone, and Orbit Blade/Ricochet Disc. The final identity of the twelfth concept and exact behaviors are **Pending**. Weapon fusion is in scope; recipes and rules are **Pending**.

### Mutations (8 concepts)

Extra Arms, Toxic Blood, Dash Glands, Bone Blades, Hive Mind, Healing Factor, Mutated Legs, Iron Hide are legacy concepts. Dash Glands may conflict with any decision to make dash a baseline action; if so, redesign or replacement requires approval. Preserve the eight-concept target.

### Upgrades (17 concepts)

Legacy concepts: Sharp Senses, Quick Reflexes, Thick Skin/Dense Tissue, Swift Feet, Extra Arm, Toxic Coating, Explosive Rounds, Cryo Rounds, Arc Network, Cellular Regen, Critical Eye, Brutal Force, Vampiric Touch, XP Magnet, Plating, Rapid Learning, Mutation Serum. Names, categories, effect values, stack caps, and whether any become offer rules instead of upgrades are **Pending**. Preserve the target count and intended progression breadth.

### Power-ups (7 types)

Speed Boost, Damage Boost, Shield, Magnet Pulse, Bomb, Freeze pulse (legacy “Freeze All” concept), and Nuke. Exact effects and stacking are **Pending**.

### Enemies and bosses

Preserve enemy archetypes and elite enemies as a core content category. The legacy reference includes Blob, Bat, Brute, Spider, Demon, Skeleton, Exploder, Swarm, and an Elite concept; the final roster and behaviors are **Pending**. Four major boss encounters are required at the confirmed milestone waves. Distinct identities, attack patterns, phases, telegraphs, and rewards require design approval.

## 5. Progression and rewards

Experience pickups advance the player and offer upgrades. Weapon leveling/acquisition, mutation selection, rarity, combo, score, crates and other rewards, health/shield recovery, and persistent statistics are part of the design scope. Exact choice cadence, level curve, rarity tiers/weights, skip rules, and run summary fields are **Pending**.

## 6. Arena and presentation

The world is a biological containment facility. Potential legacy props include bio barrels, reward crates, containment pods, lab consoles, and acid pools; inclusion and interaction rules are **Proposed**. Visual design must distinguish threats, projectiles, pickups, and telegraphs. Because the camera looks straight down, models must read by top-down silhouette, colour-coded bases or rings, ground shadows and ground-plane telegraphs; depth is conveyed by lighting and shadows, not by camera angle. Unity Animator, Particle System, URP (Universal 3D Renderer) lighting and shadows, and Unity 3D Physics with planar constraints provide the technical foundation (see UNITY_BLUEPRINT.md). Art production approach and visual style details are **Pending** (VISUAL_DESIGN.md update).

## 7. Interface, audio, and meta systems

Required feature categories include main menu, HUD, upgrade choices, pause, boss presentation, victory/defeat, settings, achievements, persistent statistics, audio, and mobile controls. Exact screen layout, settings, achievement conditions, save fields, accessibility requirements, and audio style are **Pending**. Touch controls must accommodate safe areas and simultaneous movement/combat actions.

## 8. Platform scope

Windows and Android are primary platforms. Web is an additional target subject to compatibility and performance testing. Cross-platform behavior is not assumed identical. The 3D presentation raises rendering, memory and animation cost, especially on Android and Web; an M2 3D visual and performance feasibility prototype precedes content scale (see CHAT_PROGRESS.md roadmap and MIGRATION_PLAN_2.5D.md). Initial performance goals (approved 2026-12-09, goals to validate rather than guarantees): Windows 60 FPS, Android stable 30 FPS as the minimum, Web 30 FPS. Orientation, aspect ratio, reference Android devices, minimum hardware, memory budgets and Web runtime/browser targets remain **Pending** or **Unresolved**; no fixed triangle, draw-call or memory budgets are set before profiling representative builds.

## 9. Delivery sequence

Use a vertical slice to validate the Unity foundation, input, rendering, combat loop, one progression path, representative enemy behavior, and boss encounter before broad production. The slice is a sequencing milestone: it does not replace the 20-wave campaign or the content targets above. Acceptance criteria and slice contents require planning approval.

## 10. Out of scope unless later approved

The legacy documentation proposed multiplayer, cloud accounts, controller support, portrait-specific UI, and importing old saves as out of scope. These are not current commitments; revisit only through an explicit scope decision. Do not infer an endless mode or web-first product from legacy documentation.

## 11. Change log

- **2026-12-09:** art direction changed from hybrid pixel-art/2D to stylized 3D (2.5D, overhead orthographic camera, XZ ground plane). Sections 1, 3, 6 and 8 updated. Direction approved by the owner the same day (decisions P17 to P37). Performance goals added to section 8. No change to campaign, content counts, bosses, weapons, mutations, upgrades, power-ups, fusion, enemies, progression, hybrid targeting or manual movement.
