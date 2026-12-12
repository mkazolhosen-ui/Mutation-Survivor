# Mutation Survivor 2.0 Documentation

This folder is the source of truth for the Unity rebuild. The project reimagines the original top-down roguelike arena survival shooter; legacy source and audit notes are references, not implementation requirements.

## Read in this order

1. [Project brief](PROJECT_BRIEF.md) — vision, scope, platforms, confirmed decisions.
2. [Game design](GDD.md) — campaign, player, content, progression, bosses, UI, and audio.
3. [Unity technical blueprint](UNITY_BLUEPRINT.md) — architecture, project layout, runtime contracts, platform strategy.
4. [Gameplay systems](GAMEPLAY_SYSTEMS.md) — system responsibilities and interaction rules.
5. [Balance and content catalog](BALANCE.md) — content ledger and tuning status.
6. [Visual and audio design](VISUAL_DESIGN.md) — presentation rules.
7. [Technical decisions](TECHNICAL_DECISIONS.md) — approved foundation and open decisions.
8. [Migration risks](MIGRATION_RISKS.md) and [original architecture review](ORIGINAL_GAME_ARCHITECTURE_REVIEW.md) — legacy lessons.

`ORIGINAL_GAME_FEATURE_INVENTORY.md` records legacy content and behavior. `FEATURE_REIMAGINATION_MATRIX.md` maps legacy concepts to the rebuild. `CHAT_PROGRESS.md` tracks Unity workstreams. Legacy implementation claims do not define the new design.

## Status language

- **Confirmed**: explicitly approved for the Unity project.
- **Proposed**: recommendation awaiting design approval.
- **Pending**: information or a decision is required.
- **Reference**: concept retained; details may be redesigned.

Numbers copied from the legacy game are starting points only. No Unity implementation or balance validation is implied.
