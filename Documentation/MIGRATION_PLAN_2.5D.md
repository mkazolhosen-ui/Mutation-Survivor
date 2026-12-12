# Migration Plan: 2D foundation to the 2.5D architecture

**Status (2026-12-09):** plan only. **Nothing in this plan has been started, compiled or tested.** It follows the approved decisions P17 to P37 (TECHNICAL_DECISIONS_APPEND_2.5D.md) and the technical authority UNITY_BLUEPRINT.md. Progress is tracked only in CHAT_PROGRESS.md (this file is not a progress tracker).

**Limits of this plan:** the C# source and the Unity project were **not supplied** to the chat that wrote it, so the reuse classification below is an expectation built from ARCHITECTURE.md, PLAYER_VERIFICATION.md and CHAT_HANDOVER.md. Step 1 of the gate (inspect the whole 2D implementation) turns it into a verified audit. The owner's Unity project is the source of truth.

## 1. Pre-migration gate (all steps required before M1 changes code)

1. **Inspect the entire existing 2D implementation.** Produce a table of every file under `Assets/Game` (runtime, editor, tests, asmdefs, assets, scenes) with a column for 2D dependency and a classification (Keep, Adapt, Replace, Remove). Suggested search for 2D usage, to be run from the project root:
   `grep -rnE "Rigidbody2D|Collider2D|Physics2D|Light2D|SpriteRenderer|Tilemap|Renderer2D|UniversalRP2D|OverlapCircle|Raycast2D|ContactFilter2D" Assets/Game ProjectSettings`
   Also inspect `ProjectSettings` (Graphics, Quality, Physics 2D, Tags and Layers), `Packages/manifest.json` and the scenes (Bootstrap, Menu, Arena) and prefabs.
2. **Identify reusable code and code requiring replacement** using the classification in section 2 as the starting hypothesis.
3. **Create a Git baseline commit** of the existing, accepted 2D project (including all `.meta` files; Library, Temp and Logs excluded). Suggested tag `baseline-2d-accepted` and a branch `m1-2.5d-migration` for the work. Git baseline has been open since Chat 1. Do not commit unreviewed generated changes.
4. **Audit `com.coplaydev.unity-mcp`** (an AI-to-Editor bridge). Do not remove it before checking dependencies and references: (a) search `Packages/manifest.json` and `Packages/packages-lock.json` for it and for packages that depend on it; (b) search `Assets`, `Editor` and every `.asmdef` for its namespaces and assembly references; (c) check whether any project file, such as `FoundationSetup.cs`, was edited by it (compare against the Chat 2 zip); (d) check its editor menus, settings assets and any server configuration it added to the project. Record the findings in TECHNICAL_DECISIONS.md and decide: document it, or remove it in its own commit after the build and tests still pass.
5. **Document the plan:** this file, plus the roadmap in CHAT_PROGRESS.md.

## 2. Reuse classification (expected; to be verified by the audit)

| Item | Expected | Notes |
|---|---|---|
| `GameStateMachine`, `TimeScaleController`, `EventChannel`, `AppContext`, `SceneLoader`, `Bootstrapper`, `ComponentPool<T>`, `DefinitionBase`, `GameConfig`, `GuiScale`, `MainMenuController`, `FoundationHud` | **Keep** | Check for 2D references. `GameConfig` still references the placeholder definition (P16 debt). |
| `IPlayerInput`, `InputActionsPlayerInput`, `TouchPlayerInput`, `CompositePlayerInput`, `.inputactions` asset | **Keep** | Pointer conversion moves into a planar ray-plane step. |
| `PlatformSettings` | **Keep, review** | Android frame-rate setting must align with P32 (stable 30 FPS goal, not 60). |
| `PlayerMovementModel`, `DashController`, `AimController`, `PlayerRuntimeState`, `PlayerDefinition` | **Preserve (Adapt only if needed)** | Pure C# on `Vector2`; reinterpret `y` as world Z. Preserve their tests (`PlayerLogicTests`, 39 EditMode tests in Chat 2). |
| `CameraFit`, `ArenaController` | **Adapt** | `CameraFit`: orthographic size configurable (P19). `ArenaController`: wiring to the new adapters. |
| `PlayerController` (Rigidbody2D) | **Replace** with a new 3D physics adapter | Not a blind conversion (P34). Mover choice per P22. |
| `FixedTopDownCamera` | **Replace** | New overhead pose. |
| `PlayerAnimationBridge` | **Replace or adapt as a presentation adapter** | Facing becomes planar; stays safe without an Animator. |
| `FoundationSetup` (owner's edited copy) | **Replace (rewrite)** | URP 3D assets, 3D arena from primitives, Physics (3D) matrix, Quality mapping. Keep idempotency and the fail-loud, reload-by-GUID reference rules. |
| Tests that use Rigidbody2D or Physics2D (`PlayerControllerTests`, `PhysicsLayerMatrixTests`, `PlaceholderPlayerMoverTests`) | **Replace or remove** | Port the intent to 3D; keep pure-C# tests. |
| URP 2D renderer assets, `Light2D`, sprite placeholders, `PlaceholderPlayerMover`, `PlaceholderActorDefinition`, `ActorRuntimeState`, sorting layers | **Remove, after owner approval** | P29. |

New code introduced by M1 (names indicative): `GroundPlane` (pure), a 3D physics adapter for the player, an overhead camera component, a visual adapter for the `Visual` child.

## 3. In-place or fresh project

**Recommendation (Proposed): in-place migration on a branch**, because the foundation and player controller were accepted by the owner, most of the code is renderer-independent, and the pure-C# rules and their tests are meant to be preserved (P34). Switching rendering is done by creating new URP 3D assets and changing Graphics and Quality settings, not by recreating the project.

| | In-place | Fresh project |
|---|---|---|
| Keeps history, `.meta` GUIDs, tests, accepted code | Yes | Must be copied across |
| Risk of 2D leftovers (template packages, `UniversalRP2D` assets, Physics2D settings, sorting layers) | Real; handled by the audit and a removal step | Avoided from the start |
| Effort | Lower | Higher: recreate settings, asmdefs, packages, scenes |
| Rollback | Branch and the baseline tag | Original project untouched |

**Switch to a fresh project only if the audit shows** that unwinding the 2D template is costlier than starting clean (for example stubborn template packages or project settings, corrupt URP assets, or scene and asset references that cannot be rebuilt by `FoundationSetup`). In that case the trade-offs are written up and sent to the owner **before** any fresh project is created.

## 4. M1: migrate the foundation (code work; each step keeps the project compiling)

1. Branch from the baseline tag; record Unity version (6000.3.30f1) and the package list.
2. `GroundPlane` helpers (pure C#) with EditMode tests: planar to world and back, planar distance, ray-plane intersection with `Y = 0`.
3. Overhead camera (position (0, 20, 0), rotation (90, 0, 0)) with configurable orthographic size; adapt `CameraFit` and its tests.
4. URP Universal Renderer, Forward, with PC, Android and Web configurations and the Quality mapping; switch Graphics and Quality settings.
5. Physics (3D) layers and matrix via the physics API, with a self-check test (the Chat 1 matrix-bug lesson). Decide and record the Enemy x Enemy pair.
6. New 3D physics adapter for the player and a visual adapter; choose and justify the mover (P22); preserve the player rule classes. Verify dash stops at walls, no Y drift.
7. Rewrite `FoundationSetup` for a 3D arena built from primitives (floor, walls, obstacles), the 3D player with root and `Visual` child, light and shadows; idempotent, fail loudly naming any missing reference, reload by GUID before assigning references.
8. Port or replace tests; run all.
9. After owner approval, remove obsolete 2D assets and code (P29); re-run.
10. Update docs; report compile and test results with Console text and screenshots.

**Exit criteria:** compiles on 6000.3.30f1; migrated tests pass; Bootstrap to Menu to Arena play-through works with the overhead camera; owner reports results. Platform builds are not part of M1 and stay "Not yet verified".

**Known hazards:** Unity 6 API names written from memory (`Rigidbody.linearVelocity`, physics query signatures) need the first compile; scene references to assets failing to persist in saved scenes happened in Chat 2 (root cause unidentified); the owner's `FoundationSetup.cs` differs from the Chat 2 zip.

## 5. M2: 3D visual and performance feasibility prototype

**Contents (approved):** one player, one mutant enemy, one arena, basic movement, a fixed camera, lighting, shadows, collision and one combat interaction. It is a prototype, not the combat slice: the combat interaction is minimal (for example one projectile hit with damage applied through a single resolver call), and a decision is recorded afterwards on what is kept.

**Platforms:** Windows, Android and Web. Reference Android devices are **Unresolved**: the owner chooses and records the devices actually used.

**Measure and record (no budgets are invented):** frame rate against the goals (Windows 60 FPS, Android stable 30 FPS minimum, Web 30 FPS), frame time, draw calls, memory, build size and load time, on each platform, with the build and device named.

**Readability test:** can a player tell player, enemy, projectile, pickup and telegraph apart from the overhead view; are shadows and ground indicators sufficient; does silhouette-first design work. Record screenshots.

**Calibrate:** camera Orthographic Size and the reference area.

**Output:** a findings section in CHAT_PROGRESS.md and the decision records proposing values for the unresolved items. Only after M2 do full combat and enemy development resume.

## 6. Unresolved until validated (do not invent answers)

Exact model production pipeline and asset licensing; reference Android devices; final camera Orthographic Size; final enemy counts; final memory, triangle and draw-call budgets.

## 7. Verification status

| Item | Implemented | Compiled | Tested in Editor | Windows | Android | Web |
|---|---|---|---|---|---|---|
| Pre-migration gate (inspection, baseline commit, unity-mcp audit) | No | n/a | n/a | n/a | n/a | n/a |
| M1 foundation migration | No | No | No | No | No | No |
| M2 feasibility prototype | No | No | No | No | No | No |
