# Gameplay Systems Blueprint

**Status (revised 2026-12-09 for 2.5D):** System ownership and principles are proposed technical guidance. Spatial rules below assume the XZ ground plane (see the 2.5D conventions section at the end). Exact formulas and timing remain pending balance/design approval.

## Run lifecycle and orchestration

The run owner creates and disposes all transient state, timers, entity identifiers, wave scheduling, and random streams. States include menu, active run, paused, level-up choice, victory, defeat, and results as applicable. Exact transition timing is pending. Restart starts a clean run. Pause and level-up overlays must freeze gameplay consistently, including timers and physics.

## Movement, aim, and combat

Player movement is manual. Normalize diagonal input and define acceleration, collision, dash, knockback, and invulnerability rules in the balance spec. Combat acquires targets automatically by default and supports optional manual aim. Target eligibility, tie-breaking, aim override duration, and touch behavior are pending decisions.

All damage passes through a single resolver that applies the approved order for invulnerability, mitigation, shield, health, death, and feedback. Armor stacking/caps, shield overflow, damage-over-time interaction, and post-hit invulnerability require explicit rules before implementation. Projectiles and attacks use authored definitions; collision callbacks request damage rather than duplicating damage logic.

## Weapons, upgrades, mutations, fusion

Weapon, upgrade, mutation, and fusion concepts are distinct content types even when a level-up screen presents them together. Maintain 12 weapon concepts, 8 mutation concepts, and 17 upgrade concepts; consult GDD and BALANCE for the ledger. Effects should be explicit, inspectable handlers with authored parameters rather than opaque string checks. Define duplicate/stack caps and unavailable-choice fallback rules.

Fusion remains in scope. Recipe list, prerequisite rules, whether ingredients are consumed, duplicate handling, evolved weapon behavior, and reward presentation are pending design approval. No legacy fusion bug or assumption is inherited as a specification.

## Enemies, elites, bosses, waves

Enemy definitions author health, movement, attack, threat role, drops, and wave availability. Distinct archetypes need readable behaviors and counterplay. Elite status must visibly communicate additional threat and have defined mechanical differences. Wave director schedules 20 waves and boss encounters at 5/10/15/20; exact timer versus clear conditions, spawn budgets, scaling, and boss-wave behavior remain pending. Bosses are four major encounters, not presumed to be generic reskins; each needs distinct phases, telegraphs, defeat state, and reward definition.

## Progression, rewards, and power-ups

Experience pickups advance level and trigger upgrade choices. Define XP curve, overflow/multiple-level behavior, choice composition, rarity, rerolls/skips, and pause semantics before finalizing. Combo and score rules, crate rewards, power-up drop weights, duration, stacking, and pickup radius are also pending. Preserve seven power-up types from the feature catalog; exact effect details are tunable and must be shown honestly to players.

## World interactions and feedback

The containment facility supports arena props/hazards as defined by the content spec. Legacy concepts include bio barrels, reward crates, pods, consoles, and acid pools; their final inclusion and mechanics require design confirmation. Feedback includes health/XP, hit response, damage/status cues, boss telegraphs, pickup clarity, and restrained screen shake. Visual/audio effects may not obscure threat information.

## UI, profile, and audio

Required surfaces include menus, HUD, level-up choices, pause, boss presentation, victory/defeat/results, settings, achievements, and persistent statistics. Mobile controls are required. Audio includes music and effects with volume controls and lifecycle handling. Exact persistence fields, achievement conditions, accessibility controls, and screen layouts remain to be specified.

## Minimum rule-test matrix

Unity Test Framework coverage should include movement normalization; collision and damage order; dash boundaries; weapon target acquisition; projectile hit and status application; upgrade caps/stacking; mutation effects; fusion recipe eligibility and ingredient accounting; XP thresholds and overflow; wave bounds and boss cadence; deterministic seeded choices/spawns; pickups and rewards; pause/resume; defeat/victory/restart; persistence version validation. This is a future acceptance plan, not a claim that tests have been written.

## 2.5D planar conventions (2026-12-09)

- Gameplay space is the XZ plane; Y is vertical and presentation-only initially (approved 2026-12-09); gameplay does not depend on vertical movement, and any future vertical gameplay such as flying enemies or height-blocked projectiles needs a new decision. Distances, ranges, radii, knockback and area effects are planar.
- Actors use gravity-disabled, planar-constrained 3D physics (kinematic movement preferred for controlled actors where appropriate) and run in `FixedUpdate`; enemies primarily use steering and separation instead of physical collision resolution between every enemy. Collision callbacks request damage; the single resolver applies it.
- Target acquisition uses non-allocating physics queries or an enemy registry at a retarget interval, with planar distance. Projectiles are pooled and use swept sphere casts. Area effects (explosions, chain lightning, bomb, freeze pulse) use planar radius checks.
- Telegraphs for enemies and bosses are ground-plane shapes so they remain readable from the overhead camera.
- Test matrix additions: planar conversion, actors stay at Y = 0 after collisions and dash, Physics (3D) layer matrix self-check, planar versus 3D distance for targeting and area effects.
