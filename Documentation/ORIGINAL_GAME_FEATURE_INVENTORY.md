# Original Game Feature Inventory

> **Legacy reference only.** This inventory describes the former implementation, not the Unity rebuild. Its counts and source paths are evidence about the old project; consult GDD.md for retained design scope and UNITY_BLUEPRINT.md for the new technical direction.

Audit basis: source code in the workspace root as inspected on 2026-12-06. README and project docs were used as leads, not as proof. References below point to the original project (`../../src/...` from this file). A feature is **fully implemented** when its playable behavior and player-facing presentation exist; **partially implemented** when a meaningful part exists but has a material gap/bug; **data-only** when definitions exist without a usable runtime path; **undocumented** when source implements it but the original documentation does not explain it. Statuses describe the current source, not whether it has been tested or balanced.

## Run loop, player, and progression

| Feature | Status | Source evidence and observed behavior |
|---|---|---|
| Arena survival run; menu, play, level-up, pause, game over, victory phases | Fully implemented | `../../src/game/types.ts` (`GamePhase`); `../../src/game/engine.ts` (start, pause, level-up, loop); `../../src/game/renderer.ts` (menu/end screens); `../../src/app/page.tsx` (menus and overlays). |
| 800×500 viewport over 3200×3200 arena; camera follows player and clamps at bounds | Fully implemented | `types.ts` dimensions; `engine.ts` render camera; `renderer.ts` arena and camera transforms. |
| Player initial health, movement, collision damage, invulnerability, death delay | Fully implemented | `../../src/game/systems.ts` `createPlayer`, `updatePlayer`, `updateGame`; player state in `types.ts`. |
| Keyboard movement: WASD / arrow keys; normalized diagonal motion | Fully implemented | `engine.ts` key tracking; `systems.ts` `updatePlayer`. |
| Mouse drag and touch drag analog movement; virtual joystick | Fully implemented | `../../src/game/useGame.ts` input handlers; `../../src/app/page.tsx` canvas and `VirtualJoystick`; `engine.ts` `setJoystickInput`. |
| Mouse position manual aim and automatic nearest-enemy aim | Fully implemented | `useGame.ts` canvas mouse handlers; `systems.ts` `autoShoot` and facing/target logic. Manual aim is desktop-oriented; touch uses auto aim. |
| Dash | Partially implemented | `systems.ts` supports Space, Shift and `dash_trigger`, dash displacement/invulnerability/contact damage. Dash works without the `dash` mutation; the mutation reduces cooldown. `types.ts`/`data.ts` describe it as mutation-granted, so the actual baseline-versus-mutation distinction is unclear. |
| Weapon cycling: number keys, mouse wheel, mobile button | Fully implemented | `engine.ts` `handleKeyDown`/`cycleWeapon`; `page.tsx` wheel and weapon button. Firing is automatic; active weapon selection exists. |
| Pause/resume: Escape and UI control; skip level-up with Escape/button | Fully implemented | `engine.ts` key and phase handlers; `page.tsx` pause/skip controls. |
| XP orbs, XP threshold, leveling, three upgrade cards | Fully implemented | `systems.ts` orb collection and level-up; `data.ts` `getXpToNext`; `engine.ts` choice application; `page.tsx` cards. A single update can consume only one threshold before pausing. |
| Wave progression and escalating enemy counts/stats | Partially implemented | `data.ts` `generateWave`, `getDifficultyMultiplier`; `systems.ts` `updateWaveSystem`. Boss waves every fifth wave and mini-boss waves every third non-boss wave. Victory is checked after wave 20, but the generator/scaling is not bounded at 20; the intended “20 waves” design and later-wave behavior are not fully specified. |
| Spawn pacing and enemy-at-arena-edge spawning | Fully implemented | `systems.ts` `updateWaveSystem`, `spawnEnemyAtEdge`; `data.ts` weighted pool and first-wave unlocks. |
| Score, kills, combo multiplier/streak, high score | Fully implemented | `systems.ts` kill handling and score/combo updates; `engine.ts`/`renderer.ts` high score; `page.tsx` HUD/results. |
| Persistent run stats (runs, kills, wins, bests, playtime, mutation count) | Partially implemented | `types.ts` `RunStats`; `engine.ts` load/save at run end; `useGame.ts` loads for UI. `totalWeaponsEvolved` exists but is never incremented; storage is browser localStorage only. |

## Weapons and weapon progression

All twelve definitions are in `../../src/game/data.ts` (`WEAPONS`); firing, targeting, projectile motion, and collision are in `../../src/game/systems.ts` (`autoShoot`, `updateBullets`, `updateGame`). Each is offered from a wave-gated rarity pool. Weapon levels increase damage/fire rate/projectiles in firing logic. The type/definition catalog itself does not prove every parameter behaves as described.

| Weapon | Status | Implemented behavior / caveat |
|---|---|---|
| Pistol | Fully implemented | Straight, single projectile. |
| SMG | Fully implemented | High-rate single projectile with spread. |
| Shotgun | Fully implemented | Multi-pellet spread. |
| Laser Gun | Fully implemented | Fast piercing projectile. |
| Rocket Launcher | Fully implemented | Explosive projectile hits and splash damage; radius is selected by the effect path. |
| Flamethrower | Fully implemented | Repeated short-range fire projectiles; fire effect applies status and particles. |
| Cryo Gun | Fully implemented | Ice projectiles freeze/slow enemies through status handling. |
| Tesla Coil | Fully implemented | Chain-lightning effect jumps to nearby enemies. |
| Attack Drone | Partially implemented | Weapon fires automatically from player targeting; does not appear to instantiate a separately moving drone entity. Separate “Hive Mind” mutation fires its own bullets. |
| Orbit Blade | Partially implemented | Weapon definition fires projectile behavior; separate Bone Blades mutation does actual rotating orbit contact damage. Similar names mask distinct implementations. |
| Boomerang | Fully implemented | Projectile reverses direction after half its lifetime. |
| Plasma Cannon | Partially implemented | High damage, piercing, and chain-lightning behavior are wired; `aoe` metadata is unused, so advertised blast behavior is absent. |
| Weapon level-ups | Fully implemented | Generated choices for owned weapons and applied by incrementing level; firing scales stats. |
| Weapon slots | Fully implemented | Base one slot; Extra Arms mutation and slot upgrade increase capacity. |
| Weapon evolution/fusion (five recipes) | Partially implemented | `data.ts` recipe list; `systems.ts` detects recipes and presents an evolve choice; `applyUpgradeChoice` removes ingredients and adds result. No dedicated fusion screen/animation; recipes are offered through level-up and choice conditions are brittle. Same-weapon recipe filtering removes every matching instance, not one; `totalWeaponsEvolved` is not updated. UI classifies the evolve card (`page.tsx`). This contradicts older README/AI_CONTEXT claims that fusion is data-only/no logic. |
| Weapon metadata (`isContinuous`, `aoe`, `evolvedFrom`) | Data-only | Optional fields exist in `types.ts`; current weapon definitions do not use continuous/evolution-source metadata, and `aoe` is not read by weapon combat. `evolvedLevel` is read with a fallback, but recipes carry the actual evolution rules. |

## Mutations

The eight mutations are in `data.ts` (`ALL_MUTATIONS`); selection is a 15% level-up offer after level 3 in `systems.ts`; application is in `applyUpgradeChoice`. Most `apply` functions are intentionally empty because `updateGame`/`updatePlayer` checks the owned mutation each frame.

| Mutation | Status | Source-verified effect / caveat |
|---|---|---|
| Extra Arms | Fully implemented | Adds two weapon slots. |
| Toxic Blood | Fully implemented | Periodic nearby damage and poison status. |
| Dash Glands | Partially implemented | Dash exists without it; having mutation reduces dash cooldown. Tooltip implies it grants the ability. |
| Bone Blades / orbiting_blades | Fully implemented | Three rotating blade collision points deal contact damage. |
| Hive Mind / drone_companion | Fully implemented | Fires periodic projectile at nearest enemy. |
| Healing Factor / regeneration | Fully implemented | Regenerates 3 HP/s. |
| Mutated Legs / speed_boost | Fully implemented | 30% movement-speed multiplier. |
| Iron Hide / thick_skin | Fully implemented | +50 max/current HP and 15% damage reduction. |

## Upgrades and rarity

The 17 selectable regular upgrade definitions are in `data.ts` (`ALL_UPGRADES`); caps are enforced in `systems.ts` choice generation. Many definition `apply` callbacks are empty, while effects are implemented by counting selected IDs in gameplay code. `brutal_force` is duplicated in the `UpgradeId` union in `types.ts`.

| Upgrade | Status | Intended/runtime effect |
|---|---|---|
| Sharp Senses (`damage_up`) | Fully implemented | +15% damage per stack, cap 5. |
| Quick Reflexes (`fire_rate_up`) | Fully implemented | +12% fire rate per stack, cap 5. |
| Thick Skin (`max_hp_up`) | Fully implemented | +20 max and current HP per stack, cap 5. Name collides with Iron Hide mutation. |
| Swift Feet (`speed_up`) | Fully implemented | +10% speed per stack, cap 4. |
| Extra Arm (`weapon_slot`) | Fully implemented | Slot increase when applied as the slot upgrade; dynamic weapon offer also reuses this ID. Cap 2. |
| Toxic Coating (`poison_bullets`) | Fully implemented | Normal bullets gain poison. |
| Explosive Rounds (`explosive_shots`) | Fully implemented | Normal bullet hits produce splash damage. |
| Cryo Rounds (`ice_bullets`) | Fully implemented | Normal bullets apply ice/freeze behavior. |
| Arc Network (`chain_lightning`) | Fully implemented | Bullet hits chain to nearby enemies. |
| Cellular Regen (`regen_up`) | Fully implemented | +1 HP/s per stack, cap 3. |
| Critical Eye (`crit_chance`) | Fully implemented | Critical-hit chance increase, cap 5. |
| Brutal Force (`brutal_force`) | Fully implemented | Critical damage increase, cap 3. |
| Vampiric Touch (`life_steal`) | Fully implemented | Heal fraction of damage dealt, cap 2. |
| XP Magnet (`magnet_range`) | Fully implemented | Expands orb attraction/pickup range, cap 3. |
| Plating (`armor`) | Fully implemented | 10% damage reduction per stack; combined reduction capped at 70%, cap 4. |
| Rapid Learning (`xp_boost`) | Fully implemented | +15% XP per stack, cap 3. |
| Mutation Serum (`mutation_random`) | Partially implemented | Dynamic mutation-choice carrier; no direct `apply` behavior. May be offered randomly only after level 3 and only with unowned mutations. |
| Five rarity tiers | Fully implemented | Common/uncommon/rare/epic/legendary; rarity influences availability by wave for weapons and weighted choices for upgrades. |

## Power-ups

Seven power-ups are defined in `data.ts` and applied on pickup in `systems.ts` `updatePowerUps`; enemies can drop them and crates may also create drops.

| Power-up | Status | Effect |
|---|---|---|
| Speed Boost | Fully implemented | Temporary +50% speed (5 seconds). |
| Damage Boost | Fully implemented | Temporary damage multiplier (5 seconds). |
| Shield | Fully implemented | Adds 30 shield points to absorb damage. |
| Magnet Pulse | Fully implemented | Temporarily increases XP attraction range (3 seconds). |
| Bomb | Fully implemented | 50 damage to enemies within 200 px of player. |
| Freeze All | Partially implemented | Freezes enemies within 400 px for 4 seconds; name implies global range. |
| Nuke | Fully implemented | 100 damage to all active enemies regardless of distance. |

## Enemies, bosses, and encounters

Stats, colors, spawn weights, and unlock waves are in `data.ts` (`ENEMY_CONFIGS`); movement and attacks are in `systems.ts` `updateEnemies`; draw routines are in `renderer.ts`.

| Enemy | Status | Behavior observed |
|---|---|---|
| Blob | Fully implemented | Basic chase/contact damage. |
| Bat | Fully implemented | Fast chase with sinusoidal lateral movement. |
| Brute | Fully implemented | Slow, high-health/high-damage chaser; increased power-up drop chance. |
| Elite | Partially implemented | Configured as stronger later enemy and rendered; no distinct AI branch found beyond basic chase/contact. |
| Spider | Fully implemented | Chase with randomized jitter. |
| Demon | Partially implemented | Ranged fireball behavior and poison-trail particles; conditional chase/charge branch appears internally inconsistent (`if distance < 200` then `else if distance < 150` is unreachable). |
| Skeleton | Fully implemented | Keeps distance and fires ranged arrows. |
| Exploder | Fully implemented | Fast rushes when close and explodes on death, damaging nearby player/enemies. `exploding` state field is not the mechanism used. |
| Swarm | Fully implemented | Very fast, low-health jittering chaser. |
| Swarm pack frenzy on a nearby swarm death | Undocumented | `systems.ts` `killEnemy` boosts nearby swarm speed; the source gameplay guide describes swarm movement but not this death-triggered group effect. The timer field is present, but the speed reset behavior is unclear. |
| Boss (generic) | Partially implemented | Appears every 5th wave; high health, named per wave, enrages under half HP with temporary timer but speed/damage multipliers are applied to base stats; no distinct boss attack pattern or five unique boss entities found. |
| Mini-boss Ogre | Fully implemented | Charge and area slam/shockwave. |
| Mini-boss Witch | Fully implemented | Kites/strafe movement and triple ranged poison shot. |
| Mini-boss Golem | Fully implemented | Distance management and three-rock barrage. |
| Boss and mini-boss names | Partially implemented | Name arrays exist in `data.ts`; runtime name/announcement is surfaced. Distinct named final-boss roster is not supported by distinct boss data/AI. |
| Weighted spawn unlocks and difficulty scaling | Fully implemented | Enemy `firstWave`, weights, and per-wave multiplier are used. Randomness is unseeded. |

## World, combat feedback, and achievements

| Feature | Status | Evidence and behavior |
|---|---|---|
| Five lab props (bio barrel, bio crate, containment pod, console, acid pool) | Partially implemented | Types in `types.ts`, generation/interaction in `systems.ts`, rendering in `renderer.ts`. Barrels chain explode, crates drop XP/reward, acid pools poison/slow enemies, pods/consoles are solid scenery. Architecture/rendering docs cover some behavior, while headline feature lists omit it. |
| Bullet and enemy collision; knockback; poison/ice/explosion/chain/fire effects | Fully implemented | `systems.ts` collision/update paths. Collision is nested entity iteration. |
| XP and health orbs | Fully implemented | XP drops from kills/crates; special health orb path heals 15 HP. |
| Particles, damage numbers, screen shake, hit flashes, floating text | Fully implemented | `systems.ts` particle factories/effects; `renderer.ts` draw pipeline. |
| 10 achievements (bronze/silver/gold) | Partially implemented | Definitions/conditions in `data.ts`; periodic checks, localStorage persistence and toasts in `engine.ts`; gallery in `page.tsx`. “Untouchable” compares max HP minus current HP, not actual cumulative damage received, so extra max-HP gains distort the condition. |
| Procedural audio, 17 sound types | Fully implemented | `../../src/game/audio.ts`; Web Audio synthesis. Volume/mute controls in `page.tsx`; audio is initialized on run start. |
| High score and unlocked achievement persistence | Fully implemented | `engine.ts`, `systems.ts`, `page.tsx`; localStorage keys. No account/cloud sync. Lifetime run statistics are separately classified above. |

## UI, controls, and platform surface

| Surface | Status | Evidence |
|---|---|---|
| Main menu, instructions/control hints, start/restart | Fully implemented | `../../src/app/page.tsx`, `../../src/game/renderer.ts`. |
| HUD: health, XP, level, wave, enemies remaining, kills, score, combo, weapons, mutations, shield, power-up timers | Fully implemented | `page.tsx` and `renderer.ts`; engine exposes a UI snapshot. |
| Level-up selection and skip; upgrade cards show rarity/evolution labels | Fully implemented | `page.tsx`; `engine.ts`; `systems.ts`. |
| Pause, game-over, victory screens and run summaries | Fully implemented | `page.tsx`, `renderer.ts`, `engine.ts`. |
| Achievement gallery/toasts | Fully implemented | `page.tsx`, `engine.ts`. |
| Settings: volume, screen shake, FPS; touch-control visibility | Partially implemented | `page.tsx` and `useGame.ts`; values apply during the current mount/session but are not persisted. |
| Responsive/mobile UI and virtual buttons | Partially implemented | UI/input code exists in `page.tsx` and `useGame.ts`; target-device behavior is unverified. `TODO.md` leaves Capacitor sync/build/run unchecked. |
| Web export/deployment and Android APK | Partially implemented | `next.config.ts` selects static export; `capacitor.config.ts` points to `out`; Android scaffold exists. No verified APK/device result; `package.json` `start` expects standalone output, inconsistent with static export. |

## Material README/documentation mismatches

- README calls weapon fusion data-only; current source contains offer detection, UI card, and recipe application. It remains incomplete/fragile, but is not data-only.
- `AI_CONTEXT.md` also says there is no fusion logic/UI; this is stale against `systems.ts` and `page.tsx`.
- `docs/TECHNICAL_DEBT.md` and roadmap still describe implementing fusion from scratch; those entries are stale too.
- `README.md` claims 20-wave victory and five named bosses; source has a generic boss every five waves and a wave-20 victory transition, not five distinct bosses.
- Most features have no tests. “Fully implemented” here means source paths exist and are wired, not that behavior is verified under play or balanced.
