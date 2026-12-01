# Mission Database

The campaign follows **South Side Stories v1.0**. This page lists what is in the game data today; the full 30-mission
plan, side chains, endings and save data are in `Campaign/CampaignDatabase.md`, and each written mission has its own
document in `Campaign/Missions/`.

Every mission has a cause, purpose, prerequisites, objectives (with triggers, and since TD-026 an optional story order),
optional objectives, failure conditions, a recovery rule and rewards. Rewards are granted once (reward ledger). Replays
are sandboxed.

## Act 1: Coming Home (built 2026-12-01; data `Data/Missions/act1.json`)
| # | Id | Title | Objectives (in story order) | Branches | Failure → recovery | Rewards / consequences |
|---|---|---|---|---|---|---|
| 1 | `mission.act1.home_aint_home` | Home Ain't Home | Come home (opening scene, cp) · Visit Grandma Ruth · *Look at the family photos* · *Explore the neighborhood (Ms. Tate)* · Walk through Southside (Marcus calls) · Visit Lou's (scene) · the standoff's outcome scene | **stand** / **lou** / **pay** (Malik's envelope) | can't fail | Contacts Lou and Grandma, Respect +1; stand: Lou respect/trust, Malik resentment/rivalry, Respect +1; lou: Lou +1/+1, Malik resentment; pay: −$40, Lou trust −1. Photo clue flag |
| 2 | `mission.act1.old_friends` | Old Friends | Meet Darius (scene, cp) · Talk to Lou · Learn about the neighborhood · Meet Nia · Visit the courts (scene) · *Shoot around* · Catch up with Darius (scene) | — | can't fail | Contacts Darius and Nia, Darius friendship +3; Nia's answers move affection/trust; promise flag |
| 3 | `mission.act1.first_impressions` | First Impressions | Head home for the night (cp) · Go to the Jam (scene, cp) · *Hand out backpacks* · Join the 3-on-3 (cp) · Win the fight against Malik · *Block · Dodge · Combo · Throw* · Head home · (Goldie's scene) | fight start and aftermath are dialogue choices (flags) | lose to Malik → "Run it back" scene, restart from the checkpoint | Respect +3, Darius friendship +2, `act1.goldie_aware`; aftermath: offer a hand (Respect +2, Darius +1), walk away (Respect +1) or the message for Goldie (Fear +2, Malik resentment +3) |

## Side content (built; data `Data/Missions/chapter1.json`, kept from the earlier chapter 1, CHG-010)
| Id | Title | Opens after | Objectives | Branches | Rewards / consequences |
|---|---|---|---|---|---|
| `mission.side.grandmas_errand` | Grandma's Errand | Mission 1 | Pick up the prescription · bring it home | — | −$15 copay, Grandma trust/affection, `side.grandmas_errand.done` |
| `mission.ch1.first_recording` | First Recording | Mission 2 | Reach the studio (cp) · deal with Rell (cp) · [fight] beat Rell · record the demo | **talk** / **stand_ground** / **fight** | as before (Tone respect, first demo) |
| `mission.ch1.prove_yourself` | Prove Yourself | First Recording | Find the venue · sign up with Big Reece · beat Brick | — | $500 purse, Respect, Fear, Notoriety, contact Reece |
| `mission.ch1.old_friends` | Spar Day (was "Old Friends") | Mission 3 | Meet Dre · reach the gym · *block · combo · throw* · win the spar | — | $100, Dre friendship, `ch1.tutorial_complete` |
| `mission.ch1.porch_lights` | Porch Lights | Mission 3 | Check on Ms. Tate · confront Junior · beat Junior · talk to Blade | — | Ms. Tate trust, Blade respect, Respect +4, `ch1.blade_met` (see StoryBible open question 1) |

## Retired (kept in the data, switched off)
`mission.ch1.home_again`, `mission.ch1.southside_stories` and `mission.ch1.the_invitation` (the Finess City chapter 1)
only start if the story flag `legacy.ch1_main` is set before a new game, which only tests do.

## Trigger conventions
`location.<district>.<place>` · `interact.<place>.<thing>` · `dialogue.<dialogue id>.<event>` · `fight.won|lost.<fighter>`
· `combat.tutorial.<step>` (blocked, dodged, combo, thrown) · `cutscene.<scene id>.done`. `GameContentLoader.CrossCheck`
fails the build if an objective's trigger can't be produced.
