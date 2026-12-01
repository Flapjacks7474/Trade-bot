# Campaign database: South Side Stories v1.0

The whole campaign as production data: every main mission, every side chain, what each needs and unlocks, the
decisions that carry forward, the relationships they move, the endings, and what a save must hold. Built from
**South Side Stories v1.0** (`Documentation/Story/SouthSideStories_v1.0.md`, Part XI items 1–10).

How to read the status column:
- **Built**: in the Unity project (data, scenes, tests). Missions 1–3 only.
- **Written**: a full mission document exists in `Campaign/Missions/` (beginning/middle/end, dialogue, cinematic scripts,
  camera, objectives, encounters, NPCs, animations, rewards, branches, consequences, completion).
- **Outline**: only what v1.0 says, plus the production notes below. Nothing here is built.

Everything in the **Proposed** columns and sections is an expansion beyond v1.0 and waits for Omar's OK (StoryBible.md
logs each one). Mission ids for unwritten missions are reserved now so flags and prerequisites can point at them.

## Main campaign (30 missions, five acts)

### Act 1: Coming Home (Southside)
| # | Id | Title | Status | Prerequisites | Unlocks | Key decision (v1.0 / proposed) | Carried forward |
|---|---|---|---|---|---|---|---|
| 1 | `mission.act1.home_aint_home` | Home Ain't Home | **Built** | New game | M2; side Grandma's Errand | Malik's envelope at Lou's: stand / let Lou handle it / pay (proposed) | `act1.m01.*` (Malik's anger, Lou's trust, the bigger demand in M6) |
| 2 | `mission.act1.old_friends` | Old Friends | **Built** | M1 | M3; side First Recording | Nia: apologize / truth / flirt; promise to come (proposed) | `act1.nia.promised_jam`, `act1.lou.asked_about_marcus` |
| 3 | `mission.act1.first_impressions` | First Impressions | **Built** | M2 | M4; sides Spar Day, Porch Lights | How the fight starts (talk / stand / swing first); how it ends (offer a hand / walk away / "tell Goldie I said hi") (proposed) | `act1.m03.*`, `act1.goldie_aware` |
| 4 | `mission.act1.the_introduction` | The Introduction | Outline | M3 (`act1.goldie_aware`) | M5; Goldie's chain | Goldie offers work; v1.0: Xavier **declines** (fixed). Proposed: *how* he declines (respectful / cold) | Goldie Respect; opens Goldie's chain |
| 5 | `mission.act1.family_business` | Family Business | Outline | M4 | M6; **first major vehicle** | Marcus offers money; v1.0: Xavier refuses money but gets the car keys. Proposed: keep or give back the envelope Marcus leaves | Marcus Trust/Affection; `act1.ruth.told_truth` changes Grandma's side of the scene |
| 6 | `mission.act1.southside_problems` | Southside Problems | Outline | M5 | M7 | Resolve a business dispute (proposed: Mr. Hector's store). Goldie denies ordering the pressure | First clue: the crews aren't independent. `act1.m01.paid_malik` makes the demand bigger |
| 7 | `mission.act1.the_first_warning` | The First Warning | Outline | M6 | Act 2 (M8, M10, M12, M13 in any order, proposed) | Price questions Xavier; v1.0: he **denies** involvement | Police attention starts; Price relationship |

### Act 2: The Five (all districts)
| # | Id | Title | Status | Prerequisites | Unlocks | Key decision | Carried forward |
|---|---|---|---|---|---|---|---|
| 8 | `mission.act2.east_ridge` | East Ridge | Outline | M7 | M9; Verde's chain; East Ridge district | Verde's business offer (accept / decline) (proposed) | Verde relationship; business system |
| 9 | `mission.act2.business_as_usual` | Business as Usual | Outline | M8 | — | Investigate a business dispute (proposed: whose side) | Verde trust; a financial clue for M15 |
| 10 | `mission.act2.west_end` | West End | Outline | M7 | M11; Blade's chain; West End district | **Boss fight: Blade** (v1.0). Blade becomes a recurring rival | Blade Rivalry; see Open question 1 (Porch Lights) |
| 11 | `mission.act2.no_easy_way_out` | No Easy Way Out | Outline | M10 | — | v1.0: help Darius **or** protect his growing reputation | Darius relationship (feeds M18 and Darius's chain) |
| 12 | `mission.act2.downtown_business` | Downtown Business | Outline | M7 | Blueprint's chain; Downtown district | Private meeting; Blueprint knows Marcus | Blueprint relationship |
| 13 | `mission.act2.two_rings` | Two Rings | Outline | M7 | Two Rings' chain; The Heights district | Two Rings recognizes the surname ("Marcus always did have a plan", clue) | Two Rings relationship |
| 14 | `mission.act2.five_corners` | Five Corners | Outline | M8, M10, M12, M13 | M15 | Someone provokes the crews at a gathering; v1.0: the player navigates it | Crew standings; the provocateur thread (Ace's network, proposed) |
| 15 | `mission.act2.the_missing_piece` | The Missing Piece | Outline | M14 | M16 | Price shows the financial links; one unidentified person behind them | Price trust |
| 16 | `mission.act2.old_photographs` | Old Photographs | Outline | M15 | Act 3 | The photo of Marcus with future crew members (clue). Grandma's line (v1.0, fixed) | Grandma relationship; `story.photo.marcus_with_crews` |

### Act 3: Blood and Loyalty
| # | Id | Title | Status | Prerequisites | Unlocks | Key decision | Carried forward |
|---|---|---|---|---|---|---|---|
| 17 | `mission.act3.family_matters` | Family Matters | Outline | M16 | M18 | Marcus offers a larger role (proposed: accept a piece / refuse) | **Ending A availability** (proposed) |
| 18 | `mission.act3.a_friend_in_need` | A Friend in Need | Outline | M17 | M19 | v1.0: **two outcomes** for Darius | Darius lost or saved (endings, Darius's chain "Better Days") |
| 19 | `mission.act3.broken_trust` | Broken Trust | Outline | M18 | M20 | Nia's evidence; v1.0: Xavier first refuses to believe her. Proposed: how he treats her afterwards | Nia relationship (ending B/C evidence) |
| 20 | `mission.act3.the_price_of_loyalty` | The Price of Loyalty | Outline | M19 | M21 | Goldie: someone feeds the crews conflicting information; Marcus knows more | Goldie alliance (ending C) |
| 21 | `mission.act3.the_wrong_enemy` | The Wrong Enemy | Outline | M20 | M22 | Blade attacks someone close (proposed: who depends on earlier choices); confront Blade | Blade's source: "someone he trusted" |
| 22 | `mission.act3.the_circle` | The Circle | Outline | M21 | M23 | Blueprint admits Marcus's influence ("who put them there", v1.0) | Clue |
| 23 | `mission.act3.grandmas_secret` | Grandma's Secret | Outline | M22 | M24 | **Grandma's revelation** (full screenplay required by v1.0): the father disappeared, Marcus took responsibility | Grandma relationship |
| 24 | `mission.act3.the_last_piece` | The Last Piece | Outline | M23 | Act 4 | Ace offers proof; the meeting is an ambush; Ace disappears (v1.0). Pays off the SUV (ADD-005) | Ace's fate open |

### Act 4: The Man Behind the War
| # | Id | Title | Status | Prerequisites | Unlocks | Key decision | Carried forward |
|---|---|---|---|---|---|---|---|
| 25 | `mission.act4.the_truth` | The Truth | Outline | M24 | M26 | **Marcus's betrayal scene** (v1.0 dialogue, fixed). Reveal flag `story.chairman.identity_revealed` (code-guarded, TD-015) | Everything |
| 26 | `mission.act4.everybodys_watching` | Everybody's Watching | Outline | M25 | M27 | v1.0: decide which characters to trust; crews split | Per-crew stance toward Marcus (ending C) |
| 27 | `mission.act4.no_more_secrets` | No More Secrets | Outline | M26 | M28 | Grandma's turning point (v1.0 line, fixed) | Grandma relationship |
| 28 | `mission.act4.the_fall` | The Fall | Outline | M27 | M29 | Inner circle; characters decide their loyalty | Who survives (proposed) |
| 29 | `mission.act4.brothers` | Brothers | Outline | M28 | M30 | Marcus's final offer; **final confrontation, outcome from earlier choices** (v1.0) | Ending route |

### Act 5: The South Remembers
| # | Id | Title | Status | Prerequisites | Unlocks | Key decision | Carried forward |
|---|---|---|---|---|---|---|---|
| 30 | `mission.act5.the_last_word` | The Last Word | Outline | M29 | Ending; post-game | The final encounter varies (v1.0: Marcus, the remaining crew leaders, the police, a family decision, Franklin's future) | One of four endings |

## Endings
v1.0 fixes the four endings and their final scenes. It doesn't fix the conditions; the logic below is **Proposed**.

| Ending | v1.0 outcome | Proposed condition |
|---|---|---|
| A: Blood Over Everything | Xavier takes the organization; Marcus removed; feared | At M30 the player chooses to take control. Available only if Xavier accepted something from Marcus in M17 or the player's Fear is high (`rep.fear` ≥ threshold) |
| B: Family First | Xavier exposes the organization, refuses control; Marcus survives, broken relationship; Grandma: "You finally figured out what matters." | Choose to expose (with Price or Nia's evidence from M19) and Grandma Trust ≥ threshold |
| C: No Kings | Organization dismantled; crews lose their center; Marcus disappears | Choose to dismantle with at least three crews turned against Marcus in M26 (Goldie's alliance from M20 counts) |
| D: The Last Brother | Destructive choices, lost relationships: the brothers fight, Marcus dies; Grandma and the photograph | Forced when important relationships are lost: at least three of Darius lost (M18), Nia's chain ended badly, Grandma Trust below zero, Lou Trust below zero. Otherwise not reachable |

The mission documents for M29 and M30 will define the thresholds; the four final scenes need full screenplays (v1.0 Part IX).

## Side mission chains (v1.0 Part VI)
Chains unlock from the main story; each mission in a chain needs the one before it. Proposed unlock points are chosen
so a chain never reveals more than the main story has.

| Chain | Missions (v1.0) | Opens after (proposed) | Notes |
|---|---|---|---|
| Grandma Ruth's Stories | The Old House → Sunday Dinner → Old Memories → What Your Brother Was → Family Portrait | M5 (Old House) | "What Your Brother Was" after M23; "Family Portrait" after the ending (its scene depends on it) |
| Lou's Barbershop | Shop Talk → The Missing Clippers → Neighborhood Business → Everybody Knows Lou → The Last Cut | M4 | The Last Cut unlocks barbershop customization |
| Darius's Story | Bad Timing → Fast Money → Old Habits → Brothers in Trouble → Better Days | M6 | Fast Money ties to his sneaker resale (ADD-013); Better Days depends on M18 |
| Nia's Story | The Event → Connections → Behind the Scenes → Complicated → Where We Stand | M7 | Complicated is the romance choice; starts warmer or colder from M2 |
| Goldie's Story | Southside Pride → The Reputation → Respect → The Neighborhood | M4 | Respect is a fighting challenge |
| Verde's Story | Numbers → The Investment → The Partnership | M8 | The Investment unlocks legitimate businesses |
| Blade's Story | Heavy Hands → No Shortcuts → Earned Respect | M10 | Earned Respect is the Blade rematch |
| Blueprint's Story | The Invitation → The Guest List → Fine Print | M12 | Fine Print is a business mystery |
| Two Rings' Story | Nightlife → The Collection → All Eyes on Me | M13 | The Collection and the car meet use the vehicle systems |

**Built side content (kept from the earlier chapter 1, CHG-009/010):** Grandma's Errand (after M1), First Recording →
Prove Yourself (Tone's studio and Big Reece's venue, after M2), Spar Day with Dre (after M3), Porch Lights (Junior and
Blade on Ms. Tate's porch, after M3; see Open question 1).

## Relationship data
Tracked with the existing relationship system (Trust, Respect, Loyalty, Affection, Fear, Resentment, Rivalry,
Friendship per character) and reputation (FaceCard Respect, Fear, Loyalty, Influence, Notoriety, ThreatLevel).

| Character | Moved in M1–M3 (built) | Main later missions (outline) |
|---|---|---|
| Grandma Ruth | M1 truth (+Trust, +Affection) | M5, M16, M23, M27, ending B |
| Lou | M1 standoff (± Trust/Respect) | Lou's chain |
| Darius | M2 (+Friendship), M3 (+Friendship; offering Malik a hand +1) | M11, M18, Darius's chain, ending D |
| Nia | M2 sidewalk (Affection/Trust), M3 backpacks (+Affection) | M19, Nia's chain, ending B/D |
| Malik | M1 (Resentment, Rivalry), M3 aftermath (Resentment) | M6 (proposed), Goldie's chain |
| Marcus | — (declined call, M1) | M5, M17, M25, M29 |
| Goldie | — (hears about Xavier, M3) | M4, M6, M20, Goldie's chain |
| Verde, Blade, Blueprint, Two Rings | — | Their Act 2 missions and chains |
| Det. Elena Price | — | M7, M15, ending B |
| Ace | — | M24 |

## Save-state requirements
What a save must hold for the campaign (already true of the save system unless marked):
- Mission progress per mission: status, chosen branch, completed objectives, attempts, last failure (built).
- Story flags: every decision flag (`act1.*`, later `act2.*`...), clue flags (`clue.*`), scene flags
  `cutscene.<id>.seen` (value = attempt number for per-attempt scenes), tutorial flags (`tutorial.tip.*`) (built).
- Granted-reward ledger, including dialogue (`dialogue.*`), scene (`cinematic.*`) and objective (`objective.*`) effects, so
  nothing is granted twice after a load (built).
- Relationships, reputation, money, contacts, wardrobe, vehicles, clock, player position, NPC positions (built).
- Not saved: a scene in progress (saving is blocked during scenes, fights and races); the cooler in Xavier's hands
  (cosmetic).
- Later: chosen ending, post-game state, New Game+ carry-over (planned with M30).

## Flag naming
`act<N>.m<NN>.<what>` for a mission's decisions, `act<N>.<character>.<what>` for character beats, `clue.<what>` for
clues, `cutscene.<scene id>.seen` for scenes, `story.<what>` for story-wide facts. The reveal flag keeps its code name
(`story.chairman.identity_revealed`, TD-015) and now means "Marcus is revealed".
