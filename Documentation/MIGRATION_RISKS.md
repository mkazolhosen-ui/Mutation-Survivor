# Rebuild Risks and Controls

This is a forward-looking Unity rebuild risk register. Legacy findings are recorded as lessons, not assumed implementation details.

| Risk | Why it matters | Control |
|---|---|---|
| Web target constraints surface late | Web graphics, memory, input, audio, and storage behavior may differ | Build an early Web compatibility spike; record supported browsers and feature limits before commitment |
| Android performance differs from editor | lights and shadows, skinned meshes, particles, transparent overdraw, physics, and many entities can stress mobile hardware (revised 2026-12-09 for 2.5D) | Define device matrix and budgets; profile release builds on representative devices |
| Scope reduced accidentally during vertical slice | Full feature targets are larger than an initial playable slice | Treat slice as sequencing only; retain the 20-wave, content-count, boss, and support-feature ledger in GDD |
| Mutable ScriptableObject runtime state | Shared asset mutation can leak state between runs or objects | Keep definition assets immutable during play; copy values into run-owned state |
| Physics callback order hides damage rules | Resulting damage can become order-dependent | Centralize damage resolution and test interaction order |
| Legacy numbers treated as validated | Existing values were not proven balanced | Mark numerical references as starting points; tune through playtests and device performance |
| Fusion becomes underspecified | Ingredients, duplicates, slots, and evolved forms affect player choices | Approve explicit recipes and consumption behavior before implementation |
| Distinct bosses become generic variants | Boss milestone identity and pacing would be lost | Author each of four encounters with distinct behaviors, phases, telegraphs, and rewards |
| Persistence differs by platform | Android lifecycle and Web storage have different failure modes | Version profile schema; test interruption, resume, corruption, reset, and per-platform storage |
| Feature parity assumed | APIs and player experience vary across native and Web | Maintain a platform compatibility table and verify each target independently |
| Unnecessary dependencies | Raises build, licensing, maintenance, and platform risks | Prefer Unity-native tools; document need and ownership for every external package |
| Overhead readability of 3D models (2.5D, 2026-12-09) | A straight-down orthographic view shows only model tops; enemies, projectiles and telegraphs may be hard to tell apart | Silhouette-first model design, colour-coded bases and rings, angled main light with shadows, ground-plane telegraphs, early readability test on target screens; camera decision is not reopened |
| 3D rendering cost on Android and Web | Shadows, skinned meshes, overdraw and shader variants cost more than 2D sprites | M2 feasibility prototype on Windows, Android and Web before content scale (goals: Windows 60 FPS, Android stable 30 FPS, Web 30 FPS); PC, Android and Web quality configurations; budgets set from measurements, none invented |
| 3D art pipeline cost and scope | Models, rigs and animations for 12 weapons, enemies, four bosses and effects are much larger than sprites; placeholder art may linger | Primitives as placeholders; decide art production approach and licensing early; record any asset or tool in TECHNICAL_DECISIONS.md |
| Unmigrated 2D code and tests | Chat 1 and 2 source, tests and URP assets assume 2D; mixing 2D and 3D physics causes silent failures | Follow MIGRATION_PLAN_2.5D.md: inspect the 2D code and make a Git baseline first, M1 and M2 before combat; never mix 2D and 3D physics; preserve pure-C# rules and tests, write new 3D adapters; re-verify on 6000.3.30f1 |
| 3D physics cost with many enemies | Many dynamic Rigidbodies and Enemy x Enemy contacts may exceed budgets | Steering and separation are the primary approach (approved), Enemy x Enemy contact expected off; stress test in M2; pooling; final enemy counts unresolved until measured |
| Y-axis creep | Y drifting into gameplay logic breaks planar assumptions and tests | Planar rules in pure C#, Y constraints on actors, any Y gameplay needs a decision entry |
| Documentation drift after direction change | Older documents and verification files still describe 2D | Banners on historical files, blueprint as authority, owner reconciles the five documents not available during migration |
| Kinematic movement without engine collision resolution | A kinematic mover can pass through walls or tunnel during dash if sweeps and depenetration are wrong | Choose and justify the mover in M1; tests for dash at walls, no tunnelling, no Y drift |
| Removing `com.coplaydev.unity-mcp` blindly | Hidden references or edits (for example to `FoundationSetup.cs`) could break the project | Audit manifest, lock file, asmdef and code references first; remove only in its own commit after build and tests pass |

## Legacy lessons

The original documentation and source review report stale feature claims, game rules split across large systems, unseeded randomness, mixed UI/rendering ownership, unclear content contracts, and incomplete platform validation. These are reasons to define clear owners and tests in the rebuild; they do not dictate a specific Unity implementation.

## Release evidence

Before a platform is called supported, retain build instructions, tested editor/runtime versions, hardware/browser details, test results, known limitations, and profiling measurements. A successful editor play session is not evidence of Android or Web compatibility.
