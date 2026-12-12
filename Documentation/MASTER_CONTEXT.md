# Master Context

Mutation Survivor 2.0: top-down roguelike arena survival shooter in Unity 6.3 LTS / C#, **2.5D (stylized 3D, URP Universal 3D Renderer, fixed orthographic overhead camera, gameplay on the XZ plane, Y vertical, Unity 3D Physics)**, Windows + Android primary, Web conditional. Reimagining, not a port. Direction changed from 2D to 2.5D on 2026-12-09.

**Read first:** README.md (doc index) -> GDD.md (design authority) -> UNITY_BLUEPRINT.md (technical authority) -> ARCHITECTURE.md -> CHAT_PROGRESS.md (who did what, what is next) -> CHAT_HANDOVER.md.

**Document name mapping:** UNITY_TECHNICAL_BLUEPRINT = UNITY_BLUEPRINT.md; DEVELOPMENT_ROADMAP = CHAT_PROGRESS.md; FEATURE_INVENTORY = FEATURE_REIMAGINATION_MATRIX.md (legacy list: ORIGINAL_GAME_FEATURE_INVENTORY.md). UNITY_PROJECT_STRUCTURE and CODING_STANDARDS are folded into ARCHITECTURE.md until they need their own file.

**Status language:** Confirmed / Proposed / Pending / Reference. Legacy numbers are unvalidated.

**Current state (2026-12-09):** the Chat 1 foundation and Chat 2 player controller exist, were accepted by the owner on Unity 6000.3.30f1, and are **2D code** (Rigidbody2D, Physics2D, URP 2D Renderer, sprites) that has **not** been migrated to the 2.5D architecture. No combat is implemented. The 2.5D direction was **approved by the owner on 2026-12-09** and the documentation is migrated; code migration has not started. Plan: MIGRATION_PLAN_2.5D.md (pre-migration gate: inspect the 2D code, Git baseline, audit `com.coplaydev.unity-mcp`; then M1 migrate, then M2 feasibility prototype; combat resumes after M2). Read UNITY_BLUEPRINT.md (rewritten for 3D) and CHAT_PROGRESS.md (roadmap) first. Verification documents describe the 2D implementation. *History: 2026-12-06 foundation source was written but never compiled or run.*

**Coding rules (summary):** single responsibility; composition over inheritance; data in ScriptableObjects, runtime state in plain classes; no giant managers; no global mutable gameplay state; explicit dependencies; minimal allocations in gameplay loops; no third-party dependencies without a TECHNICAL_DECISIONS.md entry; never claim a platform works until a build was run on it.

**2.5D rules (2026-12-09):** gameplay logic is planar (XZ), Y is presentation; use `Rigidbody`/`Physics`, never 2D physics, in new code; actor prefab = physics Root + Visual child; no root motion; camera never tilts, rotates or follows; third-party models, tools or packages need a TECHNICAL_DECISIONS entry. Missing from the workspace during migration: README.md, PROJECT_DECISIONS.md, VISUAL_DESIGN.md, TECHNICAL_DECISIONS.md, the previous UNITY_BLUEPRINT.md (see CHAT_PROGRESS.md).

**Performance goals (approved 2026-12-09, to validate):** Windows 60 FPS, Android stable 30 FPS minimum, Web 30 FPS. No triangle, draw-call or memory budgets until profiling. Unresolved: model pipeline and licensing, reference Android devices, final Orthographic Size, final enemy counts, final budgets. Preserve pure-C# rules and their tests; never blindly convert 2D physics code.
