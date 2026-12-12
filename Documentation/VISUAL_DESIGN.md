# Visual and Audio Design

**Confirmed direction:** hybrid pixel-art characters combined with modern 2D environments and visual effects. This is an art direction, not a mandate to use a particular external asset pipeline.

## Visual principles

- Keep the player, enemies, projectiles, pickups, and attack telegraphs readable against biological containment environments.
- Let characters use deliberate pixel-art silhouettes; environments may use higher-resolution textures, tilemaps, restrained gradients, and URP 2D lights.
- Establish sprite pixel density, filtering, palette contrast, sorting layers, and camera scale together. Avoid inconsistent apparent sprite size.
- Effects support impact and mutation fantasy but preserve gameplay visibility. Boss attacks communicate shape, area, and timing without color alone.
- Provide reduced screen shake and allow critical cues to remain visible with effects reduced.

## Animation and effects

Use Animator and Unity 2D Animation where they improve authored character motion. Use Particle System and URP 2D lighting for impacts, status effects, environmental ambience, and boss cues with measured overdraw and mobile cost. Pooling and effect budgets are profiling decisions, not assumptions.

## Audio

Support music and sound effects, distinct volume settings, and clear feedback for damage, pickups, level-up, boss phases, and run results. Handle focus loss, Android pause/resume, and Web audio activation constraints explicitly. Synthesis or external middleware is not selected; prefer native Unity audio unless a documented requirement justifies another dependency.

## Pending art decisions

Final palette, pixel density, environment kit, character sheet dimensions, animation list, accessibility contrast targets, music style, voice policy, and audio asset pipeline require production design.
