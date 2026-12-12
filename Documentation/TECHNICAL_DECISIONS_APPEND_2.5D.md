# TECHNICAL_DECISIONS.md: entries to append (2.5D migration, 2026-12-09)

**How to use:** `TECHNICAL_DECISIONS.md` was not available during the migration. Append everything below, unchanged, to the owner's file, then delete this helper file. Numbering continues after P16 (Chat 2). If the owner's file already uses P17 or higher, renumber and update the references in UNITY_BLUEPRINT.md and CHAT_PROGRESS.md. Status: *Approved* = decided by the owner on 2026-12-09. *Proposed* = recommended, not yet approved. *Unresolved* = deliberately open. Nothing here is implemented, compiled or tested.

**Supersession note:** any earlier entry that selects the URP 2D Renderer, Unity 2D Physics, sprites, 2D Animation, 2D lights, hybrid pixel-art characters, or an Android 60 fps target is superseded for the target by P17 and P32. The exact earlier entry ids (T-series) should be marked "Superseded" by the owner. The existing source remains 2D until migrated.

## P17. Direction change from 2D to a stylized 2.5D architecture (Approved)
Unity 6.3 LTS, C#, URP Universal Renderer, stylized 3D world (characters, enemies, bosses, weapons, environments, effects), fixed orthographic directly-overhead camera, gameplay on the XZ plane, Unity 3D Physics with planar constraints, Input System, ScriptableObjects. Gameplay scope, manual movement and hybrid targeting are unchanged. **Consequences:** existing 2D rendering, physics and art assumptions are obsolete in the target; the Chat 1 and Chat 2 source is unmigrated; art pipeline and performance cost rise (MIGRATION_RISKS.md).

## P18. Coordinate system, scale and the role of Y (Approved)
X = screen right, Z = screen up, Y = vertical; ground plane at Y = 0; 1 Unity unit = 1 metre. **Y is presentation-only initially:** gameplay does not depend on vertical movement; any vertical gameplay needs a new decision. A 2D point `(x, y)` maps to `(x, 0, y)`. Legacy pixel values are not converted.

## P19. Camera (Approved; clip planes Proposed; Orthographic Size Unresolved)
Fixed orthographic camera at `(0, 20, 0)`, rotation `(90, 0, 0)`, looking straight down. No following, tilting, yaw or rotation (shake is an XZ position offset only). **Orthographic Size must remain configurable and is calibrated through the M2 visual prototype; the final value is unresolved.** `CameraFit` reference-area logic is kept as the mechanism (20 x 11.25 is a Chat 1 starting value, Proposed). Clip planes near 0.3 / far 60 are Proposed placeholders.

## P20. Renderer and quality configurations (Approved; asset names Proposed)
URP Universal Renderer, **Forward** rendering initially (Forward+ later evaluation). PC, Android and Web quality configurations, each a URP pipeline asset plus renderer asset mapped to a Quality level. Proposed names: `UniversalRP3D_PC`, `UniversalRP3D_Android`, `UniversalRP3D_Web`. Per-configuration values come from profiling.

## P21. Lighting and shadows (Proposed)
One angled main directional light with shadows (single cascade), few additional lights without shadows on Android and Web, minimal optional post-processing, no SSAO, no depth or opaque texture by default. Baked versus real-time arena lighting is Pending.

## P22. 3D physics only, planar actors (Approved; layer matrix Proposed)
Unity 3D Physics only; 2D and 3D physics are never mixed. Actors have gravity disabled and are planar-constrained (Y position and rotation) so they stay at Y = 0. **Kinematic movement is preferred for controlled actors where appropriate**; the exact mover (kinematic with swept collision, or constrained dynamic with velocity) is chosen, justified and tested in M1 (dash must stop at walls, no tunnelling, no Y drift). Layers 6 to 12 and the earlier Proposed collision matrix carry over to the Physics (3D) matrix, set via the physics API with a self-check test. Default fixed timestep 0.02 s until profiled.

## P23. Planar rule representation (Approved)
Pure-C# gameplay rules use `Vector2` where `x` is world X and `y` is world Z. A static, side-effect-free `GroundPlane` helper converts between gameplay coordinates and Unity world coordinates and intersects pointer rays with `Y = 0`. Adapters convert; rules never touch `Vector3`. **Risk:** x/y versus X/Z confusion; mitigated by the `Planar` suffix and helpers.

## P24. Queries and projectiles (Approved)
Non-allocating physics queries (preallocated buffers, layer masks, planar distance filtering) for targeting and suitable combat detection. Fast projectiles are pooled, moved in `FixedUpdate` and use **swept sphere casts**; hits enqueue damage requests and the single resolver applies damage. Details validated in M2.

## P25. Auto-targeting (owner-selected Chat 3 defaults, Proposed)
Nearest living enemy within weapon range by planar distance, ties by lowest instance id, keep the current target until it dies or leaves range, retarget interval 0.15 s (placeholder), no line of sight. The weapon fires at the auto-target only if one exists; manual aim fires along the aim direction even with no target; touch right stick aims and fires while held. Reconfirm values in metres after M1.

## P26. Enemy movement (Approved; NavMesh Proposed)
Enemies primarily use steering and separation rather than expensive physical collision resolution between every enemy; the Enemy x Enemy layer pair is expected to be disabled and M1 records the result. No NavMesh by default (the AI Navigation package would need its own entry). Final enemy counts are **Unresolved**.

## P27. Actor prefab structure and animation (Approved)
Physics `Root` (body, collider, adapter, definition and runtime state references) plus a separate `Visual` child (model, Animator, presentation-only rotation and height) plus anchors. **No root motion initially.** Animation never applies gameplay damage; gameplay timing is data and logic driven.

## P28. VFX (Approved)
Avoid VFX Graph initially; use the Unity Particle System and suitable lightweight effects with URP particle shaders, pooled. Hit-stop and other time-scale effects only through `TimeScaleController` (design Pending).

## P29. Obsolete 2D assets (Proposed)
URP 2D renderer assets, `Light2D`, Physics2D matrix, sprite placeholders (`Art/Placeholder`), `PlaceholderPlayerMover`, `PlaceholderActorDefinition`, `ActorRuntimeState` and the 8 sorting layers are obsolete in the target. Removal happens in the migration code work after the audit and only with owner approval.

## P30. Dash Glands (owner decision from Chat 3, Proposed)
Dash Glands becomes a dash cooldown or charge upgrade; baseline dash stays. Resolves the open item from P12. Numbers belong to the mutations workstream.

## P31. Combat defaults (owner-selected in Chat 3, Proposed, placeholders)
Damage order: invulnerability (dash flag, then post-hit invulnerability), armour percentage (cap 70%), shield, health, floor 0, death once, starting HP 100. Starter Pistol is a data-driven `WeaponDefinition` plus a small behaviour hook (10 damage, 3 shots/s, 14 units/s, 9 units range, pierce 0; all placeholders, not balance). Player death raises an event and the arena composition root requests `GameOver` through `GameStateMachine`. Reconfirm in metres after M1.

## P32. Performance goals (Approved goals, to validate)
Windows 60 FPS; Android stable 30 FPS as the initial minimum; Web 30 FPS as the initial target. These are goals to validate, not guarantees. They supersede the Chat 1 Proposed Android 60 fps target. **No fixed triangle, draw-call or memory budgets are set**; they are Unresolved until representative builds are profiled.

## P33. Migration strategy (Approved)
Before migrating: (1) inspect the entire existing 2D implementation; (2) identify reusable code and code requiring replacement; (3) create a Git baseline commit of the existing project; (4) audit `com.coplaydev.unity-mcp` and decide whether it is needed, without removing it before checking dependencies and references; (5) document the migration plan (MIGRATION_PLAN_2.5D.md). Prefer **in-place migration** if the project structure and reusable code make it practical; if a fresh Unity project is technically cleaner, the trade-offs are explained to the owner before proceeding.

## P34. Reuse policy (Approved)
Preserve reusable pure-C# gameplay rules and their tests wherever practical. Do not blindly convert `Rigidbody2D`, `Collider2D` or `Physics2D` implementations; introduce new 3D physics adapters and presentation adapters. Keep gameplay logic independent of 3D models and animations.

## P35. Art and readability conventions (Approved; details Proposed)
Silhouette-first character and enemy design; shadows, colour-coded ground indicators and ground-plane telegraphs for readability; consistent model scale and asset conventions. Proposed convention: pivot at the feet, +Z forward, 1 unit = 1 metre.

## P36. Roadmap (Approved)
**M1** migrate the accepted 2D foundation to the 2.5D architecture. **M2** build a 3D visual and performance feasibility prototype on Windows, Android and Web: one player, one mutant enemy, one arena, basic movement, fixed camera, lighting, shadows, collision and one combat interaction; test readability and performance before scaling up. After M2, resume full combat and enemy development using the verified architecture and performance findings.

## P37. Unresolved items (recorded until validated; do not invent answers)
Exact 3D model production pipeline and asset licensing; reference Android devices; final camera Orthographic Size; final enemy counts; final memory, triangle and draw-call budgets.

## Reminder (not a decision)
`com.coplaydev.unity-mcp` is installed in the owner's project with no entry in this file. Audit it (P33) and then document or remove it.
