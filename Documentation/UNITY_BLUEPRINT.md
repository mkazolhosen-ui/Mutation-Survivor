# Unity Technical Blueprint (2.5D, URP 3D)

**Revision:** 2026-12-09 (second revision, after owner approval). This file is the **technical authority**. GDD.md remains the design authority.
**Status language:** *Approved* = decided by the owner on 2026-12-09. *Confirmed* = approved earlier. *Proposed* = recommended here, not yet approved. *Pending* = undecided. *Unresolved* = deliberately left open until validated; do not invent an answer. Numbers marked Proposed are placeholders, not balance and not validated budgets.
**Implementation status:** this document describes the **target**. Nothing in it has been implemented, compiled or tested. The source that exists today (Chat 1 foundation, Chat 2 player controller) is **2D** (Rigidbody2D, Physics2D, URP 2D Renderer, 2D lights, sprites) and has not been migrated. The migration plan is MIGRATION_PLAN_2.5D.md.

> **Provenance warning:** the previous 2D `UNITY_BLUEPRINT.md` was not available when this rewrite was made. This version was reconstructed from ARCHITECTURE.md, GAMEPLAY_SYSTEMS.md, CHAT_PROGRESS.md, MIGRATION_RISKS.md and the legacy architecture review. The owner should archive the old file as `UNITY_BLUEPRINT_2D_LEGACY.md` (do not delete it), compare it with this one, and port any 2D-independent section that was missed (assembly plan, Results scene, save-system notes, and so on).

---

## 1. Approved direction (owner, 2026-12-09)

| Area | Decision |
|---|---|
| Engine / language | Unity 6.3 LTS (6000.3.x), C# |
| Rendering | URP **Universal Renderer**, **Forward** rendering initially; PC, Android and Web quality configurations |
| Game type | Stylized 2.5D top-down arena survival shooter (P17) |
| World | Fully 3D characters, enemies, bosses, weapons, environments and effects |
| Camera | Fixed, orthographic, directly overhead at (0, 20, 0), rotation (90, 0, 0). No following, tilting or rotation. Orthographic Size configurable, calibrated through the visual prototype |
| Gameplay space | Primarily the **XZ ground plane**; **Y is vertical and presentation-only initially** |
| Physics | Unity **3D** Physics only, never mixed with 2D; gravity-disabled, planar-constrained actors |
| Input / data | Unity Input System; ScriptableObjects (immutable definitions) plus plain C# runtime state |
| Platforms | Windows and Android primary; Web conditional |
| Performance goals | Windows 60 FPS; Android stable 30 FPS initial minimum; Web 30 FPS initial. Goals to validate, not guarantees |

Unchanged from earlier approvals: the gameplay scope in GDD.md, manual movement, hybrid targeting and manual aim, Git, Unity Test Framework, and no third-party dependency without a TECHNICAL_DECISIONS entry.

## 2. Coordinate system and the ground plane (Approved)

- World axes: **X = screen right, Z = screen up, Y = vertical** (up out of the ground, toward the camera). The ground is the plane **Y = 0**. Every gameplay actor's pivot sits on it (feet at Y = 0).
- **Scale:** 1 Unity unit = 1 metre. Speeds are units/s, radii and ranges are units, times are seconds. Legacy pixel values are references only and are **not** converted.
- **Gameplay rule representation:** pure-C# rules use `Vector2` where **`x` is world X and `y` is world Z**. A `GroundPlane` helper converts between gameplay coordinates and Unity world coordinates: `ToWorld(Vector2 planar, float y = 0)`, `ToPlanar(Vector3 world)`, planar distance (ignores Y), and ray-plane intersection with `Y = 0`. It is static and side-effect free. Only MonoBehaviour adapters convert. Variables holding planar vectors carry a `Planar` suffix where ambiguity is possible (the x/y versus X/Z confusion is the known risk).
- Mapping from the 2D code: a 2D point `(x, y)` becomes `(x, 0, y)`.
- **Y is presentation-only initially (Approved).** Gameplay logic (movement, targeting distance, area checks, damage radius) is planar and does not depend on vertical movement. Y carries model height, projectile height, hover and jump visuals, effects. Presentation height lives on a visual child, never on the physics body. Making Y a gameplay dimension (flying enemies passing over obstacles, height-blocked projectiles) would need a new decision entry.
- Aim: the pointer is converted with a camera ray intersected with `Y = 0` (pure math, no physics query). `ManualAimWorldPoint` is a planar point.

## 3. Camera (Approved)

- **Fixed orthographic camera at (0, 20, 0), rotation (90, 0, 0), looking straight down.** Screen up = +Z, screen right = +X. It never follows, tilts, yaws or rotates. The decision is not isometric and must not become isometric. An optional transient shake is a position offset in the XZ plane only (no rotation shake).
- **Orthographic Size is configurable** (a field in configuration data, not a constant) and is **calibrated through the M2 visual prototype**. The final value is **Unresolved**. Near and far clip planes (placeholders: 0.3 and 60) are Proposed and only need to enclose the ground and the tallest object.
- `CameraFit` carries over in spirit: it picks the orthographic size so that a configured **reference area** stays fully visible (starting point from Chat 1, Proposed: 20 x 11.25 units on XZ, 16:9); wider screens show extra width, narrower show extra height. Reference area and orientation (landscape assumed) stay Pending until the prototype.
- Because the camera looks straight down, the player sees mostly model tops. Depth and readability come from shadows, lighting, silhouette-first design, colour-coded ground indicators and ground-plane telegraphs (section 5).
- World and UI stay separate. UI is never rendered by the world camera: Screen Space Overlay Canvas (IMGUI is only a placeholder). World-anchored UI (health bars, damage numbers) approach is Pending.

## 4. Rendering (URP Universal Renderer)

- **Renderer (Approved):** URP Universal Renderer, **Forward** initially. Forward+ is a later evaluation (Pending). The 2D Renderer, 2D lights and `Light2D` are obsolete in the target.
- **Quality configurations (Approved):** separate PC, Android and Web configurations (URP pipeline asset plus renderer asset each), mapped to Quality levels. Asset names are Proposed: `UniversalRP3D_PC`, `UniversalRP3D_Android`, `UniversalRP3D_Web`. They differ only in shadows, MSAA, render scale and post-processing; values are set from profiling, not invented here.
- **Lighting and shadows (Proposed, P21):** one angled main directional light with shadows (single cascade is enough for a fixed orthographic view), so that vertical shape casts readable shadows onto the ground; a small number of additional lights without shadows on Android and Web; light caps, shadow resolution and distance are set per configuration after profiling. Baked versus real-time arena lighting is Pending (lightmaps cost build size and memory, especially on Web).
- **Materials and shaders:** URP Lit, Simple Lit and Unlit baseline; custom stylized shaders via Shader Graph only after confirming it is available in the project and recording the need. SRP Batcher compatible shaders; shared materials or GPU instancing for repeated meshes; avoid large transparent overdraw.
- **Post-processing:** minimal and optional (light bloom and colour grading at most on PC; reduced or off on Android and Web). No SSAO, depth-of-field or motion blur initially. Do not enable the depth or opaque texture unless a feature requires it.
- **Anti-aliasing:** per configuration (Pending).
- **Sorting:** the depth buffer orders 3D meshes; the 8 Chat 1 sorting layers are not used by them. Keep-or-remove is Pending. Transparent effects order by render queue.
- **LOD:** not planned initially (constant on-screen size under a fixed orthographic camera); revisit only if profiling shows a need.

## 5. Art pipeline: models, materials, animation, VFX

- **Design rules (Approved):** silhouette-first character and enemy design; shadows, colour-coded ground indicators (for example enemy class, elite, boss) and ground-plane telegraphs for readability; consistent model scale and asset conventions. Projectiles, pickups and telegraphs use distinct shapes and bright or emissive colours and are never hidden under tall models. VISUAL_DESIGN.md must be updated to match (not available during migration).
- **Asset conventions (Proposed, to be finalised before the first real model):** pivot at the feet, +Z forward in rest pose, 1 unit = 1 metre, scale 1, consistent naming and import settings, small shared atlases or palette textures. Texture compression per platform is Pending.
- **Production pipeline and licensing: Unresolved.** Until decided, gameplay and prototypes use Unity primitives (capsule, cube, sphere) with simple materials. No third-party or generated asset enters the project without a TECHNICAL_DECISIONS entry covering source and licence.
- **Budgets: Unresolved.** No triangle, bone, draw-call, particle or memory budgets are set. They are determined after profiling representative builds (M2).
- **Actor prefab structure (Approved):** `Root` (physics body, collider, controller adapter, references to definition and runtime state) plus a separate `Visual` child (model, Animator, presentation-only rotation toward facing and height offsets) plus optional anchors (muzzle, hit point, VFX attach points).
- **Animation:** Unity Animator, generic rigs preferred (humanoid only if retargeting is needed). **No root motion initially (Approved):** movement authority is physics and `FixedUpdate`. Animation drives visuals only; gameplay timing (hits, telegraph windows, boss phases) is data and logic driven and never an animation event that applies damage. `PlayerAnimationBridge` sets parameters from state and degrades safely; its facing parameters become planar facing. Animation cost at high enemy counts is Pending.
- **VFX (Approved):** Unity Particle System with URP particle shaders and lightweight effects, pooled through `ComponentPool<T>`. **VFX Graph is avoided initially.** Effects must never obscure threat information. Any time-scale effect (hit-stop) must go through `TimeScaleController` (design Pending).
- Gameplay logic stays independent of 3D models and animations (Approved).

## 6. Physics and collision (Unity 3D Physics only, Approved)

- Only 3D physics is used. `Rigidbody2D`, `Collider2D`, `Physics2D` and the Physics2D matrix are obsolete and must never be mixed with 3D components. 2D implementations are **not blindly converted**: new 3D physics adapters are written (see section 15).
- **Planar actor physics (Approved):** gravity disabled; Y position and rotation constrained so that actors stay on `Y = 0`; facing is applied to the visual child. **Kinematic movement is preferred for controlled actors where appropriate (Approved).** The exact mover (kinematic body with swept collision and depenetration, or a constrained dynamic body driven by velocity) is chosen and justified in M1 and must be tested (dash stops at walls, no tunnelling, no Y drift). Movement and physics run in `FixedUpdate`, never `Transform.Translate`.
- **Colliders:** capsule or sphere for actors, sized in metres from definitions; box or primitive colliders for walls and obstacles; no mesh colliders on moving or numerous objects. Projectiles use a small sphere radius from the weapon definition.
- **Layers (carried over, slots 6 to 12):** Player, Enemy, PlayerProjectile, EnemyProjectile, Pickup, World, Hazard. The **Physics (3D)** matrix is set through the physics API (`Physics.IgnoreLayerCollision`) with a self-check test (the Chat 1 matrix-bug lesson). Carried-over matrix (Proposed): Player x {Enemy, EnemyProjectile, Pickup, World, Hazard}; Enemy x {Enemy, PlayerProjectile, World, Hazard}; PlayerProjectile x {World}; EnemyProjectile x {World}. Because enemies primarily use steering and separation (section 7), the Enemy x Enemy pair is expected to be disabled in the 3D matrix; M1 decides and records it. A `Ground` layer is added only if a physics floor is needed (it is not for aiming).
- **Fixed timestep:** keep the Unity default 0.02 s until profiled (Pending).
- **Callbacks request, the resolver decides:** collision or trigger callbacks only enqueue a damage request. A single damage resolver applies invulnerability, mitigation, shield, health, death and feedback in one defined order.
- **Queries (Approved):** non-allocating physics queries (`OverlapSphereNonAlloc`, `SphereCastNonAlloc`, `RaycastNonAlloc` with preallocated buffers and layer masks) for targeting and suitable combat detection, filtered by **planar** distance. Verify exact API names against 6000.3 on first compile.
- **Fast projectiles (Approved):** pooled projectiles move in `FixedUpdate` and use a swept sphere cast per step to avoid tunnelling; hits enqueue damage requests. Presentation height, pierce, lifetime and range come from definition data. Details are validated in the M2 prototype.
- **Knockback and dash:** planar only; dash stops at walls.

## 7. Gameplay architecture on the plane

- **Player:** `PlayerController` becomes a thin adapter over the chosen 3D mover. Rule classes (acceleration, dash timing, aim decision) stay plain C# on planar `Vector2` and are preserved where practical along with their tests. `PlayerRuntimeState` keeps its meaning (`IsManualAim`, `ManualAimDirection`, `ManualAimWorldPoint`, `Facing`, `IsInvulnerable`, `IsDashing`), all planar.
- **Targeting (owner-selected Chat 3 defaults, Proposed, P25; reconfirm in metres):** retarget interval (placeholder 0.15 s) rather than every frame; eligibility is living and within weapon range by planar distance; priority is nearest; ties go to the lowest instance id; keep the current target until it dies or leaves range; no line of sight. Queries are non-allocating physics queries or an enemy registry owned by the spawning system (decided by profiling). Targeting never reads devices.
- **Firing (Proposed, owner-selected):** without manual aim, fire at the auto-target only if one exists; with manual aim, fire along `ManualAimDirection` even without a target; touch right stick aims and fires while held.
- **Enemy movement (Approved):** enemies primarily use **steering and separation**, not expensive physical collision resolution between every enemy. Obstacle avoidance is simple. No NavMesh by default (Proposed; the AI Navigation package would need its own decision entry). Final enemy counts are **Unresolved** and set after profiling.
- **Damage resolver (owner-selected, Proposed, P31):** invulnerability (dash flag, then post-hit invulnerability), armour percentage (legacy cap 70%), shield, health; health floors at 0; death fires once; player death raises an event and the arena composition root requests `GameOver` through `GameStateMachine`. Numbers are placeholders.
- **Weapons:** `WeaponDefinition` (immutable ScriptableObject) plus a small behaviour hook so the 12 concepts are data plus small behaviours. Starter Pistol stats from Chat 3 are placeholders in P31.
- **Dash Glands (owner decision from Chat 3, Proposed, P30):** a dash cooldown or charge upgrade; baseline dash unchanged.

## 8. Retained foundation (unchanged by the direction change)

Bootstrap scene and `AppContext` (the only static, composition roots only); `GameStateMachine` (pure C#) and `TimeScaleController` as the single freeze authority; `SceneLoader`; `EventChannel<T>` owner-held channels, no static buses; definitions as immutable ScriptableObjects with stable `Id` and `Validate`, runtime state in plain classes copied from definitions; `ComponentPool<T>` for projectiles, enemies, particles, damage numbers; one runtime assembly until splitting is justified; no giant managers, no global mutable gameplay state, minimal allocation in `Update` and `FixedUpdate`. Run-owned seeded randomness and a fixed-step simulation remain goals (not yet built).

## 9. Input

Unchanged: gameplay sees `IPlayerInput` only. `AimScreenPosition` is converted to a planar world point by ray-plane intersection with `Y = 0` using the game camera. The Chat 2 touch gap (pointer events from a finger on a virtual stick) still applies to the touch UI milestone.

## 10. Project folder structure (Proposed, update of the ARCHITECTURE.md layout)

```
Assets/Game/
  Scripts/                asmdef MutationSurvivor.Game
    App/  Input/ (namespace MutationSurvivor.Inputs)  Content/  UI/  Platform/  Utilities/  (as before)
    Gameplay/
      Planar/             GroundPlane and planar math helpers (pure C#)
      Player/  Combat/  Weapons/  Enemies/  Bosses/  Waves/  (created when each module is built)
    Physics3D/            3D physics adapters (movers, queries, projectile sweeps)
    Presentation/         Overhead camera, CameraFit, visual and animation adapters, VFX controllers
  Editor/                 asmdef MutationSurvivor.Editor, FoundationSetup (idempotent)
  Art/                    Models/  Materials/  Textures/  Animations/  VFX/  Environments/   (created with the first real asset)
  Content/                Config/ Actors/ Weapons/ ...  (definition assets)
  Prefabs/                Actors/ Projectiles/ VFX/ Environment/
  Settings/               URP/ (3D renderer and PC, Android, Web configurations)  Input/
  Scenes/                 Bootstrap/ Menu/ Arena/ (Results later)  plus a prototype scene for M2
  Tests/                  EditMode/  PlayMode/
Documentation/
```
Folders are created when their module is introduced. `Art/Placeholder` (2D sprites) is obsolete; 3D placeholders are primitives with materials under `Art/Materials`.

## 11. C# conventions (additions for 3D)

1. Use `Rigidbody`, `Collider`, `Physics`, `OnTriggerEnter(Collider)`. Never use `Rigidbody2D`, `Collider2D`, `Physics2D` or `SpriteRenderer` in new gameplay code. Do not mechanically convert 2D code.
2. Rules are planar and testable: `Vector2` planar in pure C#, `Vector3` only in adapters and presentation. Convert only through `GroundPlane`.
3. Physics adapters and presentation adapters are separate classes; rules know about neither.
4. Gameplay position comes from the physics root; presentation offsets live on the `Visual` child.
5. Movement and physics only in `FixedUpdate`; input polling in `Update`.
6. No allocation in `Update` and `FixedUpdate`: preallocated query buffers, pooled objects, no LINQ, no per-frame string work.
7. Dependencies via `Initialize(...)`; `AppContext.Current` only in composition roots; callbacks request, the resolver applies.
8. Units live in names or tooltips (`rangeUnits`, `speedUnitsPerSecond`).
9. Unity 6 API names written from memory are marked "not compiled" until the owner reports a compile.

## 12. Platform and performance

| Target | Goal (to validate, not a guarantee) | Notes |
|---|---|---|
| Windows | **60 FPS** | PC quality configuration; windowed 1280x720 resizable default; keyboard and mouse. |
| Android | **Stable 30 FPS** as the initial minimum | Android quality configuration; IL2CPP, ARM64, landscape assumed (orientation Pending). Graphics API (Vulkan with GLES3 fallback or other) is Pending and needs device tests. **Reference Android devices: Unresolved.** The Chat 1 "60 fps target (Proposed)" is superseded by this goal; 60 FPS on Android is not required. |
| Web | **30 FPS** initial target | Conditional target. WebGL2 assumed, WebGPU not assumed. No compute shaders or VFX Graph. Memory, shader variants and texture size are tighter. Not attempted yet. |

- **No fixed triangle, draw-call or memory budgets are set.** They are Unresolved until representative builds are profiled. Final enemy counts, entity counts and particle limits are likewise Unresolved.
- The M2 prototype (section 15) is the first measurement. Mark a platform verified only after a build was run on it.

## 13. Testing

Plain-C# rule tests (EditMode): planar conversion, movement, dash, aim decision, target selection, damage order, fire timing, definition validation. PlayMode: Physics (3D) layer matrix self-check, actors stay at Y = 0, wall stops, no tunnelling for fast projectiles, projectile hits, invulnerability, death event, pause freeze. Pure-C# tests from the 2D implementation are preserved where practical. Tests for the 2.5D target are not written yet; existing tests cover the 2D code.

## 14. Dependencies

No new packages are required beyond URP's 3D renderer. Shader Graph (confirm availability), AI Navigation, Cinemachine, VFX Graph (avoided) and any asset-store model or tool are not adopted; each needs a TECHNICAL_DECISIONS entry. The owner's project contains `com.coplaydev.unity-mcp` with no entry: it is to be **audited for dependencies and references and documented or removed only after that audit** (MIGRATION_PLAN_2.5D.md); it is not depended on.

## 15. Migration and roadmap summary (details in MIGRATION_PLAN_2.5D.md)

Approved strategy: inspect the whole existing 2D implementation; identify reusable code and code to replace; create a Git baseline commit; audit the unity-mcp package (no removal without checking dependencies and references); document the plan; prefer **in-place** migration if practical, and if a fresh project is technically cleaner, explain the trade-offs before proceeding.

| Item | Expected fate (to be confirmed by the audit) |
|---|---|
| State machine, time scale, events, app context, scene loader, pooling, definition base, config, input interface and input classes, GUI scale, platform settings | Keep; review for 2D references and the Android frame-rate setting. |
| Movement model, dash controller, aim controller, runtime state, player definition | Preserve as planar rules with their tests; adapt only where they touch 2D types. |
| `PlayerController` (Rigidbody2D), `FixedTopDownCamera`, `FoundationSetup`, `PlayerAnimationBridge`, 2D-dependent tests | Replace with new 3D physics and presentation adapters (not blind conversion). |
| URP 2D renderer assets, `Light2D`, Physics2D matrix, sprite placeholders, placeholder mover, placeholder definition classes | Obsolete; remove only after owner approval. |

**M1:** migrate the accepted 2D foundation to this architecture. **M2:** build a 3D visual and performance feasibility prototype on Windows, Android and Web with one player, one mutant enemy, one arena, basic movement, the fixed camera, lighting, shadows, collision and one combat interaction; test readability and performance before scaling up. After M2, resume full combat and enemy development using the verified architecture and the performance findings.

## 16. Unresolved and pending

**Unresolved (owner-listed; do not invent answers):** model production pipeline and asset licensing; reference Android devices; final camera Orthographic Size; final enemy counts; final memory, triangle and draw-call budgets.

**Pending (not yet decided, to be settled by M1 and M2 findings):** orientation and reference aspect; Forward+ evaluation; MSAA and shadow settings per configuration; Android graphics API; Web WebGL2 versus WebGPU; baked versus real-time arena lighting; animation approach at high enemy counts and hit-stop; world-anchored UI approach; sorting layers kept or removed; the exact kinematic-versus-dynamic mover for controlled actors; whether the Enemy x Enemy layer pair is disabled in the 3D matrix; reconfirming the Chat 3 combat defaults in metres; whether any gameplay ever depends on Y.

## 17. Decision references

P17 to P37 in `TECHNICAL_DECISIONS_APPEND_2.5D.md`, to be appended to the owner's TECHNICAL_DECISIONS.md. Combat defaults (P25, P30, P31) remain Proposed.
