# Project Status

_Last updated: 2026-12-01_

## 2026-12-01 — Opening and Missions 1-3 run in Unity

The South Side Stories opening (Home Ain't Home, Old Friends, First Impressions) now compiles and plays in Unity.

| Check | Result |
|---|---|
| Compile | Clean, first time (cinematic system, staging, objective order) |
| EditMode tests | **167 / 167 pass** (first run 124/167: one bad look in the data stopped every new game, BUG-029) |
| Act 1 autoplay | **PASS**: 13 story scenes at 4x, dialogue choices, the Malik fight, the side missions unlocking, Goldie's line in free roam; 96 frames saved for review |
| Bugs found | 6 (BUG-029 to BUG-034): five fixed, one low-priority framing polish left for the character pass |
| Still needs a person | Watching the scenes at normal speed (subtitle pace, mood), hand play, the fight by hand |

Next to write, in v1.0's order: Mission 4 (Goldie, "The Introduction") and Mission 5 (the first meeting with Marcus).
Open decisions for Omar are unchanged: BUG-027 (general fix for NPC travel; the opening is staged around it) and the
approvals listed in the Master Plan.

## 2026-11-28 — First runs in Unity

The project now opens, compiles and plays in **Unity 6.3 LTS (6000.3.29f1)** on Omar's PC.

| Check | Result |
|---|---|
| Compile | Clean after one fix (BUG-019, Input System 1.20 renamed a parameter) |
| EditMode tests in Unity | **156 / 156 pass** (first time the C# suite ran since 2026-11-11, including styles, appearance and Porch Lights) |
| Graybox scene | FFTS > Build Southside Slice Scene works after BUG-020; Play builds Southside with no Console errors |
| Chapter 1 playthrough | **FFTS > Autoplay Chapter 1** plays every Chapter 1 mission plus Porch Lights and Grandma's Errand through the live scene: goes to each place, checks the Interact prompt picks the right thing, picks dialogue options and fights (an AI plays XOmeezie). All 8 missions completed and the story reached Chapter 2 (second run); the third run, after the last fixes, was clean until the AI lost to Brick three times |
| Bugs found by playing | 10: eight fixed (BUG-019 to BUG-026, covered by tests or the autoplay checks), two open (BUG-027, BUG-028) |
| Open | BUG-027: story NPCs arrive long after the player (below). BUG-028: Brick is a big difficulty spike (an Expert AI playing XOmeezie lost to him 4 of 5 times) |

The autoplay teleports between places, so it tests mission, dialogue, interaction and fight wiring, not walking, driving,
camera feel or how the fights feel by hand. Those still need a person with a controller.

### Decision needed: players wait for story NPCs (BUG-027)
Story pins send NPCs to their scene at walking speed (1.6 m/s; the player runs at 4.5). Measured waits in play time:
Brick 210 s at Cold Storage, Lou 77 s, Tone 59 s, Junior 57 s, Blade 32 s, Dre 31 s, Big Reece 31 s, about 8 minutes of
standing around in Chapter 1. The Living World spec says NPCs never teleport, so every real fix changes that rule.
Options:
- **A. Off-screen catch-up (recommended).** When a story pin starts, an NPC the player can't see (more than 60 m away)
  skips ahead along their route until they come into view or arrive. Anyone in view still walks. Waits drop to a few
  seconds; nobody is ever seen jumping.
- **B. Story NPCs hurry.** Heading to a story pin, NPCs move at running pace (4.5 m/s). Keeps the rule as written; Brick
  would still take about 75 s.
- **C. Start pins earlier (data only).** For example, Brick heads to Cold Storage when Prove Yourself starts instead of
  after Big Reece's offer. Shortens some waits but not all (Lou's shop opens at 9:00).

## 2026-11-28 audit — Unity is the official project (TD-021)

Omar's decisions: Unity primary; Unreal and the browser build reference-only; hybrid character pipeline; original crew
leaders for the commercial game, real-artist version kept as an inactive licensed configuration (TD-020); protagonist
Xavier Omari Hayes "XOmeezie" (TD-019). Target: a polished Unity vertical slice before any expansion.

### What the Unity project holds
| Area | Contents | Verified |
|---|---|---|
| Project | Unity 6000.3.29f1 (6.3 LTS), URP 17.3.0, Input System 1.20.1, Cinemachine 3.1.4, Addressables 2.10.3, AI Navigation 2.0.16, Newtonsoft JSON 3.2.2, Test Framework 1.6.0 (versions Unity resolved on first open; `packages-lock.json` committed) | Opened and resolved in Unity 6.3 LTS on 2026-11-28. |
| Simulation (`FFTS.Simulation`) | 41 files, ~6,500 lines: combat, styles, AI, missions, dialogue, relationships, reputation, bank, living world, vehicles, racing, crews, appearance, saves | 156/156 EditMode tests pass in Unity (2026-11-28). |
| Runtime (`FFTS.Runtime`) | 19 files, ~2,200 lines: player motor, camera rig, interaction, fight director/view/animator, driving, race, NPC agents, IMGUI HUD and dialogue, graybox slice builder | Compiles in Unity 6.3; Chapter 1 played through by the autoplay (2026-11-28). |
| Editor | `SliceSceneBuilder.cs` (graybox scene, URP asset, content library), `EditorDiagnostics.cs` (console log, camera capture, autoplay menu), `TestReportMenu.cs` | Compiles and runs in Unity 6.3. |
| Data | 22 JSON files (missions, dialogue, fighters, 11 style files, appearance, crews, vehicles, races, districts, layout, NPC profiles) | Shared with the reference builds; JS tests pass on today's data. |
| Art | `Art/Characters/FFTS_FightRig.fbx` (22-bone mannequin rig, 252 blocking-quality clips). Every other art, audio, UI, scene and prefab folder is empty. | GLB copy verified in the browser. |
| Scenes / prefabs | None committed; the scene is generated by the editor script | — |

### Worth carrying over from the reference builds
- **Browser:** look mapping from the appearance catalog (`looks.js`), Def Jam-style fight staging (crowd ring, camera, impact),
  colour grade settings, CC0 assets (KayKit mannequin and animations, Poly Haven HDRI). The procedural bodies are a stopgap and
  are not carried over.
- **Unreal:** FFTSCore C++ ports of the rules (combat, story, explore, vehicles, racing) as a cross-check of the C# rules;
  the Xbox controller mapping.
- **Owner's PC:** Blender 5.2 fight-rig pipeline (`Tools/Blender/`), Storyboard Pro choreography board (191 scenes).

### Risks found
1. **The GitHub repo is public and GPL-3.0 licensed** (inherited from the original trading-bot template). The confidential
   story bible, the XOmeezie reference and the code are visible to anyone, and the published code is under GPL. Recommended:
   make the repo private and replace `LICENSE` with an all-rights-reserved notice. **Approved by Omar on 2026-11-28:** the
   license is replaced; making the repo private waits on a GitHub sign-in in the browser (the git proxy cannot change settings).
2. ~~Nothing has run in Unity.~~ Resolved 2026-11-28: compiles, 156/156 tests pass, Chapter 1 plays through (above).
3. **No art exists.** Characters, buildings, animation and audio are the critical path for the slice, not code.
4. **Real-artist echoes in commercial data:** artist names sit in `crews.json` (hidden, but data-minable), and four crew names
   echo the artists' labels and slogans. Proposed fixes in `LicensedContent.md`, awaiting approval.
5. ~~iPhone builds~~ dropped on 2026-11-28: the game is PC only (TD-023).
6. Placeholder IMGUI UI (TD-011) and the runtime graybox world (TD-012) are not slice quality; both get replaced in the slice.
7. The reveal guard still counts chapters (≥ 7); it moves to the five-act structure when Act 2 is built.

### Changes made in this audit (data and docs only, no architecture changes)
- Protagonist name applied: `PlayerIdentity` defaults, `fighter.player`, four Chapter 1 lines (Grandma "Xavier", Dre "X",
  Tone and Nia "XOmeezie"), story bible, character database.
- The five original leaders: full profiles (`CharacterDatabase.md`), Boss fighters in `fighters.json`, authored looks in
  `appearance_catalog.json` (plus Lime and Emerald fabrics and four new colourways). JS tests 28/28 pass; C# not run.
- `StoryBible.md` now follows the Master Plan's five-act story; the eight-chapter version is archived.
- `LicensedContent.md`, TD-019 to TD-021, README and HANDOFF updated.
- **Porch Lights** (the slice's crew encounter) added as data: `mission.ch1.porch_lights` (unlocks after Home Again, runs
  beside the main chain), Ms. Tate's house, NPCs Ms. Bernice Tate, Junior Mercer and Blade with schedules and story pins,
  `fighter.junior`, looks for Junior and Ms. Tate, two dialogues and conversation rules. Browser test added (29/29 pass,
  smoke test passes); the matching C# test `PorchLightsJuniorShakedownThenBladeLearnsXaviersName` is written, not yet run.

## Current milestone

**Milestone 1 (Core Foundation): complete; compiles, tests and plays in Unity 6.3 (2026-11-28).**
**Milestone 3 (Combat) and parts of 5 and 6:** simulation done and tested; the Unity presentation runs (fights play
through in the autoplay), not yet judged by hand.
**Milestone 4 (Driving):** simulation complete and tested (vehicles, driving model, garages, one race with AI).
Unity driving/racing layer written and compile-checked, not run.
**Milestone 5 (Characters & missions):** complete at the simulation level: NPC schedules, travel along roads, update
tiers, authored personalities and time-aware dialogue join the existing missions, branches, dialogue and relationships.

**Playable now:** a browser version of Chapter 1 (`WebPrototype/`) runs on phones and desktops from a private link. It's built
from the same JSON content, with a line-by-line JavaScript port of the game rules (9 node tests mirror the C# tests, plus a
headless-browser gameplay smoke test). It's the way to play while the Unity build is pending.

Work is pushed to the `claude/fight-for-south-foundation-mgjm04` branch on GitHub.

Since 2026-11-28 the Unity project runs in Unity 6.3 LTS on Omar's PC (see "First runs in Unity" above). Older
"verified" marks below came from .NET 8 test runs against the same source files; all of those tests now also pass in Unity.
Hand play-testing (feel, camera, controls) has not happened yet.

## Milestone 0 audit (repository as found)

| Question | Finding |
|---|---|
| Files present | `README.md` (6-line trading-bot template snippet), `LICENSE` (GPL-3.0). Nothing else. |
| Valid Unity project | **No.** No `Assets/`, `ProjectSettings/` or `Packages/`. |
| Unity version | None configured. |
| Systems implemented | None. |
| Assets present | None. |
| Dependencies | No Unity editor or .NET SDK in the environment; Unity package registry unreachable. .NET 8 SDK was installed from Ubuntu's archive for testing. |
| Existing errors / risks | Repository is named `Trade-bot`; GPL-3.0 license; no prior work to preserve beyond README text (kept in README). |

## Systems

| System | State | Evidence |
|---|---|---|
| Event bus, IDs, clock, RNG | ✅ Implemented + tested | CoreTests |
| Save system (versioning, migration, checksum, atomic writes, backup, autosave rotation) | ✅ Implemented + tested | SaveSystemTests, CampaignTests |
| Input abstraction + rebinding data | ✅ Simulation tested; ⚠️ Input System adapter not compiled (needs package) | CoreTests |
| Interaction selection | ✅ Tested; ⚠️ Unity component compile-checked only | CoreTests |
| Combat simulation (one complete style, all required mechanics, one finisher) | ✅ Tested | CombatTests (27) |
| Fighter AI (two distinct opponents: Rell/Technical, Brick/Wrestler, plus Dre/Showman tutorial) | ✅ Tested | FighterAITests (8 cases) |
| FINESS BANK (accounts, ledger, idempotency, business separation) | ✅ Tested; no loans yet | BankTests |
| Face Card / Public Image | ✅ Tested | ReputationTests |
| Relationships, personality, memory, rumors | ✅ Tested | SocialTests |
| Story flags + reveal guard | ✅ Tested | StoryGuardTests |
| Missions (prereqs, branches, recovery, replay, reward ledger) | ✅ Tested | CampaignTests |
| Dialogue + NPC conversation rules | ✅ Tested | CampaignTests, ConversationRuleTests |
| Chapter 1 content (6 missions + 1 side) | ✅ Full playthrough test passes via the API | CampaignTests.FullChapterOnePlaythroughReachesChapterTwo |
| Unity slice (graybox Southside, player, camera, NPCs, fights, dialogue, HUD, save/load keys) | ⚠️ Written, compile-checked, **never run** | — |
| Editor tools (scene builder, URP setup, validation, batch build) | ⚠️ Written, **not compiled** (no UnityEditor.dll) | — |
| Vehicle data + validation (3 vehicles, 4 upgrades, 2 garages, fictional makes) | ✅ Tested | VehicleDataTests |
| Driving model (throttle/brake/reverse, steering, handbrake drift, surface grip, nitrous, damage, presets) | ✅ Tested | VehicleDynamicsTests |
| Garages & ownership (buy, sell, store, retrieve, repair, tow/recover, upgrades, garage space) | ✅ Tested | GarageTests |
| Racing (ordered checkpoints, countdown, honest AI, DNF, purses, first-win bonus, ranks) | ✅ Tested | RacingTests |
| Vehicles + racing in saves and mission triggers | ✅ Tested | DrivingSessionTests |
| NPC schedules (10 Southside NPCs, weekly routines, story pins) | ✅ Tested | LivingWorldTests |
| NPC travel along the road graph, no teleporting, Full/Simplified/Distant update tiers, hold while talking | ✅ Tested | LivingWorldTests |
| Authored personalities loaded into relationships | ✅ Tested | LivingWorldSessionTests |
| Time-of-day dialogue variants and activity-aware conversation rules (e.g. Grandma asleep) | ✅ Tested | LivingWorldSessionTests |
| NPC state in saves (mid-trip positions) | ✅ Tested | LivingWorldSessionTests |
| Unity NPC agents (moving capsules / cars, activity labels, talk while walking) | ⚠️ Written, compile-checked, **never run** | — |
| Unity driving (enter/exit, collisions, chase/hood/cockpit cameras, garage panel, race director, HUD) | ⚠️ Written, compile-checked, **never run** | — |
| 10 fighting styles + 6 hybrids (stances change rules; own moves, combos, counters, finishers) | ✅ JS port tested (11 tests incl. AI balance); ⚠️ C# written, **not compiled** | styles.test.mjs, StyleTests |
| Style learning/equipping via FINESS BANK (idempotent), saved | ✅ JS tested; ⚠️ C# not compiled | styles.test.mjs, StyleTests |
| Character appearance + wardrobe + barber + NPC look generator; 45 items, 7 original brands, 11 authored looks | ✅ JS tested; ⚠️ C# not compiled | appearance.test.mjs, AppearanceTests |
| Blender fight rig, mannequin, 252 clips (60 fps, impact on Startup), GLB/FBX export | ✅ Ran in Blender 5.2 on owner's PC; GLB verified | ArtSource/Reports |
| Storyboard Pro fight choreography board (191 scenes, 16 sequences) | ✅ Built in Storyboard Pro 27.1 on owner's PC | TEST_RESULTS |
| Unity `FighterAnimator` (Playables, tick-synced) | ⚠️ Written, **not compiled, never run** | — |

## Not started (by roadmap order)

Traffic, police, other race types (M4 leftovers) · background crowds (M5 leftover) · FINESS OS phone (M6) · rival encounters, crew
behaviour, world events (M7) · music career beyond the first-demo flag (M8) · businesses/property (M9) ·
chapters 2–8 (M10) · other districts (M11) · release prep (M12) · police/law · creator/store/style UI · final character art.

## Blocked

- **Final art, animation, audio, voice**: no assets exist; placeholders are documented in ASSET_REGISTER.md.
- **Real-artist likeness/name use**: blocked on rights; the data gate defaults closed.

## Next implementation task

1. Omar picks an option for BUG-027 (story NPCs arriving late); then implement it and re-run the autoplay.
2. Play the slice by hand with a controller: movement, camera and fight feel, and whether Brick is fair (BUG-028). The autoplay can't judge feel.
3. Drive the Magnolia Cruiser around Southside and run the Pecan Street Sprint in-editor; tune feel.
4. Character art: build XOmeezie in Blender with free tools (Gate A in-game preview).
