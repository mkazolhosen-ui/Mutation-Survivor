# Follow-up verification: input (P47) and obsolete 2D removal (P46), 2026-12-11

**Status: Implemented as source. Compiled: NO. Tested: NO.** M1 itself was reported by the owner as compiled, running and passing 94 EditMode and 22 PlayMode tests; this file covers only the follow-up. Do not commit until all steps pass.

## 1. Apply the files (branch `m1-2.5d-migration`)
1. Copy the zip contents over the project (same folder paths).
2. **Delete** these files and their `.meta` files (also listed in `DELETE_THESE_FILES.txt`):
   - `Assets/Game/Scripts/Gameplay/Player/PlayerController.cs` (if still present)
   - `Assets/Game/Tests/PlayMode/PlayerControllerTests.cs` (if still present)
   - `Assets/Game/Scripts/Gameplay/Player/PlaceholderPlayerMover.cs`
   - `Assets/Game/Tests/PlayMode/PlaceholderPlayerMoverTests.cs`
   - `Assets/Game/Scripts/Content/PlaceholderActorDefinition.cs`
   - `Assets/Game/Scripts/Content/ActorRuntimeState.cs`
3. `Packages/manifest.json` (unity-mcp pin) is unchanged from the previous delivery; skip if already applied.
4. Let Unity compile. Expected: no errors. Report any (file, line).

## 2. Setup then removal (in this order)
1. **Mutation Survivor > Setup > Run Foundation Setup.** Expect no errors. It now builds `GameConfig` without a player-definition field.
2. **Mutation Survivor > Setup > Remove Obsolete 2D Assets.** Expect one "Removed obsolete 2D asset" log per item (or "Already gone"), then "removal finished". If it errors with "Quality level N does not use a UniversalRP3D_* asset", nothing was deleted: send me the message.
3. Run Foundation Setup once more (idempotency), then check the Console is clean.
Files that change in the Git diff: the deleted assets listed in TECHNICAL_DECISIONS P46, plus `GameConfig.asset` (one field fewer) and possibly the scenes.

## 3. Tests
| Suite | Expected |
|---|---|
| EditMode | **100** (94 minus 2 removed placeholder tests in ContentTests plus 8 new PointerStickLogic tests) |
| PlayMode | **20** (22 minus 3 PlaceholderPlayerMover tests plus 1 new default-aim test: PlayerBody3D 14, PlayerVisualAdapter 3, ComponentPool 3) |
Please report actual numbers and any failure text.

## 4. Manual play-through (Bootstrap scene, Play)
- [ ] WASD/arrows move the player; facing marker follows the movement direction (no mouse aiming).
- [ ] Hold the **left mouse button and drag** anywhere on empty arena: player moves in the drag direction; speed grows with drag distance up to a cap; release stops (with the normal deceleration).
- [ ] Keep dragging far past the cap, then reverse: direction changes immediately.
- [ ] **Space** dashes; **right mouse button** dashes. Dash stops at walls and the player stays at Y = 0.
- [ ] Moving the mouse around without clicking no longer turns the facing marker.
- [ ] Clicking the Pause button pauses; the click may also start a small drag (known placeholder-HUD limitation, harmless while paused).
- [ ] If you have a touch screen or Device Simulator: finger drag behaves like the mouse drag.
- [ ] Console stays clean; Project window no longer shows the removed 2D assets; `InputSystem_Actions.inputactions` is still present.

## 5. APIs written from memory
`Pointer.current`, `Pointer.press.isPressed`, `Mouse.leftButton/rightButton.wasPressedThisFrame`, `Pointer.position.ReadValue()` (Input System 1.20); `GraphicsSettings.defaultRenderPipeline`; `QualitySettings.GetRenderPipelineAssetAt`; `AssetDatabase.DeleteAsset` on a folder.

## 6. Test changes
| Test | Action | Why |
|---|---|---|
| `PointerStickLogicTests` (8) | Added | Floating stick math: origin, dragging, deadzone, clamp, reversal, release |
| `ContentTests` (5 to 3) | Two placeholder tests removed; "PlayerDefinition missing" assertion removed | The placeholder classes and the config field no longer exist |
| `PlaceholderPlayerMoverTests` (3) | Removed | Class removed (P46) |
| `PlayerBody3DTests` (13 to 14) | One added, existing manual-aim tests set `AllowManualAim = true` | Manual aim is now optional and off by default |

## 7. Not done
No auto-targeting (needs enemies and weapons), no touch UI (dash button, visible stick), no settings screen for manual aim, no Windows build, no Android or Web test.
