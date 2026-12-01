# Campaign: production status

The campaign follows **South Side Stories v1.0** (`../Story/SouthSideStories_v1.0.md`). Story decisions and every
expansion beyond v1.0 are logged in `../StoryBible.md`. The full mission list, side chains, endings and save data are in
`CampaignDatabase.md`.

## Where each mission stands
| # | Mission | Document | Data | Scenes | Tested |
|---|---|---|---|---|---|
| Opening + 1 | Home Ain't Home | `Missions/M01_HomeAintHome.md` | `Data/Missions/act1.json`, `Data/Dialogue/act1_dialogue.json` | 6 scenes in `Data/Cinematics/act1_cinematics.json` | Unity 2026-12-01: tests pass, autoplay passes |
| 2 | Old Friends | `Missions/M02_OldFriends.md` | same files | 3 scenes | Unity 2026-12-01: tests pass, autoplay passes |
| 3 | First Impressions | `Missions/M03_FirstImpressions.md` | same files | 7 scenes (incl. the rematch and post-fight beats) | Unity 2026-12-01: tests pass, autoplay passes (rematch: tests only) |
| 4–30 | see `CampaignDatabase.md` | not written | — | — | — |

Next to write, in v1.0's order of priority: Mission 4 (Goldie, "The Introduction") and Mission 5 (the first meeting
with Marcus, which v1.0 lists among the scenes to polish before expanding).

## What was built for the opening (2026-11-30 / 12-01)
- **Cinematic system** (TD-025): story scenes as data. Camera shots (position, target or tracked actor, dolly, pan,
  field of view, cut or blend, handheld), actor blocking (place, walk, run, face, sit, stand, carry, procedural
  gestures), subtitled lines with speaker, direction, facial expression and voice-over id, line variants by earlier
  choices, title cards, inserts, fades, letterbox, music and sound cue names, story time jumps, a follow-up dialogue or
  fight, where NPCs are left afterwards, and per-attempt scenes (the rematch). Esc skips a scene, E skips a line.
- **Story order for objectives**: an objective can require earlier ones; the HUD lists only the steps that are open;
  story beats inside scenes are hidden; objectives can carry their own reward and a coaching hint.
- **Scripted staging** (TD-024): a scene leaves people where the story needs them, so nobody waits for NPCs to walk
  over (the BUG-027 problem) in the opening.
- **Walk-in interiors and story props** (Lou's shop, Goldie's Detail, Grandma's porch, the Jam's tents).
- **Combat tutorial**: dodge trigger, Darius's coaching from the fence, first-time stamina and health tips.
- **Conversation rules** for everyone in Missions 1–3, and free-roam lines afterwards (Lou's new shop talk, Dre's Spar
  Day invitation, Goldie's "Not yet, young'n").
- **Autoplay**: FFTS > Autoplay Chapter 1 now plays the opening through Mission 3, letting every scene run (at 4x) and
  capturing one frame per shot into `Logs/autoplay/`.

## Known gaps (graybox)
- Scene framing is corrected automatically for the graybox (TD-025 addendum); a few close-ups still need a per-shot pass
  once characters have faces (BUG-034).
- Characters are capsules: facial expressions are written into every line (shown in small grey text under the
  subtitle) but can't be seen; gestures are simple procedural motions until the animation phase.
- No audio files: music and sound cues are named and shown on screen (♪) for review.
- Lighting doesn't change with time of day (the court lights "coming on" in 2.2 is in the shot notes only).
- The phone is a cinematic insert until the FINESS OS phone exists.
