# Opening + Missions 1–3: what they need

Written 2026-11-30, before implementation, from the three mission documents in `Missions/`. "Exists" means it is in
the Unity project today and tested; "New" means this work adds it; "Later" means the final-quality version waits for
the art, audio or UI phases.

**Update 2026-12-01:** everything marked **New** below is now built (TD-024, TD-025, TD-026; see `README.md`), with
EditMode tests. Still to do: the Unity test run and the autoplay play-through with captures of every shot.

## Characters
| Character | Role in the opening | Status | Needs |
|---|---|---|---|
| XOmeezie (Xavier Omari Hayes) | Player | Exists (`fighter.player`, look, identity) | Age 25 in docs (v1.0). No data change |
| Grandma Ruth (`npc.grandma`) | Porch welcome, homecoming talk, cooler, judging at the Jam | Exists | New dialogue `ruth_homecoming`; story pins (porch in M1/M3 morning, courts during the Jam); new barks |
| Ms. Bernice Tate (`npc.tate`) | The neighbor in the opening (v1.0 "Neighbor"), gossip about the dues, the Jam | Exists (side cast) | New dialogue `tate_porch`; pin at the courts during the Jam |
| Lou (`npc.lou`) | Barbershop welcome, the envelope, the crew talk, free cuts at the Jam | Exists | New dialogue `lou_neighborhood`; pins (shop until M2 is done even after 7 PM; tent at the Jam) |
| Darius Cole (`npc.darius`) | Best friend; the reunion, the courts, the 3-on-3, the coach | **New** | Profile and schedule, look, conversation rules, pins |
| Nia Brooks (`npc.nia`) | Childhood friend running the Jam | Exists as "Nia" (side cast) | Profile updated to v1.0 (Brooks, 25, event management); new dialogue `nia_sidewalk`; pins; her old Chapter 1 role (the Invitation) is retired |
| Malik Turner (`npc.malik`) | The envelope at Lou's; the fight at the Jam | **New** | Profile and schedule, look, `fighter.malik` (easy Scrapper), dialogues `m01_standoff`, `m03_fight_start`, `m03_aftermath` |
| Goldie (`npc.goldie`) | Final scene of M3 | Fighter and look exist; **new** world NPC | Placement at Goldie's Detail (after M3), conversation bark |
| Lil Man | One line in Lou's chair | Cinematic extra | Cinematic-only actor, no profile |
| Malik's friend | Silent, at the door and at the Jam | Cinematic extra | Cinematic-only actor |
| The watcher | Unseen, in the black SUV | Prop only | SUV prop |
| Rideshare driver, teen teammate, crowd | Background | Cinematic extras | Cinematic-only actors; the Jam crowd is a few props now, real crowds later |
| Mr. Hector | Store owner, mentioned only | — | Nothing yet |

No other new named characters: Darius, Malik and Goldie all come from v1.0.

## Locations
| Location | Status | Needs |
|---|---|---|
| Magnolia Avenue | Exists (road) | Drop-off point in cinematic data |
| Grandma Ruth's house | Exists | **New** porch props (deck, steps, rail, rocker); photo marker exists; bed marker exists |
| Ms. Tate's house | Exists | — |
| Across the street: the black SUV | **New** prop | Visible until Mission 1 completes |
| Corner store | Exists | Location trigger already reported |
| Lou's Barbershop | Exists as a solid graybox | **New** walk-in interior: walls with a door gap, three chairs, mirror, counter, bench |
| Magnolia Courts | Exists | **New** light poles with the plaque, hoop marker; Jam tents, DJ table, grill and the backpack and game markers, shown only during Mission 3 |
| Goldie's Detail | **New** location on Industrial | Open bay interior, a car on the lift, workbench |

## Animations
Graybox characters are capsules, so the opening is staged with movement, facing, sitting, standing and simple procedural
gestures (nod, laugh, head shake, lean, shove, stagger, fall, hug, point, wave). Facial expressions are written into the
cinematic data line by line for the animation phase but cannot show on capsules. The full animation list for the art
phase is at the end of each mission document (about 60 clips across the three missions; the existing fight rig covers
the fight itself).

## Systems
| System | Status | What the opening needs from it |
|---|---|---|
| Missions, objectives, branches, checkpoints | Exists | Three new missions in `act1.json` |
| Dialogue with choices, effects and flags | Exists | Seven new dialogues in `act1_dialogue.json` |
| Conversation rules (who says what, when) | Exists | Rules for the new and existing characters by mission state |
| NPC schedules and story pins | Exists | Pins for the opening; Darius and Malik schedules |
| **Cinematics** | **New** | Data-driven scenes: camera shots (position, look-at, field of view, dolly and pan, cut or blend), actor blocking (place, walk, face, sit, stand, gestures), subtitled lines with speaker, expression and voice-over ids, letterbox, fades, title cards, music and sound cue names, time skips, NPC staging, skip button, and what follows (a dialogue, a fight or nothing) |
| **Cinematic triggers** | **New** | A cinematic plays when its mission is active, chosen objectives are or aren't done, flags are or aren't set and the player is at a location; each plays once (saved) |
| **Interiors and props** | **New** | Walk-in shells and placed boxes from layout data, each optionally shown only between two objectives |
| **Scripted NPC staging** | **New** (small) | A cinematic can put a character at a place when it ends (Darius at the courts). This is a story-scripted move, not schedule travel; see TD-024 |
| **Clock jumps** | **New** (small) | "The next day" and "9 PM at Goldie's" set the clock |
| Combat and the tutorial triggers | Exists (block, combo, throw) | **New** dodge trigger; Darius's coaching lines and the stamina and health tips |
| Witnesses and reputation | Exists | Who threw first is remembered by the crowd |
| Phone | Later (FINESS OS phone) | Marcus's call is a cinematic insert for now |
| Audio | Later | Music and sound cues are named in the data (e.g. `mus.southside_arrival`) and logged; no audio files exist yet |
| Voice | Later | Every line has a voice-over id for casting (`vo.act1.m01.ruth.003`) |
| Autoplay | Exists | Extended to play the opening and Missions 1–3 through the cinematics |

## Order of work
1. Cinematic data model, validation and tests (simulation layer, no Unity needed).
2. Layout props and interiors; Malik, Darius and Goldie data.
3. Mission, dialogue, conversation and pin data for Missions 1–3.
4. Unity cinematic player and trigger director; dodge trigger and coaching.
5. Autoplay and EditMode tests in Unity; captures of each scene for review.
