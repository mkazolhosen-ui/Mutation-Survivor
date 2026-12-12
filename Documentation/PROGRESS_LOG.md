# Progress Log

## 2026-12-06 — Chat 1: Foundation (source written, unverified)

**Environment:** no Unity Editor, no dotnet. Owner chose option (a): generate text files + editor setup script; verification in Unity by the owner.

**Created:** Unity project skeleton (`MutationSurvivor/`): `.gitignore`, `.gitattributes`, `.editorconfig`, `Packages/manifest.json`, `ProjectSettings/ProjectVersion.txt`; asmdefs (Game, Editor, EditMode tests, PlayMode tests); `MutationSurvivorControls.inputactions`; runtime scripts (App, Input, Content, Gameplay/Player, Presentation, UI, Platform, Utilities); `FoundationSetup` editor tool; EditMode tests (state machine, events, camera fit, content/input asset) and PlayMode tests (placeholder mover, pool); documentation copied to `Documentation/` plus ARCHITECTURE, FOUNDATION_VERIFICATION, CHAT_HANDOVER, MASTER_CONTEXT, PROGRESS_LOG.

**Git:** repository initialized on branch `main`; no commit (nothing verified).

**Design assumptions used (Proposed, unapproved):** landscape 16:9 reference view 20x11.25; `Assets/Game/` layout; Victory state; Bootstrap/Menu/Arena scenes; 60 fps target; physics layer matrix.

**Verification:** only JSON validity of the .inputactions, manifest and asmdefs was machine-checked. C# not compiled; no tests run.

**Static review notes:** fixed LogAssert ordering in EventChannelTests; `ArenaController` lives in `App` but references UI/Gameplay (acceptable for a composition root; move to a `Run` folder if it grows).

**Next:** owner runs FOUNDATION_VERIFICATION.md and reports results; then Player Controller chat.

## 2026-12-06 23:55 — Owner compile report (Unity 6000.4.3f1)

First compile in the owner's template project: 4 errors, all in `FoundationSetup.cs` (`Renderer2DData`, `Light2D` not found: URP 2D types are not visible to the Editor assembly in this Unity/URP version). No errors were reported for the runtime or test scripts. Fix: both types are now resolved by name via reflection. Compile status stays "unverified" until the console is clean after this fix.

## 2026-12-07 00:02 — Owner: no compile errors

Compile confirmed clean in Unity 6000.4.3f1. Next: run Foundation Setup, Test Runner (EditMode, PlayMode), Bootstrap play-through. Still unverified: tests, scenes, Windows/Android/Web.

## 2026-12-07 00:15 — Setup tool ran in Editor

FoundationSetup completed; scenes generated; Bootstrap -> Arena flow reached in Play Mode (owner screenshots). Tests discovered (23 EditMode, 6 PlayMode) but not yet run. Remaining checks listed in FOUNDATION_VERIFICATION.md.

## 2026-12-07 00:24 — Foundation verified in Editor

Owner ran tests: EditMode 23/23, PlayMode 6/6 pass on Unity 6000.4.3f1. Manual play-through of pause/resume, state debug buttons and collision confirmed. No platform builds yet. Open: P10 (editor version), orientation, Git baseline in owner's project, remaining manual checks listed in FOUNDATION_VERIFICATION.md.

## 2026-12-07 13:54 — Moved to Unity 6.3 LTS; UI scale fix

- Owner removed 6000.4.3f1 and installed 6000.3.30f1 (approved T1). P10 resolved.
- Owner reports on 6.3: Bootstrap does not progress and IMGUI text is too small. Console error text not yet received, so the cause is unknown.
- Change: new `UI/GuiScale.cs` (scale = height/720 clamped to 1.5-3). MainMenuController, FoundationHud and Bootstrapper error screen use it. Bootstrap error text was previously drawn at default size, which may be why a failure was unreadable.
- Not compiled or run after this change. Earlier 6000.4.3f1 test results must be re-run on 6.3.

## 2026-12-07 13:57 — Unity 6.3 LTS: Bootstrap -> Menu reached

Owner screenshot (6000.3.30f1, Play from Bootstrap): Menu scene loaded and DontDestroyOnLoad present, so the Bootstrapper and AppContext survive the scene load. Game view was a custom 10x16 aspect at 1x, so the Menu's IMGUI elements are hard to see. Not yet confirmed: title and Start button visible, Start -> Arena, tests on 6.3.

## 2026-12-07 14:09 — Collision matrix bug (found on 6000.3.30f1)

Owner screenshot of Project Settings > Physics 2D > Layer Collision Matrix: all user-layer cells unticked, so Player x World was off and the player could enter the wall band. Cause: FoundationSetup wrote the serialized triangular matrix bit-by-bit with the wrong bit layout. Fix: use Physics2D.IgnoreLayerCollision plus an immediate self-check; new EditMode test file PhysicsLayerMatrixTests (8 tests) checks the Proposed matrix. Not yet compiled/run. Earlier "collision works" report was on 6000.4.3f1 and is not relied upon.

## 2026-12-07 14:17 — Chat 1 closing: foundation accepted by owner on Unity 6.3 LTS

Owner confirmed all foundation behavior works on 6000.3.30f1. Chat 1 work is finished except items listed as NOT verified in FOUNDATION_VERIFICATION.md. Next: Player Controller and Controls chat.

## 2026-12-07/08 — Chat 2: Player controller and controls (source written, unverified)

Owner answered the five design questions with the recommended defaults (see TECHNICAL_DECISIONS P11-P16). Created: `PlayerDefinition`, `PlayerRuntimeState`, `PlayerMovementModel`, `DashController`, `AimController`, `PlayerController`, `PlayerAnimationBridge`, `TouchPlayerInput`, `CompositePlayerInput`. Modified: `IPlayerInput` (default member `AimDirection`), `ArenaController` (uses PlayerController + PlayerDefinition), `FoundationSetup` (creates `Content/Actors/Player.asset`, builds the player with PlayerController). Tests added: `PlayerLogicTests` (EditMode: movement, dash, aim, definition, touch/composite) and `PlayerControllerTests` (PlayMode: acceleration, stop, dash distance, wall stop, cooldown, freeze, aim).

Not changed: `.inputactions` asset, physics layers, packages, `GameConfig`, placeholder classes (still referenced by `GameConfig`). `DefinitionBase`, `GameConfig`, `AppContext`, `PlaceholderActorDefinition`, `ActorRuntimeState` sources were not supplied; `PlayerDefinition.Validate` assumes `DefinitionBase.Validate(List<string>)` is overridable and exposes `Id`.

Verification: none. No Unity Editor or C# compiler in this environment. Only brace/paren balance was machine-checked. Expected test counts after merge if everything compiles: existing 31 EditMode + 6 PlayMode, plus new tests (see PLAYER_VERIFICATION.md).

## 2026-12-08 11:21 — Chat 2: owner verification

Owner merged the zip on Unity 6000.3.30f1 and reports: compiles, all tests pass, Bootstrap play-through works with no errors ("everything works now"). Test counts and per-check results were not itemized (owner statement). One transient error right after the first merge ("ArenaController: scene references are missing", Arena loaded through the normal flow, ArenaController disabled itself) went away; root cause not identified. `ArenaController` now lists which reference is missing. Still not verified: mouse-aim feel, touch (no UI), animation (no Animator), Windows/Android/Web builds, Restart/Main Menu and extra aspect ratios (open since Chat 1), Git baseline.

## 2026-12-08 14:08 — Chat 2: final owner confirmation

Owner screenshot: EditMode 70/70 passed (31 existing + 39 new, as predicted). PlayMode result not shown; owner reports everything works. Console "Exception: boom" is the intentional exception-isolation test in EventChannelTests, not a failure.

Setup incident: at 12:58 "Bootstrapper: GameConfig reference is missing", and at 13:15 Foundation Setup threw "Arena scene was saved without its PlayerDefinition reference" from `FoundationSetup.VerifyArenaPlayerDefinition`. That method was NOT written by Chat 2: the owner's `FoundationSetup.cs` had been edited after delivery (the package `com.coplaydev.unity-mcp` is installed, an AI-to-Editor bridge; authorship of the edit is unconfirmed). Owner reports it is fixed; what was changed was not shared, so **the project's `FoundationSetup.cs` may differ from the Chat 2 version in the zip; the owner's copy is the source of truth.** Root cause of references to assets not persisting in saved scenes: not identified by Chat 2.

Package note: `com.coplaydev.unity-mcp` (MCP-FOR-UNITY) is in the project but has no entry in TECHNICAL_DECISIONS.md, which requires one for any package. Owner to either document or remove it.


## 2026-12-08 — Chat 3: combat kickoff (no code)

Read all supplied documents, reported findings and asked the six design questions. Owner chose the recommended defaults (targeting, firing, damage order and starting HP, data-driven Pistol, death to GameOver, Dash Glands as a dash cooldown or charge upgrade). Nothing was implemented. Source files for the combat slice were requested but not yet supplied.

## 2026-12-09 — Chat 3: direction changed to 2.5D; documentation migration (no code)

Owner changed the approved direction from 2D to 2.5D (URP Universal 3D Renderer, stylized 3D, fixed orthographic directly-overhead camera, XZ ground plane with Y vertical, Unity 3D Physics with planar constraints) and redirected the chat to a documentation-only migration. Gameplay scope is unchanged.

**Created:** new `UNITY_BLUEPRINT.md` (rewritten for 3D; the previous file was not available), `TECHNICAL_DECISIONS_APPEND_2.5D.md` (P17 to P37).
**Modified (additive or marked, history preserved):** GDD, PROJECT_BRIEF, MASTER_CONTEXT, AI_CONTEXT, ARCHITECTURE (banner and impact map), GAMEPLAY_SYSTEMS, BALANCE, FEATURE_REIMAGINATION_MATRIX, MIGRATION_RISKS, CHAT_PROGRESS (workstream M, roadmap, Chat 3 entry), CHAT_HANDOVER, PROGRESS_LOG, FOUNDATION_VERIFICATION and PLAYER_VERIFICATION (2.5D notices), FIRST_CHAT_PROMPT (historical banner).
**Not changed:** all C# and Unity assets, the ORIGINAL_GAME_* reviews (already marked historical).
**Verification:** none applicable beyond a cross-reference check of document names. The code remains 2D and unmigrated; nothing compiled or tested.
**Unavailable during migration:** README.md, PROJECT_DECISIONS.md, VISUAL_DESIGN.md, TECHNICAL_DECISIONS.md, previous UNITY_BLUEPRINT.md.

## 2026-12-09 — Chat 3: owner approves the 2.5D architecture (documentation only)

Owner approved the 2.5D architecture and its 19 decisions (coordinate system, `Vector2` planar rules with a `GroundPlane` helper, Y presentation-only initially, fixed overhead orthographic camera at (0, 20, 0) with configurable Orthographic Size, URP Universal Renderer with Forward rendering and PC, Android and Web configurations, 3D Physics only, gravity-disabled planar-constrained actors with kinematic movement preferred where appropriate, non-allocating queries, swept sphere casts, steering and separation for enemies, physics root plus visual child, no root motion, no VFX Graph initially), plus: preserve pure-C# rules and tests, no blind conversion of 2D physics, new 3D physics and presentation adapters, silhouette-first readability; performance goals Windows 60 FPS, Android stable 30 FPS minimum, Web 30 FPS (to validate); migration strategy (inspect, Git baseline, audit `com.coplaydev.unity-mcp`, documented plan, in-place preferred); roadmap M1 then M2 then combat.

**Created:** `MIGRATION_PLAN_2.5D.md`. **Rewritten:** `UNITY_BLUEPRINT.md` (second revision; the invented placeholder triangle budgets from the first revision were removed) and `TECHNICAL_DECISIONS_APPEND_2.5D.md` (P17 to P37). **Updated:** GDD (performance goals), ARCHITECTURE impact map, GAMEPLAY_SYSTEMS, BALANCE, FEATURE_REIMAGINATION_MATRIX, MIGRATION_RISKS, MASTER_CONTEXT, AI_CONTEXT, PROJECT_BRIEF, CHAT_PROGRESS (roadmap, Chat 3 entry), CHAT_HANDOVER.
**Not done:** no C# changed, no Unity project touched, nothing compiled or tested; the 2D source was not supplied, so the reuse classification is an expectation until the pre-migration audit.
**Unresolved:** model production pipeline and licensing, reference Android devices, final Orthographic Size, final enemy counts, final memory, triangle and draw-call budgets.

## 2026-12-10 — Chat 4: Phase A pre-migration audit (no code)

Owner supplied the Assets and ProjectSettings zips, manifest and lock file. Delivered `PHASE_A_AUDIT.md`: 42 C# files, 2D coupling in 7 files, 1 scene and 4 settings assets; EditMode 70 and PlayMode 14 tests by attribute count; in-place migration recommended; `com.coplaydev.unity-mcp` audited. Owner confirmed the Git baseline exists (tag and branch), chose keep, document and pin for unity-mcp, and approved the M1 design. Nothing compiled or tested.

## 2026-12-11 — Chat 4: M1 implemented as source (NOT compiled or tested)

**Created:** `GroundPlane`, `PlayerBody3D`, `PlayerVisualAdapter`, tests (GroundPlane, PlatformSettings, RenderPipelineSetup, PlayerBody3D, PlayerVisualAdapter). **Rewritten:** `FoundationSetup`, `PhysicsLayerMatrixTests`. **Adapted:** `FixedTopDownCamera`, `GameConfig`, `PlatformSettings`, `ArenaController`, `CameraFitTests`, `ComponentPoolTests`, EditMode test asmdef (adds URP reference). **To delete:** `PlayerController.cs`, `PlayerControllerTests.cs`. **Kept:** obsolete 2D assets (P46). **Manifest:** one line changed (unity-mcp pinned). New decisions P38 to P46. Verification steps: `MIGRATION_VERIFICATION.md`. Verified: only static review (brace balance, leftover references). Everything else is unverified.


## 2026-12-11 — Chat 4: M1 results and follow-up (input and 2D removal; NOT compiled or tested)

**Owner results for M1:** the project compiled and ran; Foundation Setup produced the 3D Arena (screenshot); EditMode 94/94 and PlayMode 22/22 passed (screenshots). The `Exception: boom` Console line is an intentional test log. Manual checklist items not yet reported individually.
**Owner decisions:** copy Brotato's control scheme (move-only, auto-aim), dash is the unique hook, remove obsolete 2D assets.
**Follow-up created:** `PointerStickLogic`, `PointerStickInput`, `AppContext` composition, manual aim off by default, `PointerStickLogicTests`, editor command to remove obsolete 2D assets, `GameConfig` and `ContentTests` cleaned. **Removed (source):** `PlaceholderPlayerMover`, `PlaceholderActorDefinition`, `ActorRuntimeState`, their tests, `PlayerController` and its tests. Decisions P46 (updated) and P47. Expected counts: EditMode 100, PlayMode 20. Verification: `MIGRATION_VERIFICATION.md` (follow-up section).

**2026-12-11 (late) follow-up fix:** owner ran the follow-up: EditMode 100/100 passed. Foundation Setup failed with "Cannot assign 'config' on Bootstrapper: the value to assign is null". Cause: `EditorSceneManager.NewScene(..., Single)` unloads unused assets, destroying the `GameConfig` and materials loaded before it (this may also explain the Chat 2 "scene references did not persist" problem; unproven). Fix: `FoundationSetup` re-resolves every asset from disk after each `NewScene`. Not yet re-run.

## 2026-12-12 — Chat 4: M1 and follow-up verified by owner

Owner reports everything looks fine and all tests pass (EditMode 100 confirmed by screenshot earlier; PlayMode count not itemised, expected 20), after the Foundation Setup fix. Manual play-through reported as fine overall, not itemised. Windows build, Android and Web: not tested. M1 is closed as verified in the Editor; ready to commit on `m1-2.5d-migration`.
