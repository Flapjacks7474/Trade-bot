# FIGHT FOR THE SOUTH — Unreal completion plan

_Written 2026-11-17. Unreal 5.8 is the main build; Unity/C# and the browser build are references._
Status key: ✅ done and verified · 🟢 done this session, verified by tests here · 🟡 written, not yet verified on the PC ·
⏳ not started · ✂️ dropped after review (reason given).

The rule for every line below: before building, check whether the repo already has it (C# `Assets/_Project/Scripts/Simulation`,
JS `WebPrototype/src/sim`, C++ `Unreal/FightForTheSouth/Source`). Port; don't reinvent. Every gameplay rule lives in the
engine-free C++ core (`FFTSCore`) with a test in `CoreTests/`, and Unreal code only presents it.

## A. Requirements to finish the game

### A1. Foundation (Unreal)
| # | Requirement | Status | Notes / evidence |
|---|---|---|---|
| 1 | Project compiles with MSVC in UE 5.8, editor + packaged Win64 | ✅ | Built 2026-11-13; `Builds\Windows\FightForTheSouth.exe` ran |
| 2 | Engine-free core with stand-alone tests | ✅ | `CoreTests/run.sh` |
| 3 | JSON content loaded from `Content/FFTSData` (synced from Unity data) | ✅ | `UFFTSGameSubsystem`, `Tools/sync-unreal-data.sh` |
| 4 | Repeatable asset pipeline (Blender → FBX cm → import → Manny retarget) | ✅ | `ffts_rebuild_cm.py` |
| 5 | Test build packaging | ✅ | `ffts_package.py` |
| 6 | Keyboard + Xbox controller input, rumble, device-aware prompts | 🟡 | Code on PC + GitHub, not compiled yet |

### A2. Combat (M3)
| # | Requirement | Status | Notes |
|---|---|---|---|
| 7 | Combat rules, 10 styles + 6 hybrids, AI, stances | ✅ | FFTSCore, 13 C++ tests; JS + C# mirrors |
| 8 | Manny body with all 252 clips, full hip/IK motion | ✅ | Verified in play-test |
| 9 | Clip timing matches move data | ⏳ | BUG-017: five clips 1 tick off; needs a Blender re-run on the PC |
| 10 | Animation quality pass on all 10 styles | ⏳ | Needs the PC (visual) |
| 11 | Hit-stop, camera shake, hit sounds | ⏳ | Recommendation R3 |

### A3. Story, missions, economy, saves (M1/M5/M6) — the open-world backbone
| # | Requirement | Status | Notes |
|---|---|---|---|
| 12 | FINESS BANK (accounts, idempotent ledger) in C++ | 🟢 | Port of `story.js` Bank |
| 13 | Face Card / Public Image reputation in C++ | 🟢 | |
| 14 | Relationships, personality, memories, attitudes in C++ | 🟢 | |
| 15 | Story flags + Chairman reveal guard (Ch 7) in C++ | 🟢 | Guard must not be bypassable |
| 16 | Missions (prereqs, branches, failure/recovery, reward ledger) in C++ | 🟢 | |
| 17 | Dialogue runner + NPC conversation rules in C++ | 🟢 | |
| 18 | Game session (clock, triggers, grants, fights → reputation) in C++ | 🟢 | |
| 19 | Save/load (JSON, versioned, round-trip) in C++ | 🟢 | JSON writer added to `FFTSJson`; round-trip test is byte-identical |
| 20 | Full Chapter 1 playthrough test in C++ | 🟢 | Same assertions as the JS/C# tests |
| 21 | Unreal subsystem exposing the session (Blueprint-callable), JSON save slots | 🟡 | `UFFTSGameSubsystem`: Trigger, TickWorld, clock/money/mission text, toasts, SaveToSlot/LoadFromSlot (atomic write), NewGame, dialogue, Explorer, coordinate helpers. Called by Southside (#25). Needs a compile on the PC |

### A4. World, NPCs, vehicles, racing (M2/M4/M5)
| # | Requirement | Status | Notes |
|---|---|---|---|
| 22 | NPC schedules + road travel in C++ | 🟢 | `FFTSWorld` (road graph, schedules with mission pins, travel tiers) |
| 23 | Vehicles, garages, upgrades, repair/tow in C++ | 🟢 | `FFTSVehicles` + `ffts::Game` garage; driving trace matches JS/C# to 1e-9 |
| 24 | Racing in C++ | 🟢 | Race, AI drivers, purse/bonus/points once per attempt; BUG-018 found and fixed in all three builds |
| 25 | Southside level in Unreal (graybox from `southside_layout.json`, then art) | 🟡 | `AFFTSSouthsideDirector` builds the graybox at runtime (ground, roads, buildings, labels, markers, race sign), NPC bodies follow the living world, story fights via `AFFTSFightDirector` story mode, autosave. Rules in `ffts::Explorer` (🟢, 4 tests). Play: F2 in the Dojo or `open Dojo?game=southside`. Not compiled yet |
| 26 | Third-person player movement + camera outside fights | 🟡 | `AFFTSExplorerCharacter` (spring arm, walk 4.5 / run 7 m/s) + `AFFTSSouthsideController` (WASD/mouse, sticks). No walk clip yet: the body holds the stance while moving |
| 27 | Drivable cars (Chaos Vehicles) driven by the C++ model | ⏳ | |
| 28 | Interiors: house, studio, gym, venue | ⏳ | |
| 28b | Garage / driving / racing screens in Unreal | ⏳ | Rules done (#23/#24, `Explorer::garageSpotNear/raceStartNear/exitPoint`); Southside says "not in the Unreal build yet" for now |
| 28c | Walk / run clips for exploring | ⏳ | Blender pass on the PC; ShowClip already falls back to the stance |

### A5. UI and phone (M6)
| # | Requirement | Status | Notes |
|---|---|---|---|
| 29 | Main menu, pause, settings, save slots | ⏳ | |
| 30 | Dialogue UI, mission tracker, toasts | 🟡 | Canvas HUD (`AFFTSSouthsideHUD`): clock, money, place, mission + objective, on-screen objective marker, toasts, prompt, dialogue box with keyboard/pad choice. UMG styling later |
| 31 | FINESS OS phone (Map, Contacts, Messages, Bank) | ⏳ | |
| 32 | Character creator, barber, stores, gyms (learn/equip styles) | ⏳ | Rules exist (appearance, StyleLoadout) |

### A6. Later milestones
| # | Requirement | Status |
|---|---|---|
| 33 | Living world: rivals, encounters, crews, world events (M7) | ⏳ |
| 34 | Music career (M8) | ⏳ |
| 35 | Businesses / property (M9) | ⏳ |
| 36 | Chapters 2–8, six endings (M10) | ⏳ |
| 37 | Full city, 8 districts, streaming (M11) | ⏳ |
| 38 | Hero + named NPCs as real characters (owner's reference) | ⏳ needs T-pose model from Meshy |
| 39 | Release prep: performance, accessibility, regression (M12) | ⏳ |

## B. Recommendations (checked against what exists)
| # | Recommendation | Already have it? | Decision |
|---|---|---|---|
| R1 | One C++ test command that also checks the story content loads | Partly (combat only) | 🟢 `run.sh` builds every engine-free source and runs combat + session suites |
| R2 | Sanitizer run (ASan/UBSan) of the core tests | No | 🟢 `CoreTests/run.sh asan` — clean |
| R3 | Hit-stop + camera shake + hit sounds on impact | No | ⏳ Needs the PC to tune; small |
| R4 | Controller rumble on hits | Written | 🟡 Part of the controller pass |
| R5 | Autosave on mission complete / chapter change | C# has autosave rotation | 🟡 Southside autosaves every minute, after rest, dialogue end and fights ("autosave" slot, F5/F9 manual) |
| R6 | Photo mode / replay of last fight (deterministic sim makes replays cheap) | No | ⏳ Later; deterministic inputs already make it easy |
| R7 | Accessibility: remappable controls, subtitles, hold-to-tap toggles | Input remap data exists in C# | ⏳ With the UI |
| R8 | Packaged-build smoke test that boots the .exe and checks the log | No | ⏳ Needs the PC |
| R9 | Version stamp on the HUD (commit + date) so test builds are identifiable | No | ⏳ Small; do with the next build |
| R10 | Port the 3D web graphics to Unreal | ✂️ | Dropped: Unreal replaces it, not worth porting |
| R11 | Re-implement saves with Unreal SaveGame objects | ✂️ | Dropped: the core's JSON save keeps one format for C#, JS and C++ and is testable off-engine |
| R12 | Multiplayer | ✂️ | Out of scope (PlatformRequirements.md) |

## C. Session log
- 2026-11-17 self-review findings, all fixed:
  - **Duplicate `ffts::Bank`**: the combat code had a cash-only bank and the new story code a full one with the same name
    (an ODR violation that would break the Unreal build). Merged into one `FFTSBank.h`; style training now pays through the
    same FINESS BANK as missions, with the JS memo ("Training: <style>").
  - `LivingWorld::near` renamed `nearby`: `near` is a Windows header macro (the same trap as the earlier `near` local).
  - A test expectation was wrong (Fear 40 at average courage scales to 36, below the Intimidated threshold); checked
    against the JS reference, fixed the test, not the code.
  - Pointer-difference narrowing (`long` is 32-bit on Windows) replaced with `auto` / `ptrdiff_t`.
- Verification here: combat 13/13 and session 10/10 with g++ and clang, C++20 and C++17, and under ASan/UBSan; JS 28/28.
  Values cross-checked against the JS implementation (relationship scaling, attitudes, money formatting, Chapter 1 total).
- 2026-11-17: PC offline all session, so work was limited to what can be verified here (C++ core + tests, code review).
- 2026-11-23 (PC still offline): ported vehicles/garage/racing (14 session tests), found and fixed BUG-018 (finished AI
  racers reversed past the line) in C++, C# and JS. Then the open-world glue from `main.js` into `ffts::Explorer`
  (enter triggers, interaction candidates and availability, act results, talk rules, venue/witnesses, objective target,
  driving spots) and one coordinate mapping (`FFTSCoords.h`: UE.X = sim z·100, UE.Y = sim x·100, yaw = heading);
  the subsystem used X→x, Y→z before, now fixed. Southside presentation written on top (#25, #26, #30), not compiled.
  Self-review fixes: story fights must not unlock every style (Dojo did; `NewGame()` on entering Southside), the label
  of a scaled box must not inherit its scale, a `static` UObject pointer across PIE runs removed, no `const_cast` in
  `Explorer::candidate` (added a const `Game::car`), light setup shared instead of copied (`AFFTSGameMode::EnsureLights`).
- Verification here: combat 13/13 and session 18/18 (g++ C++20, clang C++17, ASan/UBSan); JS 28/28.
- **First thing on the PC**: build the editor target, fix any compile errors in the files marked 🟡 (controller pass,
  subsystem, `FFTSSouthside.*`, fight director story mode), then F2 in the Dojo and walk Chapter 1.
