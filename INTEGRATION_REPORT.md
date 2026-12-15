# Integration Report

Branch: `integration/all-games`
Final commit before this report: `49d53db`
Unity: `2022.3.62f3` (URP 14.0.12)
Platform used for validation: Windows

## Summary

All six games now live in one Unity project and are wired into a single MainMenu.
The five main game branches were already merged and tagged when this session
started (`merge/01-ida` through `merge/05-mainmenu`). This session integrated the
remaining Game 4 from the unrelated `bela` branch, then completed the Build
Settings, menu wiring, input configuration, runtime validation, and Windows
player build.

## Game branches and merge tags

| Game | Source branch | Final folder | Tag | Tagged commit |
|---|---|---|---|---|
| Game 1 | `dipta-CrossyRoad` | `Assets/Games/CrossyRoad` | `merge/04-dipta` | `bded8d6` |
| Game 2 | `game/faiz` | `Assets/Games/NeonOverdrive` | `merge/02-faiz` | `8ec1f6b` |
| Game 3 | `ida-starfall-rush` | `Assets/Games/StarfallRush` | `merge/01-ida` | `4050c57` |
| Game 4 | `bela` (via `game4/suika`) | `Assets/Games/SuikaGame` | `merge/06-suika` | `f405404` |
| Game 5 | `bullethell-sunghoon` | `Assets/Games/BulletHell` | `merge/03-bullethell` | `121c746` |
| Main menu | `mainmenu-sunoo` | `Assets/MainMenu` | `merge/05-mainmenu` | `c602c8a` |

`main` was never merged into or modified by this work. The integration branch
is the only deliverable branch.

## Game 4 (bela) integration

`bela` is a complete standalone Unity project with a root commit and **no merge
base** with `main`, so a normal merge was not possible without
`--allow-unrelated-histories`, which would have merged its entire
`ProjectSettings`, `Packages`, and duplicate TMP folder.

Instead:

1. Created staging branch `game4/suika` from `integration/all-games`.
2. Renamed `Assets/Games/Game4` to `Assets/Games/SuikaGame` (and its folder
   `.meta`), removing the placeholder `.gitkeep`.
3. Imported only the game content from the committed `origin/bela` tree:
   `Audio`, `Prefabs`, `Scenes`, `Scripts`, `Sprites`.
   - Did **not** import `bela`'s `Assets/TextMesh Pro`: its TMP font and shader
     GUIDs match the canonical TMP set already in the project.
   - Did **not** import its `ProjectSettings`, `Packages`, or `.gitignore`.
   - Did **not** import the stray root `Assets/LevelHard.unity`; only the two
     scenes registered in `bela`'s Build Settings were kept.
4. Wrapped the four scripts (`GameManager`, `LimitLine`, `MergeObject`,
   `SpawnerController`) in `namespace SuikaGame`.
5. Let the repository's `.gitattributes` convert its PNG/WAV/MP3 assets to Git
   LFS on `git add` (the source branch had no LFS attributes).
6. Merged `game4/suika` into `integration/all-games` with `--no-ff` and tagged
   `merge/06-suika`.

## Build Settings

`ProjectSettings/EditorBuildSettings.asset` now contains, in this order:

1. `Assets/MainMenu/Scenes/MainMenu.unity`
2. `Assets/Games/CrossyRoad/Scenes/dipta.unity`
3. `Assets/Games/NeonOverdrive/Assets/Scenes/NeonOverdrive.unity`
4. `Assets/Games/NeonOverdrive/Assets/Scenes/Gameplay.unity`
5. `Assets/Games/StarfallRush/StarfallRush.unity`
6. `Assets/Games/StarfallRush/Scenes/StarfallRush_Level1.unity`
7. `Assets/Games/StarfallRush/Scenes/StarfallRush_Level2.unity`
8. `Assets/Games/StarfallRush/Scenes/StarfallRush_Level3.unity`
9. `Assets/Games/SuikaGame/Scenes/LevelLow.unity`
10. `Assets/Games/SuikaGame/Scenes/LevelHard.unity`
11. `Assets/Games/BulletHell/BulletHell.unity`

`SampleScene` was removed from Build Settings. Third-party demo scenes inside
game asset packs were deliberately left out.

## MainMenu wiring

`Assets/MainMenu/Scenes/MainMenu.unity` has five game buttons using
`LoadSceneButton`:

| Button | Scene target | Label |
|---|---|---|
| `Btn_Game1` | `dipta` | Crossy Road |
| `Btn_Game2` | `NeonOverdrive` | Neon Overdrive |
| `Btn_Game3` | `StarfallRush` | Starfall Rush |
| `Btn_Game4` | `LevelLow` | Suika Game |
| `Btn_Game5` | `BulletHell` | Bullet Hell |

`Btn_Quit` is wired to `MainMenuManager` and quits the application.

## Return-to-menu wiring

- **CrossyRoad**: the two in-game `Exit` button calls were retargeted to
  `GameUI.BackToMenu`, which loads `MainMenu`. The scene's serialized
  `menuSceneName` is `MainMenu`.
- **NeonOverdrive**: the pause menu's serialized `mainMenuSceneName` was changed
  from `NeonOverdrive` to `MainMenu`. The game menu's own exit already targets
  `MainMenu`.
- **StarfallRush**: its menu and level flows use
  `SceneLoader.QuitOrReturnToHub`, which loads `MainMenu` when available.
- **SuikaGame**: `GameManager.BackToMainMenu` now loads `MainMenu`, and the
  three `QuitGame` button calls in `LevelHard` were retargeted to
  `BackToMainMenu`.
- **BulletHell**: `GameManager.BackToMenu` already loads `MainMenu`.

## Other fixes and housekeeping

- Moved `Assets/dipta.unity` into `Assets/Games/CrossyRoad/Scenes/dipta.unity`.
- Set Active Input Handling to **Both** (`activeInputHandler: 2`) because the
  project now contains both Input System code (CrossyRoad) and legacy
  `Input` code (SuikaGame and others).
- Added a null guard in `CrossyRoad.GameManager.Update` for
  `Keyboard.current`, found by the runtime smoke test in headless mode.
- Cleaned Unity-generated URP files left in the `bela` working tree before
  switching branches.
- Synced Unity 2022.3-generated settings (URP assets, Burst AOT settings,
  EditorSettings serialization).

## Post-report fixes

- **SuikaGame LevelLow:** the exit button still invoked `GameManager.QuitGame`,
  which stops Play mode in the editor and quits the player. It now invokes
  `BackToMainMenu`, which loads the shared `MainMenu`.
- **BulletHell pause menu:** the PausePanel has its own `RestartButton` and
  `MenuButton`, separate from the GameOverPanel copies already wired by
  `MenuManager`. `MenuManager` now exposes `pauseRestartButton` and
  `pauseMenuButton`, wires them to `GameManager.RestartGame` and
  `GameManager.BackToMenu`, and both references are assigned in the scene.

## Validation performed

1. **Baseline compile** of `integration/all-games`: Unity batchmode exited
   successfully with no `CS` errors.
2. **SuikaGame compile** after import and namespacing: no `CS` errors.
3. **Structural scene validation** over all 11 build scenes:
   - missing scripts: 0
   - missing TMP fonts: 0
   - EventSystems per scene: exactly 1
   - all five MainMenu button targets exist in Build Settings
4. **Runtime smoke test**: entered play mode once, loaded all 11 scenes in
   sequence, and captured errors. Result after the CrossyRoad null-guard fix:
   `[Smoke] scenes=11 errors=0`.
5. **Windows player build**:
   - `Build: Succeeded errors=0 warnings=11`
   - Output: `Builds/Integration/project-pmi.exe` (gitignored)

## Known limitations

- No human gameplay session was performed. The runtime check loads each scene
  and runs it briefly; it does not simulate clicks, collisions, or full level
  completion.
- `git lfs fsck` still reports `Assets/TutorialInfo/Icons/URP.png` as a PNG
  committed without LFS. This is a pre-existing Unity-template file, unrelated
  to the games; fixing it completely would require history rewriting.
- The 11 build warnings were not itemized; they are non-blocking and the build
  succeeded.
- `bela`'s own working tree had Unity-generated URP artifacts before this work;
  they were discarded, not committed.

## Running the project

1. Open the repository root in Unity Hub with Unity `2022.3.62f3`.
2. Open `Assets/MainMenu/Scenes/MainMenu.unity`.
3. Press Play and use the five game buttons.
4. To build: **File → Build Settings… → Build** (Windows target is configured).
