# Project Brief

## Vision

Mutation Survivor 2.0 is a from-scratch reimagining of a top-down roguelike arena survival shooter. A test subject fights increasingly dangerous mutated enemies inside a biological containment facility, collecting weapons, upgrades, and mutations to survive a finite campaign and its boss encounters.

## Confirmed design

- Fixed, orthographic, directly-overhead camera; manual player movement on the XZ ground plane (2.5D, revised 2026-12-09).
- Hybrid combat: automatic target acquisition with optional manual aiming.
- Stylized 3D characters, enemies, bosses, weapons, environments and effects (revised 2026-12-09; previously hybrid pixel-art with 2D environments).
- 20-wave survival campaign; bosses at waves 5, 10, 15, and 20.
- Content targets: 12 weapon concepts, 8 mutation concepts, 17 upgrade concepts, and 7 power-up types.
- Weapon fusion, enemy archetypes and elites, experience and upgrade progression, combo and reward systems, achievements, persistent statistics, audio, menus, HUD, settings, and mobile controls remain in scope.
- The legacy game is a source of ideas and lessons. Its implementation is not being ported.

## Confirmed technology direction

Unity 6.3 LTS, C#, URP with the Universal (3D) Renderer, fixed orthographic overhead camera, gameplay on the XZ plane with Y vertical, Unity Animator, Unity 3D Physics with planar constraints, Input System, ScriptableObjects, Particle System and URP lighting and shadows, Unity Test Framework, and Git. (Revised 2026-12-09; previously URP 2D Renderer, Unity 2D Physics and 2D lighting.) Prefer Unity-native capabilities; justify any external dependency in the technical decision log.

## Platforms

Windows and Android are primary targets. Web is an additional target subject to early compatibility and performance testing. Initial performance goals (approved 2026-12-09, to validate): Windows 60 FPS, Android stable 30 FPS as the minimum, Web 30 FPS. Platform behavior must be verified per target; parity is not assumed. Design input, rendering, storage, audio, and performance with cross-platform constraints in mind.

## Delivery principle

Build a vertical slice through Unity-native systems, then expand to the full content targets. This is a sequencing strategy and does not remove or reduce intended scope. Web feasibility and numerical balance targets remain pending validation.
