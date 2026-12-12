# Balance and Content Ledger

**Status:** Content counts and core beats are retained scope. All numeric tuning below is pending. Legacy numbers are references only and are not approved balance.

## Campaign

20 waves. Major bosses on 5, 10, 15, and 20. Exact duration, transition conditions, spawn budgets, enemy scaling, boss pacing, and campaign session target: **Pending design**.

## Content counts

- 12 weapon concepts, including the established legacy concepts: Pistol, SMG, Shotgun, Laser Gun, Rocket Launcher, Flamethrower, Cryo Gun, Tesla Coil, Boomerang, Plasma Cannon, Attack Drone, and Orbit Blade/Ricochet Disc concept. Final roster and distinction of the last concept are pending; do not silently omit a concept.
- 8 mutation concepts, 17 upgrade concepts, 7 power-up types: retain the source inventory and GDD concepts; final names/effects and any replacements require approval.
- Enemy archetypes, elite enemies, four major bosses, XP/upgrade progression, combo/reward systems, achievements, persistent statistics, audio/UI/settings/mobile controls remain in scope.

## Legacy starting-point ledger (not approved)

The original documentation references 100 starting HP; Pistol start; 2 weapon slots; weapon levels capped at 5; damage +15% per stack (cap 5); fire rate +12% (cap 5); movement +10% (cap 4); max HP +20 (cap 5); armor +10% (cap 4, combined 70%); regeneration +1 HP/s (cap 3); temporary speed +50% for 5 seconds; shield +30; magnet pulse 3 seconds; bomb 50 damage within 200 units; freeze 400 units for 4 seconds; nuke 100 damage. These values need playtesting and platform performance checks before adoption.

## Required tuning tables before implementation lock

Player movement, dash and defensive caps; weapon damage/fire rate/range/projectile count; upgrade stack behavior and rarity weights; mutation parameters; enemy HP/damage/speed/drop weights/unlock wave; elite modifiers; boss phases/telegraph windows/health/rewards; wave budgets and spawn cadence; XP per kill and level curve; power-up weights/duration/radius/stacking; score/combo; achievement thresholds; performance entity counts. Use consistent units and state whether values are per second, per hit, or per simulation event.

## Units note (2026-12-09, 2.5D)

The legacy ledger used pixel-based units (800x500 viewport over a 3200x3200 arena; "200 units" and "400 units" radii). The 2.5D target uses world units on the XZ plane (1 unit = 1 metre, Proposed), seconds for time, and units/s for speed. Legacy distance values are **not** converted and remain unapproved references. Tuning tables must state units and whether distances are planar. Entity-count (including final enemy counts), triangle, particle, draw-call and memory budgets are Unresolved until profiling (M2); the performance goals are Windows 60 FPS, Android stable 30 FPS and Web 30 FPS (approved 2026-12-09, to validate).
