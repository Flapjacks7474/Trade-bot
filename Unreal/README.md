# FIGHT FOR THE SOUTH — Unreal Engine 5.8 build

The main build going forward. The Unity project (`Assets/`) and the browser version (`WebPrototype/`) stay as references.

## Layout
| Path | What |
|---|---|
| `FightForTheSouth/FightForTheSouth.uproject` | UE 5.8 C++ project |
| `Source/FFTSCore/` | **Portable C++17 simulation** (combat, styles, stances, hybrids, AI, loadout, JSON). No engine types; port of the C# `FFTS.Simulation` and `WebPrototype/src/sim`. |
| `Source/FightForTheSouth/` | Unreal game module: `UFFTSGameSubsystem` (content + progression), `AFFTSFightDirector` (60 Hz fixed-step fight, camera, clip selection), `AFFTSFighterCharacter` (plays clips by AnimationKey), `AFFTSPlayerController` (keyboard + gamepad), `AFFTSHUD`, `AFFTSGameMode` (builds a lit arena in any empty level). |
| `Content/FFTSData/` | Content JSON, **copied** from `Assets/_Project/Data` by `Tools/sync-unreal-data.sh` (single source of truth stays in `Assets/_Project/Data`). Staged as raw files. |
| `Content/Python/ffts_import_fight_rig.py` | Editor script: imports the Blender fight rig + 252 clips at 60 fps into `/Game/FFTS`, creates the Dojo map. |
| `CoreTests/` | `run.sh` builds and runs the core tests with g++/clang — no engine needed (13 tests). |

## First run on a PC
1. Install **Visual Studio 2022** with the *Game development with C++* workload (Unreal 5.8 needs MSVC to build C++ projects).
2. Open `FightForTheSouth.uproject` → Yes to build the modules.
3. In the editor: Tools → Execute Python Script → `Content/Python/ffts_import_fight_rig.py`.
4. Play. Dojo controls are on the HUD (Tab/Q change your styles, V opponent style, N next opponent).

## Status (2026-11-11)
- FFTSCore: **13/13 tests pass** with g++ 13 and clang (warnings as errors). Balance round robin matches the JS port within ±0.03.
- Unreal module: written against UE 5.x APIs; **not yet compiled** — the PC had no Visual Studio. Expect a first round of compile fixes.

## Manny (realistic body)

After `ffts_import_fight_rig.py`, run `Content/Python/ffts_retarget_manny.py` (console: `py "<path>"`). It copies the UE5
Mannequin from the Game Animation Sample project on the PC (`Documents/Unreal Projects/GameAnimationSample`), builds
`IK_FightRig`, `IK_FFTS_Manny` and `RTG_FightRig_to_Manny` in `/Game/FFTS/Retarget`, and retargets all clips into
`/Game/FFTS/AnimManny`. `AFFTSFighterCharacter` uses Manny automatically when those clips exist (`bPreferManny`).

Full-scale rebuild (one console command): `Content/Python/ffts_rebuild_cm.py` runs Blender headless on
`blend/10_fight_rig.blend` with `Tools/Blender/ffts_export_unreal.py` (copied to `FightForTheSouth_Art/tools/` on the PC),
which switches the scene to centimetres, applies the x100 scale to the armature and body, multiplies every location key by
100 and writes `export/FFTS_FightRig_UE.fbx`. It then deletes and rebuilds `/Game/FFTS/Characters`, `Anim`, `Retarget`
and `AnimManny`. With the rig in centimetres the retargeter keeps all its ops (pelvis height, IK, root motion); with the
old metre-scaled export `ffts_retarget_manny.py` falls back to rotations only. `ffts_retarget_inspect.py` dumps the chain
mapping and bone poses.

## Story session (FFTSCore)

`FFTSBank`, `FFTSStory` (reputation, relationships, story flags with the Chapter 7 reveal guard, missions), `FFTSWorld`
(road graph, NPC schedules and travel) and `FFTSSession` (`ffts::Game`: clock, triggers, rewards, talk rules, fight
consequences, dialogue runner, JSON save/load) are line-for-line ports of `WebPrototype/src/sim/story.js`, `world.js` and
`session.js`, and `FFTSVehicles` (driving, race AI, races) ports `vehicles.js`. `FFTSExplore` (`ffts::Explorer`) holds the
open-world rules of `src/game/main.js`: places and enter triggers, what is in reach, what "act" does, venues, witnesses,
the objective marker and the driving spots. `UFFTSGameSubsystem` owns one `ffts::Game` (its bank also pays for style
training) and one `Explorer`, and exposes `Trigger`, `TickWorld`, `GetClockText`, `GetMoneyText`, `GetTrackedMission`,
`TakeToasts`, `SaveToSlot` / `LoadFromSlot` (`Saved/SaveGames/<slot>.json`, written atomically), `NewGame` and the dialogue.

Coordinates: `FFTSCoords.h` is the only conversion. UE.X = sim z × 100, UE.Y = sim x × 100, UE yaw = sim heading
(0 = +Z, clockwise toward +X). Use `UFFTSGameSubsystem::ToUe` / `ToSim`.

## Southside (story mode)
F2 in the Dojo (or hold View and press Menu on the pad; console `open Dojo?game=southside`) opens Southside on the same
empty map. `AFFTSSouthsideDirector` builds a graybox from `southside_layout.json`, NPC bodies follow their schedules, and
story fights run in `AFFTSFightDirector` story mode with the player's own styles. Controls: WASD / left stick move,
Shift or full stick run, mouse / right stick camera, E / A act, 1–5 or W/S + E (D-pad + A) in dialogue, F5 save,
F9 load, F3 back to the Dojo. Autosave slot `autosave`. Garages, driving and races are not on screen in Unreal yet.

Tests: `CoreTests/run.sh` (combat 13 + session 18, including a full Chapter 1 playthrough, a byte-identical save round
trip, the driving trace against JS/C#, garage and racing, and the explore rules).
