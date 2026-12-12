# Chat Handover

## From Chat 1 (Lead Unity Architect & Foundation) -> next chat

**Status update 2026-12-07:** foundation compiles and was accepted by the owner on Unity 6.3 LTS (6000.3.30f1) after fixes (UI scale, collision matrix); the 23+6 tests passed on 6000.4.3f1 and the owner reports everything working on 6.3. Test project is the owner's local Unity project. The owner's Unity project (not the Chat 1 sandbox) is the source of truth. Before gameplay work starts, the owner should commit a Git baseline, and decide P10 (editor version) and orientation.

Next development chat: **Player Controller and Controls** (workstream 3 start).

### What exists
Everything in ARCHITECTURE.md as unverified source. Read in order: README.md, GDD.md, UNITY_BLUEPRINT.md, ARCHITECTURE.md, FOUNDATION_VERIFICATION.md, CHAT_PROGRESS.md.

### Boundaries the Player Controller chat must respect
- Consume `IPlayerInput` only. Extend the interface and the `.inputactions` asset for new intent (e.g. dash exists; add touch via a new implementation or on-screen controls). Never read devices in gameplay code.
- Replace `PlaceholderPlayerMover`, `PlaceholderActorDefinition`, `ActorRuntimeState` with real equivalents following the definition/runtime/validate pattern. Keep `DefinitionBase` ids stable and run the content validation test.
- Movement/physics in `FixedUpdate` with Rigidbody2D; input polling in `Update`. Honor `Time.timeScale` freeze via `TimeScaleController`; do not add other pause mechanisms.
- State changes go through `GameStateMachine`; scene loading through `SceneLoader`; pass dependencies via `Initialize`, do not read `AppContext.Current` outside composition roots.
- Dash, acceleration, collision feel, invulnerability rules and manual-aim override are **Pending design decisions** in GDD/GAMEPLAY_SYSTEMS: ask the owner or mark values Proposed; do not invent final balance.
- Damage resolver and layer matrix are Proposed; changes must be recorded in TECHNICAL_DECISIONS.md.
- Do not introduce packages without a TECHNICAL_DECISIONS.md entry. No touch UI beyond the controls integration (mobile UI is a later milestone).

### Owner decisions still open
Orientation (landscape assumed), reference aspect ratio (16:9 assumed), confirmation of `Assets/Game/` layout, Victory/Results state handling, performance budgets and reference devices, Web feasibility.

### Not done
Git baseline commit (deliberately none: nothing verified); Results scene; save system; run state/seeded RNG; real UI; Web/Android/Windows builds.

---

## From Chat 2 (Player Controller and Controls) -> next chat

**Status 2026-12-08:** player controller merged by the owner on Unity 6000.3.30f1: compiles, all tests pass, play-through works with no errors (owner statement). Chat 2 never ran Unity itself. Read PLAYER_VERIFICATION.md for what is and is not verified. Next: workstream 3 part 2 (weapons, auto-targeting, damage resolution).

### What exists
`PlayerDefinition` (+ asset created by FoundationSetup), `PlayerRuntimeState`, `PlayerMovementModel`, `DashController`, `AimController`, `PlayerController`, `PlayerAnimationBridge`, `IPlayerInput.AimDirection`, `TouchPlayerInput`, `CompositePlayerInput`, updated `ArenaController` and `FoundationSetup`, new tests. Design details: ARCHITECTURE.md (Player controller section) and TECHNICAL_DECISIONS P11-P16.

### Interfaces the next chat (weapons, hybrid aiming/auto-targeting, damage) must respect
- Read player state from `PlayerController.State` (`PlayerRuntimeState`): `IsManualAim`, `ManualAimDirection`, `ManualAimWorldPoint`, `Facing`, `IsInvulnerable`, `IsDashing`. Never read devices; keep using `IPlayerInput`.
- Auto-target is NOT built. When manual aim is false the weapon system picks the target; when true it fires toward `ManualAimDirection`.
- Damage resolution is NOT built. The single resolver must honor `State.IsInvulnerable` (dash flag).
- Movement stays in `PlayerController.FixedUpdate`; do not add a second mover. Tunables live in `PlayerDefinition`; copy upgrades into `PlayerRuntimeState` (mutable), never the asset.
- Do not change the Player physics layer matrix without recording it.

### Open decisions / debt
- **Dash Glands mutation conflicts with baseline dash** (P12): needs an owner decision (cooldown/charge upgrade or replacement).
- All player numbers are placeholders (P11-P14); orientation still needs an explicit owner confirmation.
- Placeholder classes (`PlaceholderPlayerMover`, `PlaceholderActorDefinition`, `ActorRuntimeState`) remain because `GameConfig` references the placeholder definition; remove once those sources are available (P16). Remove `PlaceholderPlayerMoverTests` with them.
- Touch UI (virtual sticks + dash button) is a later milestone; it must feed `TouchPlayerInput` and gate pointer aim while a stick is held (see ARCHITECTURE.md).
- Still open from Chat 1: Git baseline, Windows/Android/Web builds, Restart/Main Menu and extra aspect-ratio checks.


---

## From Chat 3 (2.5D Architecture Migration, documentation only) -> next chat

**Status 2026-12-09:** the owner **approved the 2.5D architecture** (decisions P17 to P37). Only documents changed. **The source in the owner's project is still the 2D Chat 1 and Chat 2 code**, accepted on Unity 6000.3.30f1 before the change. No combat code exists; the combat kickoff stopped after the owner answered its design questions.

### Read in order
README.md (if available), GDD.md (design authority), **UNITY_BLUEPRINT.md** (technical authority, rewritten for URP 3D), **MIGRATION_PLAN_2.5D.md**, TECHNICAL_DECISIONS.md plus `TECHNICAL_DECISIONS_APPEND_2.5D.md`, ARCHITECTURE.md (as-built 2D plus impact map), CHAT_PROGRESS.md (roadmap), then this file.

### Next chat: pre-migration gate, then M1
1. Ask the owner for the current source (`Assets/Game` scripts, editor scripts, tests, asmdefs, `Packages/manifest.json`, `Packages/packages-lock.json`, relevant ProjectSettings) and inspect the whole 2D implementation; produce the audit and classification (MIGRATION_PLAN_2.5D.md section 1 and 2).
2. Confirm the Git baseline commit exists (suggested tag `baseline-2d-accepted`, branch `m1-2.5d-migration`).
3. Audit `com.coplaydev.unity-mcp`; do not remove it without checking dependencies and references.
4. Recommend in-place migration or, with trade-offs explained first, a fresh project; then implement M1 per MIGRATION_PLAN_2.5D.md section 4 and mark everything "Implemented, not compiled/tested" until the owner reports results.
M2 (feasibility prototype) follows M1. Combat resumes only after M2.

### Boundaries
- Gameplay consumes `IPlayerInput` and `PlayerRuntimeState` only; movement and physics in `FixedUpdate`; callbacks request damage, one resolver; freeze only via `GameStateMachine` and `TimeScaleController`; scene loading via `SceneLoader`; dependencies via `Initialize`.
- Approved 2.5D rules: X right, Z screen up, Y vertical and presentation-only initially; 1 unit = 1 metre; gameplay rules on `Vector2` (x = world X, y = world Z) through a `GroundPlane` helper; fixed orthographic camera at (0, 20, 0), rotation (90, 0, 0), never following, tilting or rotating, Orthographic Size configurable; URP Universal Renderer, Forward, PC, Android and Web configurations; Unity 3D Physics only, never mixed with 2D, gravity-disabled planar-constrained actors, kinematic movement preferred for controlled actors where appropriate; non-allocating queries, swept sphere casts for fast projectiles; enemies use steering and separation; actor prefab = physics root plus visual child; no root motion; avoid VFX Graph; silhouette-first design, shadows, colour-coded ground indicators and ground-plane telegraphs.
- Preserve reusable pure-C# rules and tests; do not blindly convert `Rigidbody2D`, `Collider2D` or `Physics2D` code; write new 3D physics and presentation adapters; keep gameplay independent of models and animations.
- No new package, model, tool or asset-store content without a TECHNICAL_DECISIONS entry.

### Performance goals (approved, to validate)
Windows 60 FPS, Android stable 30 FPS minimum, Web 30 FPS. Do not invent triangle, draw-call or memory budgets before profiling representative builds.

### Unresolved (do not invent answers)
Model production pipeline and asset licensing; reference Android devices; final camera Orthographic Size; final enemy counts; final memory, triangle and draw-call budgets. Also Pending: orientation and reference aspect, Forward+, Android graphics API, Web API, lighting approach, the exact kinematic-or-dynamic mover, the Enemy x Enemy matrix entry, reconfirming the Chat 3 combat defaults (P25, P30, P31) in metres.

### Not done
Everything implemented is unmigrated 2D. No 3D asset, scene, renderer, camera or physics code exists. The pre-migration gate, M1 and M2 have not started. Documents not available to the migration chat: README.md, PROJECT_DECISIONS.md, VISUAL_DESIGN.md, TECHNICAL_DECISIONS.md, the previous UNITY_BLUEPRINT.md.

---

## From Chat 4 (Pre-migration gate and M1) -> next chat

**Status 2026-12-11:** M1 is **implemented as source, not compiled, not tested**. The owner must follow `MIGRATION_VERIFICATION.md` and report Console and Test Runner results first. If anything fails, the next chat fixes M1 before M2.

### What exists now
`GroundPlane`, `PlayerBody3D` (dynamic constrained Rigidbody, P38), `PlayerVisualAdapter`, `FixedTopDownCamera` (overhead pose, configurable size), rewritten `FoundationSetup` (URP 3D configs, Physics 3D matrix, 3D Arena), adapted tests (expected counts in MIGRATION_VERIFICATION.md). Decisions P38 to P46 in TECHNICAL_DECISIONS.md.

### Open items
- Owner results of compile, Foundation Setup and both test suites; every from-memory Unity 6 API is listed in MIGRATION_VERIFICATION.md.
- Owner approval to remove obsolete 2D assets (P46/P29), then a separate cleanup.
- P39 quality mapping deviation: confirm or revert.
- Android and Web builds not attempted; Android 30 FPS and vSync behaviour unverified.
- Final Orthographic Size, model pipeline, reference devices, enemy counts, budgets: still Unresolved (do not invent).

### Next chat
If M1 is green: **M2 feasibility prototype** (3D visual and performance feasibility on Windows, Android and Web, calibrating Orthographic Size) per MIGRATION_PLAN_2.5D.md. Combat resumes only after M2. Boundaries listed above in the Chat 3 section still apply unchanged.


**Update 2026-12-11 (follow-up in the same chat):** the owner reported M1 compiled, ran and passed 94 EditMode and 22 PlayMode tests. The follow-up (Brotato-style drag-stick input P47, 2D asset removal P46) is implemented as source, not compiled or tested; expected EditMode 100, PlayMode 20. Dash is the owner-confirmed unique mechanic; the owner left further "better and improved" ideas to Claude (propose them at combat design, do not assume). Next: owner verifies the follow-up, then M2.

**Update 2026-12-12:** M1 and the follow-up (P46, P47, Foundation Setup fix) are verified in the Editor by the owner. Next chat: **M2 feasibility prototype**: representative 3D stylized placeholder models, shadows and readability, Orthographic Size calibration, frame-time on Windows, Android (30 FPS goal) and Web (30 FPS goal), vSync versus targetFrameRate, quality-level mapping (P39). Do not invent budgets; measure. Also pending: touch UI (stick visual, dash button), settings for manual aim, auto-targeting with the first weapon, uGUI HUD replacing IMGUI.
