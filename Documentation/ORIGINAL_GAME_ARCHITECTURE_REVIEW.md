# Original Game Architecture Review

> **Historical review only.** The architecture below describes the legacy browser project and must not be followed as the 2.0 technical plan. The approved replacement is documented in UNITY_BLUEPRINT.md.

## Scope

Read-only review of the original project’s source and existing technical documentation. The reference project is a browser game wrapped in a Next.js application, with a custom Canvas 2D renderer and TypeScript simulation. Source references below are under `../../src/` from this document.

## Existing architecture

```text
Next.js app/page.tsx (menus, HUD, overlays, settings)
        ↕ React hook and DOM input
src/game/useGame.ts (lifecycle, input forwarding, event subscription)
        ↕ imperative API and event callbacks
src/game/engine.ts (mutable run state, RAF loop, phase control, persistence)
        ├── src/game/systems.ts (simulation, combat, waves, progression)
        ├── src/game/renderer.ts (Canvas 2D drawing)
        └── src/game/audio.ts (Web Audio synthesis)
src/game/data.ts + types.ts (catalogs, constants, data contracts)
```

- `engine.ts` owns mutable `GameState`, upgrade state, run statistics, local persistence, input state, requestAnimationFrame timing and rendering coordination.
- `systems.ts` owns entity creation and most simulation rules: movement, collision, enemy AI, weapons, XP, upgrades, power-ups, props, waves, score and death.
- `renderer.ts` is a large Canvas renderer containing arena, entity, HUD, menu and end-screen drawing. The original docs report about 3,873 lines.
- `data.ts` owns weapon/enemy/upgrade/mutation/power-up/achievement definitions and wave/XP/difficulty helper functions.
- `useGame.ts` binds DOM/React lifecycle and input to the imperative engine and turns engine events into React state.
- `page.tsx` contains the full UI composition; original docs report roughly 1,462 lines. Next App Router provides the shell and static export; Capacitor config points Android at `out/`.

## Strengths

1. **Simulation is not authored as React state.** The engine and `systems.ts` can advance independently of React, reducing framework coupling in core gameplay.
2. **A recognizable module boundary exists.** Data/types, simulation, rendering, audio, engine orchestration and UI have separate files and relatively clear primary responsibilities.
3. **Content is catalog-driven.** Weapons, enemy stats, upgrade definitions, mutations, power-ups and achievements can be inspected centrally in `data.ts`.
4. **The loop has a useful lifecycle seam.** `GameEngine` exposes `startGame`, phase actions, input methods, event subscription, and `destroy`, making it possible to mount from a UI shell.
5. **Basic resilience exists.** Frame delta is capped at 50 ms; localStorage access is commonly wrapped in `try/catch`; canvas resize uses `ResizeObserver`.
6. **The rendering and simulation can be benchmarked outside the React UI.** `m0-harness/` contains benchmark work, although this is not a gameplay regression suite.
7. **No mandatory game-engine dependency.** The project retained control of its simulation, assets and runtime footprint.

## Weaknesses and technical problems

### Responsibility concentration and implicit state

- `systems.ts` is a large, order-sensitive function pipeline. `updateGame` coordinates many systems and mutates shared arrays/state directly; adding mechanics risks relying on exact update order.
- `engine.ts` mixes simulation orchestration, input mapping, rendering, persistence, achievements, settings, and UI event transport.
- `renderer.ts` combines world rendering with menu/HUD/end-screen UI and many hand-authored drawing routines, which makes visual changes expensive and encourages duplication.
- `page.tsx` is a large component containing overlays, settings, controls, responsive behavior and screen composition.
- Wave scheduling state (`waveSpawnQueue`, timer, started flag) is module-global in `systems.ts`, not owned by a run. Multiple engine instances, hot reload and tests can share or contaminate it; reset is an external obligation.
- `GameState` contains placeholder/unused fields such as `fusionUnlocked`, `newWeapons`, `availableUpgrades`, `aimTarget` and flags whose live behavior is incomplete or duplicated elsewhere.

### Content contracts and correctness

- `UpgradeDef.apply` is often a no-op while effects are implemented through string-ID counting in several simulation branches. Dynamic upgrade objects are also created at runtime. Definition, display and effect ownership are split.
- Content IDs and names can drift: duplicated `brutal_force` union entry; same `weapon_slot` ID used for slot grants and weapon offers; mutation IDs are rendered as raw internal strings in UI snapshots.
- Fusion has partial runtime behavior despite stale docs claiming no implementation. The same-weapon fusion filter removes every matching weapon; fusion stats are not recorded; recipe availability and card state are not strongly modeled.
- Several names overpromise behavior: dash mutation is not required to dash; Freeze All is radius-limited; Elite lacks distinct AI; generic bosses share one AI; Untouchable uses a proxy for damage taken. Exploder does implement an on-death blast.
- Run completion is wave-gated but the wave generator and difficulty formula continue beyond the advertised cap. This is a design and state-contract inconsistency.
- Randomness uses `Math.random()` across spawning, drops, attacks, choices, effects and positioning. There is no run seed or reproducible replay/debug path.
- No automated gameplay tests were identified. A successful build or manual screenshot cannot validate simulation rules, recipe consumption, upgrade caps, timing or run completion.

### Performance and platform evidence

- Existing `BASELINE.md`/`m0-harness` measurements report the arena floor dominates Canvas draw operations and audio node creation accounts for most measured simulation spikes in that harness. These are useful leads, not device guarantees; the report itself cautions that GPU/device timings are not representative.
- `systems.ts` performs nested bullet×enemy collision scans and repeated distance scans for effects, targeting and mutation damage. No spatial index is evident. Current benchmark results do not show this as the dominant bottleneck in the measured environment, so optimize from target-device profiles rather than assumption.
- Audio synthesis creates oscillator/gain/filter nodes on demand (`audio.ts`). Existing baseline reports no throttle/voice cap/node reuse; heavy combat can create excessive short-lived nodes.
- `next.config.ts` uses `output: "export"`, while `package.json` `start` invokes `.next/standalone/server.js`; these output modes conflict.
- Capacitor and an Android project exist, but `TODO.md` leaves sync/build/run unchecked. Treat native support as configured, not verified.
- Tailwind CSS is loaded from jsDelivr at runtime in `layout.tsx`, which introduces a network dependency and weakens predictable offline/native styling. The current setting/UI defaults are not persisted.
- `next.config.ts` ignores TypeScript build errors; `tsconfig.json` disables `noImplicitAny`. This lowers the chance that content/interface drift is caught early.

## Systems worth learning from

- Keep a framework-independent simulation interface, with explicit lifecycle and clock ownership.
- Keep player-facing content definitions discoverable, but validate them with schemas and route effects through explicit typed systems.
- Use a single damage-resolution path so armor, shields, status, invulnerability, feedback and telemetry have known order.
- Keep UI snapshots coarse and stable; emit changes on meaningful events or a deliberate HUD cadence rather than allocating a new view model each simulation frame.
- Preserve input adapters for keyboard, pointer and touch while normalizing them into the same action model.
- Maintain a benchmark harness and compare with baseline, while labeling software-rendering and device limitations honestly.
- Use small behavior modules and authored encounter data so enemy identity and wave pacing can be reviewed without searching one massive update function.

## Recommended 2.0 architecture principles

1. **Separate application shell, run/session, simulation, presentation and content.** Keep the simulation independent of Next/React and the chosen renderer.
2. **Use deterministic, injected randomness and a fixed simulation step.** Render can interpolate; runs should be reproducible from a seed and versioned rules.
3. **Make run state own every timer, queue, entity ID and RNG.** No module-global mutable gameplay state.
4. **Model gameplay as explicit systems with typed data and narrow inputs/outputs.** Avoid a single all-purpose update function and implicit ID-driven behavior.
5. **Treat player input as actions.** Map keyboard, mouse, touch and later controller events into one action stream.
6. **Keep UI and simulation events explicit.** Snapshot only UI-facing state at a controlled rate and use discrete events for choices, achievements and run transitions.
7. **Version persistence and content.** Validate saves/settings and test migration; distinguish per-run, lifetime and account data.
8. **Set target platform/performance budgets early.** Prototype renderer and input behavior on representative devices before locking in a framework or rendering pipeline.
9. **Test gameplay rules before content scale.** Seeded tests for combat, upgrades, wave composition, death/victory and save compatibility should exist with the first playable build.

