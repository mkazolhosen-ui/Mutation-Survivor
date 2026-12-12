# Unity Project Workstream Tracker

This replaces the former 12-chat web implementation sequence. Workstreams below are planning aids, not claims that implementation has started. Update status when work is explicitly underway.

| Workstream | Focus | Status |
|---|---|---|
| 1. Project foundation | Unity 6.3 project settings, Git conventions, build targets, early Web feasibility spike | Done on Unity 6.3 LTS (6000.3.30f1) per owner sign-off 2026-12-07; platform builds, Web spike and Git baseline still open |
| 2. Runtime foundation | Scene flow, run lifecycle, data validation, Input System actions | Partly covered by Chat 1 (bootstrap, scenes, state machine, events, input actions, data/validation pattern, pooling); run lifecycle and seeded RNG not started |
| M. 2.5D migration | M1: migrate the accepted 2D foundation (URP 3D, XZ plane, overhead camera, Physics 3D). M2: 3D visual and performance feasibility prototype on Windows, Android and Web | 2.5D direction approved by the owner and documentation migrated 2026-12-09 (see Chat 3 entry; plan in MIGRATION_PLAN_2.5D.md); pre-migration gate done 2026-12-10; **M1 compiled, ran and passed 94 EditMode and 22 PlayMode tests per owner 2026-12-11** (manual checklist, Windows build, Android and Web not reported); follow-up (input P47, 2D removal P46) implemented, unverified; M2 not started |
| 3. Player and combat | Manual movement, hybrid aiming, weapons, damage and physics | In progress: player movement, dash, manual-aim decision and touch input path done in Chat 2 (compiled and play-tested in Editor per owner, 2026-12-08; no device/build tests); weapons, auto-targeting, damage resolution not started. **Paused 2026-12-09** until workstream M is done (Chat 2 code is 2D); owner-selected combat defaults are recorded as P25/P30/P31 |
| 4. Enemies and waves | Archetypes, elites, spawning, 20-wave cadence | Not started |
| 5. Progression and content | XP, 17 upgrades, 8 mutations, 7 power-ups, fusion | Not started |
| 6. Boss encounters | Four milestone bosses, telegraphs, phases and rewards | Not started |
| 7. Presentation | Stylized 3D models, rigs and animation, VFX, lighting, audio, menus, HUD and settings (revised 2026-12-09; was hybrid art) | Not started |
| 8. Persistence and platform | Achievements, statistics, Android lifecycle, Windows/Android builds, Web validation | Not started |
| 9. QA and release | Unity Test Framework, device profiling, compatibility, release checklist | Not started |

No workstream should mark features complete without implementation and appropriate verification. Current active work is documentation migration; implementation status remains unreported.

**Update 2026-12-09:** the 2.5D documentation migration is complete (documentation only; no C# changed, no Unity project created). The implemented code is still 2D. Next active work: workstream M below.

## Roadmap (updated 2026-12-09 after owner approval; plan in MIGRATION_PLAN_2.5D.md)

**Pre-migration gate (owner and next chat, before any code change):** (1) inspect the entire existing 2D implementation and classify reusable code and code to replace; (2) create a Git baseline commit of the accepted 2D project (suggested tag `baseline-2d-accepted`, branch `m1-2.5d-migration`); (3) audit `com.coplaydev.unity-mcp` (manifest, lock file, asmdefs, code references, edits to `FoundationSetup.cs`) and do not remove it before checking dependencies and references; (4) the migration plan is documented. Housekeeping: attach the five documents not available to the migration chat (old `UNITY_BLUEPRINT.md`, `TECHNICAL_DECISIONS.md`, `README.md`, `PROJECT_DECISIONS.md`, `VISUAL_DESIGN.md`), archive the old Blueprint as `UNITY_BLUEPRINT_2D_LEGACY.md`, and append `TECHNICAL_DECISIONS_APPEND_2.5D.md` (P17 to P37) to `TECHNICAL_DECISIONS.md`.

**M1. Migrate the accepted 2D foundation to the 2.5D architecture (code):** in place if practical (otherwise explain trade-offs to the owner first); `GroundPlane` with tests; overhead camera with configurable orthographic size; URP Universal Renderer, Forward, with PC, Android and Web configurations; Physics (3D) layers and matrix with a self-check; new 3D physics and presentation adapters (no blind conversion of 2D code); rewrite `FoundationSetup`; preserve pure-C# rules and their tests; remove obsolete 2D assets only after owner approval. Exit: compiles and passes on 6000.3.30f1, owner play-through reported.

**M2. 3D visual and performance feasibility prototype on Windows, Android and Web:** one player, one mutant enemy, one arena, basic movement, fixed camera, lighting, shadows, collision and one combat interaction. Test readability and performance before scaling up. Goals to validate: Windows 60 FPS, Android stable 30 FPS minimum, Web 30 FPS. Calibrate the camera Orthographic Size. Record findings; no budgets are invented.

**After M2:** resume full combat and enemy development (workstreams 3 and 4) using the verified architecture and performance findings. The owner-selected combat defaults (P25, P30, P31) are reconfirmed in metres at that point.

**Unresolved until validated (do not invent):** model production pipeline and asset licensing; reference Android devices; final camera Orthographic Size; final enemy counts; final memory, triangle and draw-call budgets.

**Workstreams 5 to 9:** as in the table above; workstream 7 now includes the 3D art production pipeline (Unresolved).

## Chat log

### Chat 1 — Lead Unity Architect & Project Foundation (workstream 1) — 2026-12-06

**Status:** In progress. Foundation source files exist in `MutationSurvivor/` but have NOT been compiled, run or tested (no Unity Editor available). Owner chose option (a): text-file generation + Editor setup script. Git initialized, no commit.

**Completed:**
- Foundation source written (bootstrap, state machine, events, input, camera, data patterns, pooling, placeholder player, HUD), `FoundationSetup` editor tool, EditMode/PlayMode tests, docs (ARCHITECTURE, FOUNDATION_VERIFICATION, CHAT_HANDOVER, PROGRESS_LOG, MASTER_CONTEXT). Status per item: Implemented only.

**Completed earlier (inspection):**
- Read all 15 documentation files supplied (README, PROJECT_BRIEF, PROJECT_DECISIONS, GDD, UNITY_BLUEPRINT, GAMEPLAY_SYSTEMS, BALANCE, VISUAL_DESIGN, TECHNICAL_DECISIONS, MIGRATION_RISKS, FEATURE_REIMAGINATION_MATRIX, AI_CONTEXT, both ORIGINAL_GAME_* reviews, this tracker).
- Environment check: Unity Editor not found; `dotnet` not found; Git 2.43 installed but working directory is not a repository.

**Document mapping (prompt name → actual file):** UNITY_TECHNICAL_BLUEPRINT.md → UNITY_BLUEPRINT.md (technical authority); GDD.md → GDD.md (design authority); DEVELOPMENT_ROADMAP.md → this tracker; FEATURE_INVENTORY.md → FEATURE_REIMAGINATION_MATRIX.md (legacy list is ORIGINAL_GAME_FEATURE_INVENTORY.md). Created by Chat 1: MASTER_CONTEXT.md, ARCHITECTURE.md (also covers project structure and coding rules), PROGRESS_LOG.md, CHAT_HANDOVER.md, FOUNDATION_VERIFICATION.md. Still absent: AI_DEVELOPMENT_WORKFLOW.md (AI_CONTEXT.md covers it for now).

**Conflicts / gaps found:**
- Folder layout: prompt suggests `Assets/Scripts/...`; UNITY_BLUEPRINT proposes `Assets/Game/...` with `Tests` inside it. Proposed resolution: follow the Blueprint (`Assets/Game/`).
- Orientation, aspect ratio, performance budgets, reference devices, simulation tick/physics ownership, assembly boundaries are all Pending in the docs; the prompt assumes orientation is approved in the GDD — it is not.
- Prompt's state list (Main Menu, Playing, Paused, Upgrade Selection, Game Over) vs Blueprint (also Victory, Results): proposed to include Victory/Results as states.
- Scene list: prompt (Bootstrap, MainMenu, Gameplay) vs Blueprint (Bootstrap, Menu, Arena, Results): proposed Bootstrap, Menu, Arena for now.

**Outstanding / blockers:**
- Unity 6.3 LTS is unavailable here, so project files, scenes and builds cannot be generated or verified in this environment.
- Owner decisions still open: orientation/aspect (landscape 16:9 assumed), Blueprint folder layout (assumed), Victory state.
- Owner must run FOUNDATION_VERIFICATION.md and report compile errors/test results.

**Owner report (2026-12-06 23:48):** screenshots show a fresh Unity 6000.4.3f1 2D URP template project (SampleScene, Renderer2D/UniversalRP assets, Input System, URP, Test Framework present). Foundation files were not yet in it, so compile status is still unknown. Console shows only Unity AI Assistant `NoSubscription` messages (unrelated). Editor version differs from approved 6.3 LTS (see TECHNICAL_DECISIONS P10).

**Update 2026-12-07 00:02:** owner reports no compile errors on 6000.4.3f1.

**Update 2026-12-07 00:24:** Foundation Setup ran; EditMode 23/23 and PlayMode 6/6 pass; pause/resume, debug states and collision confirmed manually.

**Not done:** Windows/Android/Web builds, Restart/Main Menu and extra aspect-ratio checks, Git baseline commit in the owner's project, resolution of P10 (Unity 6.4 vs approved 6.3 LTS) and orientation.

**Next chat:** Player Controller and Controls (workstream 3 start), only after the owner reports a clean compile and passing foundation tests; otherwise a Chat 1 follow-up fixes errors. See CHAT_HANDOVER.md.

**Final update 2026-12-07 14:17 (Chat 1 closed):** foundation accepted by the owner on Unity 6000.3.30f1 (P10 resolved). Fixes made after first run: URP 2D type lookup via reflection, shared GUI scaling, collision matrix via Physics2D API with new tests.
**Handover:** next chat is Player Controller and Controls (workstream 3). Read CHAT_HANDOVER.md first.
**Open:** Windows/Android/Web builds, Git baseline commit, orientation decision, mouse/touch input checks, remaining aspect-ratio checks.

### Chat 2 — Player Controller and Controls (workstream 3, first part) — 2026-12-07/08

**Responsibility:** movement, dash, collision via Rigidbody2D, keyboard/mouse, touch input path (no UI), animation hooks, replace the placeholder player.

**Status:** Closed 2026-12-08. Owner reports it compiles on 6000.3.30f1, all tests pass and the Bootstrap play-through works without errors (owner statement; counts not itemized). Not verified: touch on a device, Windows/Android/Web builds, animation, mouse-aim feel in detail.

**Completed:** read all docs and supplied sources; asked the five design questions (owner picked the recommended defaults); implemented `PlayerDefinition`, `PlayerRuntimeState`, `PlayerMovementModel`, `DashController`, `AimController`, `PlayerController`, `PlayerAnimationBridge`, `TouchPlayerInput`, `CompositePlayerInput`, `IPlayerInput.AimDirection`; updated `ArenaController` and `FoundationSetup`; wrote 39 EditMode + 8 PlayMode tests; docs (ARCHITECTURE, TECHNICAL_DECISIONS P11-P16, PROGRESS_LOG, CHAT_HANDOVER, PLAYER_VERIFICATION).

**Incomplete:** compilation and all testing; touch UI; animation art/Animator; removal of placeholder classes (blocked on unseen `GameConfig`/`DefinitionBase`); no `.inputactions` change was needed.

**Issues:** Dash Glands mutation conflicts with baseline dash (owner decision needed); touch pointer events can engage manual aim while using a stick (touch UI milestone); `DefinitionBase.Validate`/`Id` signature assumed.

**Dependencies:** next chat continues workstream 3 (weapons, hybrid aiming/auto-targeting, damage resolution). Prerequisite met per owner. See CHAT_HANDOVER.md.

### Chat 3 — Combat kickoff, redirected to 2.5D Architecture Migration (documentation only) — 2026-12-08/09

**Responsibility:** started as workstream 3 part 2 (weapons, auto-targeting, damage). On 2026-12-09 the owner changed the visual and technical direction to 2.5D and redirected the chat to a documentation-only migration.

**Completed (combat kickoff, 2026-12-08):** read all supplied documents; reported findings and conflicts; asked the six design questions; owner chose the recommended defaults: nearest in range without line of sight; fire at the auto-target only if one exists, manual aim always fires, touch right stick aims and fires; damage order invulnerability > armour % > shield > HP with post-hit invulnerability and starting HP 100; data-driven Pistol with a behaviour hook; player death requests GameOver through `GameStateMachine`; Dash Glands becomes a dash cooldown or charge upgrade. Recorded as Proposed in P25, P30, P31. **No combat code or documents were produced.**

**Completed (migration, 2026-12-09):** rewrote `UNITY_BLUEPRINT.md` for URP 3D (new file; the previous Blueprint was not available); updated `GDD.md`, `PROJECT_BRIEF.md`, `MASTER_CONTEXT.md`, `AI_CONTEXT.md`, `ARCHITECTURE.md` (banner and impact map), `GAMEPLAY_SYSTEMS.md`, `BALANCE.md`, `FEATURE_REIMAGINATION_MATRIX.md`, `MIGRATION_RISKS.md`, this tracker (roadmap and workstream M), `CHAT_HANDOVER.md`, `PROGRESS_LOG.md`; added 2.5D notices to `FOUNDATION_VERIFICATION.md`, `PLAYER_VERIFICATION.md` and `FIRST_CHAT_PROMPT.md`; produced `TECHNICAL_DECISIONS_APPEND_2.5D.md` (P17 to P37) to append to the owner's `TECHNICAL_DECISIONS.md`. Original text was preserved; changes are additive or marked.

**Not done / not verified:** no C# modified, no Unity project created, nothing compiled or tested. Documents not available and therefore not updated: `README.md`, `PROJECT_DECISIONS.md`, `VISUAL_DESIGN.md`, `TECHNICAL_DECISIONS.md` (addendum supplied instead). Cross-references between the delivered documents were checked by script; links to the unavailable documents could not be checked.

**Update 2026-12-09 (owner approval):** the owner approved the 2.5D architecture (19 decisions: P17 to P24, P26 to P28 and refinements, recorded as Approved in P17 to P37), set initial performance goals (Windows 60 FPS, Android stable 30 FPS minimum, Web 30 FPS; goals to validate), approved the migration strategy (inspect, Git baseline, unity-mcp audit, documented plan, in-place preferred) and the revised roadmap (M1 migrate, M2 prototype, then combat). Documents updated again: UNITY_BLUEPRINT.md (second revision; the placeholder triangle budgets from the first revision were removed), TECHNICAL_DECISIONS_APPEND_2.5D.md, GDD, ARCHITECTURE impact map, GAMEPLAY_SYSTEMS, BALANCE, FEATURE_REIMAGINATION_MATRIX, MIGRATION_RISKS, MASTER_CONTEXT, AI_CONTEXT, PROJECT_BRIEF; new file MIGRATION_PLAN_2.5D.md. Still no C# changed and nothing compiled. The 2D source was not supplied, so the reuse classification is an expectation until the audit.

**Next:** pre-migration gate, then M1 (see Roadmap and MIGRATION_PLAN_2.5D.md). Read CHAT_HANDOVER.md first.

### Chat 4 — Pre-migration gate and M1 (2D foundation to 2.5D) — 2026-12-09

**Responsibility:** Phase A (audit of the 2D implementation, Git baseline check, `com.coplaydev.unity-mcp` audit, in-place versus fresh recommendation), then Phase B (M1 code migration).

**Update 2026-12-10 (Phase A report delivered, owner decisions pending):** the owner supplied `Assets.zip`, `ProjectSettings.zip`, `manifest.json`, `packages-lock.json` and the missing documents. The audit is in `PHASE_A_AUDIT.md`. Findings: 42 C# files; 2D coupling confined to 7 files, 1 scene (Arena) and 4 settings assets; all pure-rule classes and tests have no 2D references; test baseline EditMode 70 and PlayMode 14 by attribute count (matches Chat 2's prediction, not itemised by the owner); active render pipeline is the setup-created `UniversalRP2D.asset`; Physics (3D) untouched; `PlatformSettings` still sets 60 fps on Android (conflicts with P32); `com.coplaydev.unity-mcp` is a floating `#main` git dependency (lock pins `81542a7e`), nothing depends on it, nothing in the project references it, `FoundationSetup.cs` carries edits Chat 2 did not write (authorship unproven, Chat 2 copy not supplied). Recommendation: in-place migration. **Not verified:** Git baseline (tag `baseline-2d-accepted`, branch `m1-2.5d-migration`), contents of the unity-mcp package. **No code written; nothing compiled or tested.** Next: owner confirms the Git baseline, decides the unity-mcp disposition and approves the M1 design; then Phase B.

**Update 2026-12-11 (M1 implemented, unverified):** owner confirmed the Git baseline, chose keep, document and pin for unity-mcp (P43) and approved the M1 design (P38). Delivered the M1 file set, updated docs (TECHNICAL_DECISIONS P17 to P46 merged, ARCHITECTURE as-built section, PROGRESS_LOG, CHAT_HANDOVER) and `MIGRATION_VERIFICATION.md`. **Status: Implemented. Compiled: no. Tested in Editor: no. Windows, Android, Web: no.** Obsolete 2D assets are intentionally still present until the owner approves removal. Next: owner runs the verification steps and reports; then M2.


**Update 2026-12-11 (M1 verified by owner, follow-up implemented):** the owner reports M1 compiled and ran in the Editor, EditMode 94/94 and PlayMode 22/22 passed; manual checklist details not yet reported. Windows build, Android, Web: not tested. Follow-up implemented as source, not compiled or tested: Brotato-style input (P47) and obsolete 2D asset removal (P46). Expected EditMode 100, PlayMode 20.

**Update 2026-12-12 (M1 and follow-up verified in the Editor):** owner reports all tests pass and the play-through is fine. Status: Implemented, Compiled and Tested in Editor (per owner). Windows build, Android, Web: not verified. Workstream M: M1 done; M2 (3D visual and performance feasibility prototype) is next. Ready for the owner to commit on `m1-2.5d-migration`.
