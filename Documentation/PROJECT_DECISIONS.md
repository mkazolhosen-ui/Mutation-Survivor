# Project Decisions

## Confirmed

| Topic | Decision |
|---|---|
| Rebuild | Reimagine from scratch; do not port the old implementation |
| Engine | Unity 6.3 LTS |
| Language | C# |
| Rendering | Unity 2D Renderer with URP |
| Camera | Fixed top-down; orthographic 2D camera |
| Movement/combat | Manual movement; automatic target acquisition plus optional manual aim |
| Art | Pixel-art characters with modern 2D environments and effects |
| Platforms | Windows and Android primary; Web additional, pending compatibility/performance validation |
| Content scope | Preserve all concepts listed in PROJECT_BRIEF.md |

## Pending design decisions

Run duration and exact wave timing; per-wave completion rules; player starting values; weapon slots and acquisition rules; mutation selection cadence; rarity weights; fusion recipes and ingredient handling; boss identities, phases, and rewards; exact enemy roster; save schema and reset behavior; orientation and aspect ratio; performance budgets and reference devices; Web build feasibility and restrictions. Suggestions elsewhere are not approvals unless marked Confirmed here or in the technical decision log.
