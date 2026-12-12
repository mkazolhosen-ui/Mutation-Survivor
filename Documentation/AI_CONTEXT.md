# AI Agent Context

## Project facts

Read README.md, PROJECT_BRIEF.md, GDD.md, and UNITY_BLUEPRINT.md before making changes. Confirmed architecture is Unity 6.3 LTS and C#. Do not use the legacy Vite, TypeScript, React, PixiJS, Canvas, Next.js, or Capacitor plan as the target architecture.

**Direction change (2026-12-09):** the approved target is now **2.5D**: URP Universal 3D Renderer, stylized 3D assets, fixed orthographic directly-overhead camera, XZ ground plane with Y vertical, Unity 3D Physics with planar constraints. Do not use the URP 2D Renderer, Physics2D, sprites or 2D lights in new work. UNITY_BLUEPRINT.md is the technical authority; the Chat 1 and Chat 2 source is still 2D until a migration chat converts it. Do not change the camera into an isometric, tilted or rotating camera.

## Scope and boundaries

The project is a reimagining, not a direct port. Preserve the established targets: 20 waves, four milestone bosses, 12 weapons, 8 mutations, 17 upgrades, 7 power-ups, fusion, enemy archetypes and elites, progression, rewards, combo, achievements, persistent statistics, audio, menus, HUD, settings, and mobile controls. Do not silently drop features or call proposed mechanics finalized. Tag unresolved mechanics Proposed or Pending.

This documentation task does not authorize gameplay implementation. Do not modify C# source or begin gameplay systems as part of a documentation-only request.

## Later engineering expectations

- Prefer native Unity APIs and keep dependencies minimal.
- Keep gameplay rules testable, data-driven, and independent of presentation where practical.
- Use ScriptableObjects for authorable definitions; keep mutable per-run state out of shared asset instances.
- Test platform-specific behavior on Windows and Android. Test Web early and record limitations.
- Treat old numerical values as unvalidated references.
- Record approved decision changes and rationale in TECHNICAL_DECISIONS.md.

**Migration rules (approved 2026-12-09):** follow MIGRATION_PLAN_2.5D.md. Preserve reusable pure-C# gameplay rules and tests; do not blindly convert `Rigidbody2D`, `Collider2D` or `Physics2D` code; write new 3D physics and presentation adapters; keep gameplay logic independent of models and animations. Do not invent triangle, draw-call or memory budgets, enemy counts, reference devices, the final Orthographic Size, or the model pipeline and licensing: they are unresolved. Do not remove `com.coplaydev.unity-mcp` before auditing its dependencies and references.
