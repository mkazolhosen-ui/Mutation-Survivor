# Technical Decisions

This log records the approved Unity direction supplied for the rebuild. Changes to confirmed decisions need a dated rationale and approval. More detailed system choices are proposed in UNITY_BLUEPRINT.md until explicitly approved.

## Confirmed foundation

| ID | Decision |
|---|---|
| T1 | Engine: Unity 6.3 LTS |
| T2 | Language: C# |
| T3 | Rendering: Unity 2D Renderer using URP |
| T4 | Camera: orthographic 2D; fixed top-down game camera |
| T5 | Animation: Unity Animator and Unity 2D Animation where appropriate |
| T6 | Physics: Unity 2D Physics |
| T7 | Input: Unity Input System |
| T8 | Authorable game data: ScriptableObjects |
| T9 | Effects: Unity Particle System and URP 2D lighting |
| T10 | Testing: Unity Test Framework |
| T11 | Version control: Git |
| T12 | Primary platforms: Windows and Android |
| T13 | Additional platform: Web, subject to compatibility and performance testing |
| T14 | Prefer native Unity functionality; external dependencies require documented justification |
| T15 | Cross-platform compatibility is a design requirement; parity must be verified rather than assumed |

## Pending technical decisions

Unity project template/render pipeline asset configuration; scene and assembly boundaries; simulation tick/physics ownership; deterministic replay requirements; pooling thresholds; storage backend and schema; minimum device/browser matrix; performance budgets; orientation/aspect ratio; build and release automation; Web graphics/audio/input limitations. Resolve these through prototypes and record results before locking implementation contracts.

## Proposed foundation decisions (Chat 1, NOT approved, unverified)

| ID | Proposal |
|---|---|
| P1 | Folder layout `Assets/Game/...` per UNITY_BLUEPRINT (prompt suggested `Assets/Scripts/...`) |
| P2 | Landscape, 16:9 reference view of 20x11.25 world units; camera shows the full reference area on any aspect |
| P3 | Single runtime assembly `MutationSurvivor.Game` plus Editor and two test assemblies |
| P4 | Game states: MainMenu, Playing, Paused, UpgradeSelection, GameOver, Victory; `Time.timeScale = 0` in all but MainMenu/Playing |
| P5 | Plain C# `EventChannel<T>` owned by the emitting system; no global bus; `AppContext.Current` for scene composition roots only |
| P6 | Physics layers/matrix and sorting layers as listed in ARCHITECTURE.md |
| P7 | Pooling via `UnityEngine.Pool.ObjectPool<T>` wrapper; thresholds pending profiling |
| P8 | 60 fps target (not applied on WebGL); Android IL2CPP + ARM64; Input System only |
| P9 | Superseded: use the template project's own resolved package versions; the generated manifest.json is not to be used |
| P10 | RESOLVED 2026-12-07: owner removed Unity 6.4 and installed 6000.3.30f1 (6.3 LTS), matching T1. Earlier 6000.4.3f1 results are superseded until re-run on 6.3. |

## Proposed player-controller decisions (Chat 2, 2026-12-07, NOT approved balance, unverified)

Owner chose the recommended option for each of the five questions in Chat 2. All numbers are placeholders in `PlayerDefinition` (units in the field tooltips) and must be tuned by playtest.

| ID | Proposal |
|---|---|
| P11 | Movement: short acceleration/deceleration, `moveSpeed` 6 u/s, `accelTime` 0.08 s, `decelTime` 0.06 s. Input magnitude clamped to 1 (diagonals not faster); analog input scales speed. |
| P12 | Dash is a BASELINE action (owner choice): 3 u over 0.15 s (20 u/s), cooldown 1.5 s counted from dash END, invulnerability FLAG for the dash duration (no damage resolution exists yet), direction = move input, else facing, else right. Not buffered. **Conflict:** GDD lists Dash Glands as one of the 8 mutations; it must be redesigned (e.g. cooldown/charge upgrade) or replaced. Needs owner approval, not done here. |
| P13 | Manual aim: moving the pointer more than 4 px engages manual aim; after 1.5 s without such movement it returns to auto-target (scaled time, so it does not run while paused). First pointer sample is ignored. Auto-targeting itself is not built. |
| P14 | Touch contract (input path only, no UI): landscape; left virtual stick = analog `Move`; right virtual stick = manual aim direction via `IPlayerInput.AimDirection` (deadzone 0.25, release returns to auto at once); separate Dash button. Implemented by `TouchPlayerInput`; `CompositePlayerInput` merges it with keyboard/mouse. Owner's choice implies landscape for the touch scheme; orientation overall is still recorded as Pending until confirmed explicitly. |
| P15 | `IPlayerInput.AimDirection` added as a C# default interface member (returns zero) so existing implementers and tests keep compiling. `.inputactions` asset NOT changed: the existing Move/AimPosition/Dash/Pause actions are enough, touch bypasses the asset. |
| P16 | Placeholders kept: `PlaceholderPlayerMover`, `PlaceholderActorDefinition`, `ActorRuntimeState` and `GameConfig.PlayerDefinition` still exist because `GameConfig` (not supplied to Chat 2) references the placeholder definition. The Arena no longer uses them. Remove them in a follow-up once `GameConfig`/`DefinitionBase` sources are available. Physics layers/matrix unchanged. No packages added. |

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

## M1 entries (Chat 4, 2026-12-11; implemented as source, NOT compiled or tested)

| ID | Decision | Status |
|---|---|---|
| P38 | **Player mover and Enemy x Enemy.** The player body is a non-kinematic Rigidbody driven by velocity in `FixedUpdate`, gravity off, `FreezePositionY \| FreezeRotation`, `ContinuousDynamic`, interpolation on, `SphereCollider`. Chosen over kinematic because it keeps the accepted 2D behaviour (wall stops, sliding) without hand-written sweep and depenetration code. Enemy x Enemy collision is OFF in the Physics (3D) matrix (separation is handled by steering, P26). Layer indices unchanged. | Approved by owner 2026-12-10 |
| P39 | **Quality mapping deviation.** The approved text was "levels 0,1 Android; 2 Web; 3 to 5 PC". The template's per-platform default levels are Android 2, WebGL 3, Standalone 5, so the mapping implemented is levels 0 to 2 Android, 3 Web, 4 and above PC. This avoids changing per-platform defaults. Disclosed to owner; change in `FoundationSetup.ConfigForQualityLevel` if the original mapping is wanted. | Proposed |
| P40 | **M1 render placeholder values** (not budgets, to be replaced after M2 profiling): shadow map 2048 (PC) / 1024 (Android, Web), HDR on PC only, shadow distance 40, one cascade, MSAA off, no depth or opaque texture, SRP Batcher on, Forward. Default pipeline asset `UniversalRP3D_PC`. | Proposed |
| P41 | **Camera.** Fixed pose (0, 20, 0), rotation (90, 0, 0), clip 0.3 / 60 (Proposed). `GameConfig.orthographicSizeOverride`: 0 means fit the reference world area (`CameraFit`); greater than 0 forces a size. Final size stays Unresolved until M2. | Proposed |
| P42 | **Platform frame rates.** `PlatformSettings`: Windows 60, Android 30, WebGL left to the browser. Supersedes the earlier Android 60 value (P32). vSync on Medium and higher quality levels overrides `Application.targetFrameRate` on desktop; to validate in M2. | Proposed |
| P43 | **`com.coplaydev.unity-mcp` (MCP for Unity).** Audit result: nothing in `Assets/Game`, tests or settings references it; it only depends on built-in modules and Newtonsoft JSON. It is an editor tooling dependency, not a runtime dependency, and has no platform impact for builds (package contents not audited). Owner decision: keep, document and pin to the locked commit `81542a7e86292b5c4c21b1782c5af23b567f45ce` instead of floating `#main`. Owner of the dependency: project owner. Remove if unused after M2. | Approved by owner 2026-12-10 |
| P44 | **Sorting layers** are no longer created by setup (meaningless for 3D meshes). Existing ones are left alone. | Proposed |
| P45 | **No prefab in M1.** The player is built directly in the Arena scene (physics root plus `Visual` child). The actor prefab arrives with the first real actor (P27). | Proposed |
| P46 | **2D asset removal (P29), owner-approved 2026-12-11.** Removed in the follow-up: `PlaceholderPlayerMover`, `PlaceholderActorDefinition`, `ActorRuntimeState` and their tests; `GameConfig.playerDefinition` field and validation; two placeholder tests in `ContentTests`; assets `Art/Placeholder`, `Settings/URP/Renderer2D.asset`, `UniversalRP2D.asset`, `Content/Actors/PlaceholderPlayer.asset`, template `Assets/Settings/Renderer2D.asset`, `UniversalRP.asset`, `Lit2DSceneTemplate.scenetemplate`, `Settings/Scenes/URP2DSceneTemplate.unity`, `Assets/Scenes/SampleScene.unity`. Assets go through the editor command Mutation Survivor > Setup > Remove Obsolete 2D Assets, which refuses to run unless every quality level already uses a 3D pipeline. Kept: `InputSystem_Actions.inputactions` (project-wide actions), URP global settings, default volume profile, the `physics2d` module (tilemap, spriteshape and unity-mcp depend on it). | Approved by owner 2026-12-11; not yet run |
| P47 | **Input scheme (Brotato-style, owner-approved 2026-12-11).** Movement only; aim is automatic by default. Keyboard (WASD/arrows) plus a floating drag stick for mouse (hold left button) and touch (`PointerStickLogic`, `PointerStickInput`, merged with the keyboard in `CompositePlayerInput`). Full-speed drag radius = 12 percent of the shorter screen side, deadzone 10 percent of the radius (both Proposed placeholders). Dash: Space (existing binding) or right mouse button; a touch dash button comes with the mobile UI. Manual aim (pointer or right stick) is kept as an optional override, off by default (`PlayerBody3D.AllowManualAim`); the setting UI is later. Known limitation: clicks on the placeholder IMGUI HUD also start a drag until the HUD moves to uGUI. Mobile virtual-stick UI not built. | Approved by owner; implemented, not compiled or tested |

## Superseded legacy direction

The former decisions for PixiJS, TypeScript, React, Vite, Next.js, Canvas rendering, Capacitor, browser-first delivery, fixed-step PRNG rules, React UI ownership, and Vitest/Playwright are historical and do not apply to the Unity rebuild. Their useful lessons may be retained only when expressed with Unity-native architecture and validated for the target platforms.

## Change log

| Date | Change | Approval |
|---|---|---|
| 2026-12-06 | Replaced web-stack plan with the approved Unity 6.3 LTS foundation and Windows/Android primary targets; Web remains conditional. | User task brief |
| 2026-12-06 | Added proposed foundation decisions P1-P9 (unapproved, unverified) | Chat 1 proposal |
| 2026-12-07 | Added proposed player-controller decisions P11-P16 (unapproved, unverified) | Chat 2 proposal; parameters chosen by owner as recommended defaults |
| 2026-12-08 | Noted: package `com.coplaydev.unity-mcp` (MCP-FOR-UNITY) found installed in the project without a justification entry. Needs owner decision: document (need, platform impact, owner) or remove. | Chat 2 observation, pending owner |
| 2026-12-09 | Appended P17 to P37 (2.5D architecture): Approved items approved by owner; others Proposed or Unresolved | Chat 3 / owner |
| 2026-12-11 | Added P47 (input scheme) and approved removal of obsolete 2D assets (P46). Earlier line: added P38 to P46 (M1 implementation decisions). P38 and P43 owner-approved 2026-12-10; the rest Proposed. Nothing compiled or tested. | Chat 4 |

**Supersession note (2.5D):** earlier entries selecting the URP 2D Renderer, Unity 2D Physics, sprites, 2D lights, sorting layers or an Android 60 fps target are superseded by P17, P32 and P38 to P46. Mark the exact earlier T/P ids Superseded when the owner confirms M1.
