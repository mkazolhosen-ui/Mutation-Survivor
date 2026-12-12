# Feature Reimagination Matrix

The legacy game supplies concepts and lessons. Reimagination retains player value while rebuilding behavior in Unity. **Retained scope** means it stays in the target; it does not freeze implementation details.

| Legacy concept | Rebuild treatment | Unity direction | Status |
|---|---|---|---|
| Arena survival shooter | Retain and reimagine | Unity scenes and C# gameplay systems | Confirmed |
| Camera and movement | Fixed top-down camera; manual movement | Fixed orthographic overhead camera, movement on the XZ plane, Input System, Unity 3D Physics with planar constraints | Confirmed (owner-approved 2026-12-09) |
| Combat | Hybrid auto target acquisition and optional manual aim | Input abstraction plus authored combat/content data | Confirmed |
| Characters / lab arena | Retain the biological-facility identity; presentation changed to stylized 3D (was hybrid pixel-art) | 3D meshes and materials, Animator, URP 3D lighting and shadows | Confirmed (owner-approved 2026-12-09) |
| 20-wave campaign | Retain | Wave content data and four boss milestones | Confirmed |
| 12 weapons | Retain concept target | ScriptableObject definitions; final roster details pending | Confirmed scope |
| 8 mutations, 17 upgrades, 7 power-ups | Retain concept targets | ScriptableObject catalogs; values and offer rules pending | Confirmed scope |
| Weapon fusion | Retain | Define recipes and ingredient rules before implementation | Confirmed scope; rules pending |
| Enemy archetypes and elites | Retain | Distinct readable roles, behaviors, and elite rules | Confirmed scope; roster pending |
| Four major bosses | Bosses on waves 5, 10, 15, 20 | Distinct authored encounters with telegraphs and rewards | Confirmed scope; designs pending |
| XP and upgrade progression | Retain | Data-driven thresholds and explicit choice flow | Confirmed scope; tuning pending |
| Combo and reward systems | Retain | Define scoring, timing, rewards, and feedback | Confirmed scope; rules pending |
| Achievements/statistics | Retain | Versioned persistent profile design, platform tested | Confirmed scope; schema pending |
| Props and hazards | Preserve as candidates, do not silently assume all ship | Unity 3D collision/trigger interactions on the XZ plane as appropriate | Proposed details |
| Menus, HUD, settings, audio, mobile controls | Retain | Unity UI and Input System, layouts tested on devices | Confirmed scope |
| Canvas procedural renderer | Replace with Unity URP 3D | URP Universal 3D Renderer, meshes, materials, lights, profiling | Superseded technology (revised 2026-12-09; previously URP 2D) |
| React + custom engine | Replace with Unity application/run architecture | C# runtime, scenes, ScriptableObjects, Unity services | Superseded technology |
| Browser + Capacitor delivery | Replace with Windows/Android primary builds; Web conditional | Native Unity build targets and early Web spike | Superseded plan |
| Platform performance goals | Windows 60 FPS, Android stable 30 FPS minimum, Web 30 FPS (initial) | Profile representative builds; no fixed triangle, draw-call or memory budgets before profiling | Goals approved 2026-12-09; budgets unresolved |
| 2.5D migration of the accepted 2D foundation | Preserve reusable pure-C# rules and tests; new 3D physics and presentation adapters | In-place migration preferred; plan in MIGRATION_PLAN_2.5D.md; M1 then M2 prototype | Approved plan; not started |
| Legacy code-specific defects | Do not port | Re-specify and verify desired player behavior | Reference only |

No feature row authorizes gameplay code changes during documentation-only work. See GDD.md for the retained feature inventory and pending decisions.

Revision 2026-12-09: rows for camera, characters/arena, props and the renderer were updated for the 2.5D direction. All scope rows are unchanged.
