# Player Controller Verification (Chat 2)

> **2.5D notice (2026-12-09):** every result in this file describes the **2D** player controller (Rigidbody2D). After the migration to a 3D Rigidbody on the XZ plane these results do not carry over and must be re-verified. History is kept unchanged.

**Status (2026-12-08): owner reports the code compiles on Unity 6000.3.30f1, all tests pass, and the Bootstrap -> Menu -> Arena play-through works with no errors.** EditMode result seen in a screenshot: **70/70 passed** (31 + 39). PlayMode count not shown (expected 14). The rest are owner statements: the test counts, per-check results and screenshots of the passing runs were not supplied, and Chat 2 itself never ran Unity. An earlier "ArenaController: scene references are missing" error was seen once after the first merge and disappeared; its root cause was not identified (most likely a stale scene or an earlier Foundation Setup run). `ArenaController` now names the missing reference if it ever recurs. Windows build, Android, Web, touch on a device and animation are not verified.

## Status table

| Item | Implemented | Compiled | Tested in Editor | Windows | Android | Web |
|---|---|---|---|---|---|---|
| PlayerDefinition / PlayerRuntimeState | Yes | Yes (6000.3.30f1, owner) | Yes (owner statement) | No | No | No |
| Movement (accel/decel, analog clamp) | Yes | Yes (6000.3.30f1, owner) | Yes (owner statement) | No | No | No |
| Dash (timing, cooldown, direction, i-frame flag) | Yes | Yes (6000.3.30f1, owner) | Yes (owner statement) | No | No | No |
| Manual aim override (pointer timeout, stick) | Yes | Yes (6000.3.30f1, owner) | Yes (owner statement) | No | No | No |
| Pointer to world conversion | Yes | Yes (6000.3.30f1, owner) | Yes (owner statement) | No | No | No |
| IPlayerInput.AimDirection, TouchPlayerInput, CompositePlayerInput | Yes | Yes (6000.3.30f1, owner) | Yes (owner statement) | No | No | No |
| Touch on a real device | No (no UI yet) | n/a | n/a | n/a | No | No |
| Animation bridge (no art/Animator yet) | Yes | Yes (6000.3.30f1, owner) | No | No | No | No |
| ArenaController / FoundationSetup changes | Yes | Yes (6000.3.30f1, owner) | Yes (owner statement) | No | No | No |
| New EditMode tests (39) / PlayMode tests (8) | Yes | Yes (6000.3.30f1, owner) | Yes (owner statement) (EditMode 70/70 seen; PlayMode count not shown) | n/a | n/a | n/a |

## Merge steps

1. Commit a Git baseline of the current working project first (still open from Chat 1).
2. Copy the files from the zip into the project, keeping folder paths. Overwritten: `IPlayerInput.cs`, `ArenaController.cs`, `FoundationSetup.cs`, and the docs. New: everything else. The `.inputactions` asset is unchanged.
3. Let Unity compile. Report the Console text verbatim. Likely trouble spots (sources I could not see): `PlayerDefinition.Validate` uses `override` and `Id` from `DefinitionBase`; if `Validate` is not virtual/abstract, or `Id` has another name, adjust that one file.
4. Run **Mutation Survivor > Setup > Run Foundation Setup** again (idempotent). It creates `Assets/Game/Content/Actors/Player.asset` (id `actor.player`), rebuilds the Arena scene with `PlayerController` and the new `ArenaController` fields. Old scene references to the placeholder mover are replaced because the scene is regenerated.
5. Window > General > Test Runner: run EditMode and PlayMode. Expected if all compile: EditMode 31 + 39 = **70**, PlayMode 6 + 8 = **14** (assuming Chat 1's counts on 6.3). Report the numbers and any failures.

## Manual checks in the Editor (Play from Bootstrap, Start)

1. WASD / arrows: player ramps up quickly (about 0.08 s) and stops quickly; diagonals are not faster; walls/obstacles block it.
2. Space or Left Shift: a short dash of about 3 units in the move direction; with no keys held it dashes in the last facing direction. Pressing again within ~1.5 s after the dash does nothing.
3. Dash into a wall: the player stops at the wall, does not pass through.
4. Esc pauses: movement and dash freeze; pressing Dash while paused must not trigger a dash on resume.
5. Move the mouse in the Game view: `IsManualAim` becomes true (select Player, there is no inspector for runtime state yet; if you want one, ask for a debug line in FoundationHud). After ~1.5 s without moving the mouse it returns to auto.
6. Restart / Main Menu after Game Over and `Time.timeScale` back to 1 on exit are still unverified from Chat 1.

## Not verifiable yet
Touch (no virtual-control UI), Android/Web behavior, animation (no Animator), damage/invulnerability effect (no damage resolver), auto-targeting.
