# Bug Tracker

| ID | Severity | Status | Summary | Repro | Fix |
|---|---|---|---|---|---|
| BUG-001 | High | Fixed | A draw counted as a player win when resolving fight consequences | `OnFightCompleted` with `WinnerId == null` | `won = WinnerId != null && WinnerId != opponentId` (GameSession.cs) |
| BUG-002 | Medium | Fixed | Normal-difficulty AI could never react to any strike (20-tick reaction > every startup), so defence was random | FighterAITests adaptation run | Reaction times retuned; haymaker startup 12→16; habit-based anticipation (TD-006) |
| BUG-003 | Medium | Fixed | Wrestler AI wasn't distinct enough from Technical AI (grapple share 24% vs 17%) | `OpponentsHaveDistinctFightingBehaviour` | Style-specific whiff punish; style-weighted grapple adaptation |
| BUG-004 | Medium | Fixed | Unity `??`/`?.` used on `UnityEngine.Object` (fake-null in editor) | Code review | Explicit `== null` checks; `Rig()` helper |
| BUG-005 | High | Fixed | HUD called legacy `Input.mousePresent`, which throws when only the Input System is active | Code review | Removed; cursor relocks when dialogue closes |
| BUG-006 | Low | Fixed | Two .NET projects shared one `obj/` folder (restore failure) | `dotnet test` | Projects moved to separate folders |
| BUG-007 | Low | Fixed | Guard-break test never broke guard: block pushback moved the defender out of range and the scripted attacker never stepped back in; heavies also drained too little stamina | `BlockingDrainsStaminaUntilGuardBreak` | Test attacker now walks forward between swings; heavy/kick `StaminaDamage` raised (tuning) |

| BUG-008 | Medium | Fixed | Cars topped out at ~83% of their rated top speed (aero drag too strong) | `AcceleratesTowardButNotPastTopSpeed` | Drag coefficient 0.0009 → 0.0005 |
| BUG-009 | High | Fixed | After loading a save, repeating a purchase key reported "garage full" instead of "already bought" (in-memory dedupe only) | `GarageStateRoundTripsThroughJson` | `Buy` checks the bank's persisted ledger first |
| BUG-010 | Low | Fixed | Braking from very low speed switched into reverse before stopping | `BrakingStopsFasterThanCoasting` | Brake-to-reverse threshold 0.5 → 0.05 m/s |
| BUG-011 | Low | Fixed | `GaragePanel` missing `using System.Linq` | Runtime compile check | Added |

| BUG-012 | Medium | Fixed | Karate won 78% of AI round-robin fights (outranged everyone) | `styles.test.mjs` round robin | Karate ranges 1.15→1.05/1.08, mae geri 1.55→1.45, oi zuki startup 13→14; counter bonus 4→3 |
| BUG-013 | Medium | Fixed | Grapplers too weak in AI fights (Wrestling 28%, Judo 30%) | same | Wrestling strikes/startups and throw multiplier up; Judo strike and throw multipliers up |
| BUG-014 | Low | Fixed | Blender clips for clinch strikes had zero length (sim frame data 1/1/0) | template dry-run | Clinch-strike clips span the 20-tick clinch cooldown, impact on tick 6 |
| BUG-015 | Low | Open | Storyboard intro renders crop the head and feet (intro camera too tight) | `storyboard/frames/*/000_intro.png` | Widen intro lens (42 mm → 30 mm) in `ffts_export_and_boards.py` and re-render |
| BUG-017 | Low | Open | Five clips and their board panels were made before the balance pass, so they are 1 tick off the data (karate.oi_zuki startup 13→14; wrestling.shiver 6→5, elbow_smash 10→9, double_leg 7→6; reach changes on karate/taekwondo ranges don't affect timing) | compare `fight_rig_report.txt` with the JSON | Re-run the Blender bootstrap (rig + export + boards) and the regenerated board script |
| BUG-018 | Medium | Fixed 2026-11-23 | Racers that finished kept a full brake held; at a standstill a held brake means reverse, so finished AI cars backed away from the line at 7 m/s (C#, JS, C++) | AI-only sprint fingerprint: finished cars at -6.995 m/s | Brake only while still rolling forward; regression test in `CoreTests/test_session.cpp` |
| BUG-016 | Low | Open | Opponent dummy in board renders doesn't react to throws (stays in guard) | throw panels | Drive the dummy with `react.thrown` / `react.grappled` in the board render |


### Found in Unity (first runs in Unity 6.3 LTS, 2026-11-28)
Repro for the playthrough bugs: open the project, FFTS > Autoplay Chapter 1, read `Logs/ffts_autoplay.txt` (BUG and WAIT lines).

| ID | Severity | Status | Summary | Repro | Fix |
|---|---|---|---|---|---|
| BUG-019 | High | Fixed 2026-11-28 | Scripts didn't compile in Unity 6.3: opening the project upgraded Input System to 1.20.1, which renamed `AddAction(expectedControlType:)` to `expectedControlLayout:` (editor started in Safe Mode) | Open the project | Parameter renamed in `PlayerInputSource.cs` |
| BUG-020 | High | Fixed 2026-11-28 | FFTS > Build Southside Slice Scene saved the scene with no ContentLibrary on CoreGameManager, so Play showed an empty field and logged "no ContentLibrary assigned" | Build the scene on a fresh checkout, press Play | Opening the new scene unloaded the library instance; the builder now reloads it after `NewScene` and reports if the reference is still empty (`SliceSceneBuilder.cs`) |
| BUG-021 | High | Fixed 2026-11-28 | Every fight ended with a NullReferenceException (`FightDirector.UpdateViews` ran after `End()` cleared the simulation) | Win or lose any fight | Return right after `End()` (`FightDirector.cs`) |
| BUG-022 | Medium | Fixed 2026-11-28 | After Old Friends, talking to Dre replayed the welcome-home reunion ("X finally came home!") | Finish Old Friends, talk to Dre | New post-spar bark rule in `npc_conversations.json`; test `DreStopsReplayingTheWelcomeHomeReunionAfterTheSpar` |
| BUG-023 | Medium | Fixed 2026-11-28 | Two NPCs at the same place could pick the same spot and stand inside each other (Junior and Ms. Tate on her porch), so Interact always picked Ms. Tate and Junior couldn't be confronted | Porch Lights: walk up to Junior | `SpotAt` takes the nearest free slot (`LivingWorldManager.cs`); test `NpcsAtTheSameDoorNeverStandInsideEachOther` |
| BUG-024 | Medium | Fixed 2026-11-28 | Grandma stands beside the "give her the prescription" marker and NPC talk (priority 2) always beat the marker (priority 0), so the errand couldn't be finished with Interact | Grandma's Errand: deliver step | Mission "use" markers now priority 3 (`southside_layout.json`); test `MissionMarkersBeatTalkingToWhoeverStandsBesideThem` |
| BUG-025 | Medium | Fixed 2026-11-28 | In fights the opponent's world body stayed on screen and a second fight body spawned inside it (overlapping capsules) | Start any fight with a story NPC | The world body is hidden and the NPC held in place for the fight, then restored (`FightDirector.cs`); the autoplay checks for it |
| BUG-026 | Low | Fixed 2026-11-28 | Scheduled NPCs' interaction ids were doubled ("npc.npc.dre") | Autoplay focus report | `NpcAgent` uses the NPC id |
| BUG-027 | Medium | Open, needs Omar's decision | Story NPCs walk to their scene at walking speed, so the player arrives first and waits at an empty spot. Measured in play time: Brick 210 s at Cold Storage, Lou 77 s (barbershop opens 9:00), Tone 59 s, Junior 57 s, Blade 32 s, Dre 31 s, Big Reece 31 s (about 8 minutes of dead time in Chapter 1). Any fix changes the "NPCs never teleport" rule in `LivingWorldSpecification.md`, so it isn't made yet | Autoplay WAIT lines | Options in PROJECT_STATUS.md, "Unity playthrough" |
| BUG-028 | Medium | Open, needs hand play | Brick is a big difficulty spike. In the Unity autoplay an Expert AI playing XOmeezie lost to Brick 4 of 5 times (it beat Junior, Dre and Rell first try). With the same rules in the browser build, 60 fights each: Expert AI beats Junior 92%, Rell 88%, Brick 58%; Normal-skill AI beats Junior 43%, Rell 38%, Brick 23% | Autoplay, Prove Yourself | Judge by hand first; then tune Brick's stats (Strength 70, Durability 70 vs XOmeezie 45/45) or give the player a way to get stronger before him |

BUG-027 note (2026-12-01): the new opening and Missions 1-3 avoid the wait with scripted staging (TD-024): each scene
leaves people where the next beat needs them. The general rule for the rest of the game is still Omar's decision.

### Found in Unity, opening + Missions 1-3 (2026-12-01)
Repro: FFTS > Run EditMode Tests, then FFTS > Autoplay Chapter 1 (now plays the opening through Mission 3 and saves one
frame per shot to `Logs/autoplay/`).

| ID | Severity | Status | Summary | Repro | Fix |
|---|---|---|---|---|---|
| BUG-029 | High | Fixed 2026-12-01 | 43 of 167 tests failed: Darius's new look put a high-top fade under a bucket hat, which the appearance rules forbid, so every new game refused to load | Run EditMode Tests | Darius wears a curly-top fade, which fits under a hat (`appearance_catalog.json`); the look is not canon, v1.0 doesn't describe his hair |
| BUG-030 | Medium | Fixed 2026-12-01 | Twelve NPCs now live at the apartments (Darius, Malik and Nia moved there) but a door had 11 standing spots, so at night two shared one | `NpcsAtTheSameDoorNeverStandInsideEachOther` | Spots fill in rows: a busy place gets a second row behind the first (`LivingWorldManager.FreeSlot`) |
| BUG-031 | Medium | Fixed 2026-12-01 | The opening played at 8 AM; the mission doc sets it at 5:30 PM | `OpeningSetsTheEveningAndLeavesEveryoneInPlace` | The opening scene sets the clock to 5:30 PM (`TimeAtLeast`) |
| BUG-032 | Medium | Fixed 2026-12-01 | "Sleep until morning" at Grandma's (now a story step between Missions 2 and 3) had priority 0, so Interact picked the driveway garage beside it | Autoplay step 18 | Marker priority 3, like the other story markers (`southside_layout.json`) |
| BUG-033 | High | Fixed 2026-12-01 | Story scenes were hard to watch: about a third of the shots had the camera inside a character or a wall, floating place and NPC names covered the picture, the dark rideshare filled the frame as a black wall, and Lou stood inside a solid tent at the Jam | Frames in `Logs/autoplay/` | Stand-ins are human width; the camera keeps out of bodies and walls, stays far enough from the subject for a head-and-shoulders shot at the shot's lens, and slides sideways when someone blocks an over-the-shoulder shot; world labels hide during scenes; cars get a window band; the Jam tents are open canopies (TD-025 addendum) |
| BUG-034 | Low | Open | A few close-ups now show the back of a head (2.2e reading the plaque, 3.1d) or a big foreground shoulder (1.4a, 1.4d): the shots were blocked for real faces | Frames in `Logs/autoplay/` | Per-shot pass once the characters have faces and real proportions |

Other open bugs: none known.
