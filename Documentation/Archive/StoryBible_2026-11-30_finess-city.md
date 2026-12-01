# Story Bible — CONFIDENTIAL (contains the Act 4 reveal)

> Writers and QA only. Nothing in this file may surface in-game before its act. The reveal flag
> `story.chairman.identity_revealed` is code-guarded (TD-015).
>
> **Source of truth:** the story bible in the Master Plan doc (2026-11-28), which follows Omar's storyline directive:
> five acts (Coming Home, The Five, Blood & Loyalty, The Reveal, The South Remembers), the brother eight years older
> who secretly controls the five crews, and Grandma Ruth as the keeper of the past. It replaces the eight-chapter
> version, kept at `Archive/StoryBible_2026-11-11_eight-chapters.md`.
>
> **Implementation notes:** Chapter 1's six missions are the Act 1 missions marked ✓ below. The reveal guard in code
> still uses the old numbering (chapter ≥ 7 + the reveal mission); it moves to Act 4 when Act 2 content is built.
> Crew leader profiles in full: `CharacterDatabase.md`. Original characters only in the commercial build (TD-020).

## The protagonist (TD-019)
**Xavier Omari Hayes**, stage and street name **XOmeezie** ("XO" from his initials, "Meezy" from Omari). Approved by
Omar on 2026-11-28; fixed by the story, not player-chosen. Grandma calls him "Xavier" or "baby"; Dre and the block say
"X"; the industry, promoters and posters say "XOmeezie"; police and paperwork say "Xavier Hayes". His childhood
nickname, which only family knows, is **"Baby X"** (it gives the Chairman away in Act 4). Born 2004; 8 years old in
summer 2012; 22 when he comes home. Visual reference: `ArtSource/Reference/player_xomeezie_reference.png`.

A crime drama about two brothers: one came home to make a name, the other spent fourteen years quietly running the city to keep his family safe, and every door that opens for the younger one was opened by the older.

**Setting.** Finess City, Georgia: a fictional city built from Atlanta's Southside and its surrounding counties, present day. Eight districts; the story starts in Southside.

**Premise.** Xavier Omari "XOmeezie" Hayes, 22, comes back to Southside after fourteen years away, broke, with a duffel bag and a notebook of songs. He moves in with Grandma Ruth. His brother Marcus, 30, the family's success story, owns Avery Holdings and is buying up Southside blocks "before the developers do." Five crews run the city. Above them sits the Southern Table, a council that settles their wars, run by a man none of the leaders has ever seen: the Chairman. Marcus is the Chairman.

### The Hayes family

- **Pecan Street, summer 2012.** Southside's old boss, Deacon Odell Pruitt, is collapsing and five younger crews are fighting over the pieces. The boys' father, Calvin, is arrested holding a package for Deacon. Grandma's house is going to auction over a debt Calvin owed the wrong people. A drive-by during the war hits the Pecan Street porch.
- **The deal.** Marcus, 16, goes to the men owed the money and offers himself: he can count, he can keep a ledger, and he is not afraid. He pays the debt by working for them. The price is that he leaves the family house and never brings his work home. Their mother, Denise, takes 8-year-old Xavier to Memphis to get him away from it.
- **Fourteen years.** Marcus becomes the broker every crew needs, then builds the Southern Table so that no crew can ever win outright again and no war ever reaches a porch again. He visits Xavier in Memphis, sends money, calls every birthday and pays for his first studio session. To Xavier he is the one person who never left.
- **Coming home.** Denise dies last spring. Xavier comes back to the only family he has left.

### Marcus "Avery" Hayes: the brother

- **Who he is:** charming, patient, protective, quietly funny, never raises his voice. Dresses like money without logos. Remembers everyone's kids' names.
- **What he wants:** a South where nobody's grandmother loses a porch to a street war. He genuinely cut the city's shootings by forcing disputes to the table.
- **What he hides:** the Table runs on fear, blackmail and the occasional disappearance. He has hurt people to keep the balance, and he has decided that is the cost.
- **Why he manipulates Xavier:** Xavier's rise threatens the balance. A Southside kid winning fights and making music becomes something every crew wants to own. Marcus steers him (the showcase invitation, matchups, deals) to keep him safe and useful, and eventually sacrifices a friend of Xavier's to stop a war.
- **His flaw:** he cannot imagine anyone running the South better than him, including his brother.
- **How players should feel:** love him in Act 1, rely on him in Act 2, defend him in Act 3, understand him in Act 4, and still have to decide what to do with him.

### Grandma Ruth Hayes: the keeper of the past

- 71, widowed young, church on Sunday, greens on the stove, sees everything from her porch.
- **Her secret:** in the 1980s and 90s she kept the books for Deacon Odell's numbers house on Pecan Street. She left that life and never spoke of it. She taught Marcus to keep a ledger when he was 12.
- **Her role in the mystery:** the Southern Table's tribute system uses her old ledger notation. In Act 3 she recognizes it and understands what Marcus became. She keeps the **Red Ledger**, her record of the 2012 deal: who Marcus paid, who he gave up, who disappeared.
- **Her dilemma:** protect the grandson who saved her house, or save the grandson walking into the fire. What she does with the Red Ledger depends on how Xavier has treated her and the neighborhood.

### Main cast

| Character | Role | Wants | Flaw | Arc |
|---|---|---|---|---|
| Xavier "XOmeezie" Hayes | Protagonist; rapper and fighter | A name of his own, and family | Trusts family blindly; quick temper | From proving himself to deciding what kind of man runs the South |
| Marcus "Avery" Hayes | Brother; secretly the Chairman | Peace through control | Can't let go of control | From hero to villain to tragic figure; his fate is the player's choice |
| Ruth Hayes | Grandmother | Both grandsons alive | Keeps secrets to protect people | From silence to telling the truth |
| Calvin Hayes | Father; paroled in Act 3 | Forgiveness, a second chance | Weak, owes everyone | Knows what Marcus did in 2012; can help or betray |
| Dre | Best friend since childhood | To come up with Xavier | Jealous if left behind | Loyal brother-in-arms, or the friend Marcus sacrifices |
| Rell | Rival rapper and fighter | To be the one who makes it | Never forgets a slight | Enemy, reluctant ally or friend, set by how Xavier treats him |
| Lou | Barber, neighborhood memory | Keep Southside's history alive | Talks too much | Gives the first hints; his shop can burn in Act 3 |
| Tone | Producer | Make one great record | Cold, demanding | Gatekeeper of the music career |
| Big Reece | Fight promoter, trainer | Find a real champion | Owes the Table | Mentor who is quietly reporting to the Chairman |
| Nia | Promoter | Get out of Finess City on top | Transactional | Unknowingly carries the Chairman's invitations; can turn informant |
| Solomon "Solo" King | Music executive | Survival | Cowardice | Recognizes Xavier's face, vanishes, holds the key testimony |
| Maya Reyes | Investigative reporter; romance option | Expose Avery Holdings | Puts the story first | Ally, love interest, or a reason Xavier loses Marcus's protection |
| Det. Angela Ward | Police detective, Table task force | Bring down the Table | Will use anyone | Ally, handler or the person who arrests Xavier |
| Deacon Odell Pruitt | The old boss, now in a nursing home | To be remembered | Bitter | Tells the 2012 story his way, a half-truth that points away from Marcus |

## The five crews

Each crew is a different answer to the same question, "what does it take to own the South?", and each wants something different from Xavier.

| Crew | Leader (original character) | Territory and HQ | Look | Fighting style | Money |
|---|---|---|---|---|---|
| The Crown Syndicate | Aurelius "Goldie" Crane | Crown Center downtown; Crown Tower | Black and gold, tailored, quiet luxury | Boxing: clean, technical, counters | Labels, lounges, property |
| The Slime Circle | Jaylen "Verde" Moss | East End; Slime House | Purple and lime, designer streetwear, bold hair | Kung fu and unorthodox hybrids: feints, flow | Independent labels, fashion, events |
| The Slaughterhouse | Silas "Blade" Mercer | Southside; The Yard | Red and black, workwear, boots | Muay Thai and MMA: clinch, knees, elbows | Gyms, fight venues, security, auto shops |
| The 4PF Empire | Darius "Blueprint" Hale | Westside; The Blueprint | Blue and white, athletic, clean sneakers | Kickboxing and taekwondo: speed, kicks | Clothing brand, restaurants, talent |
| The Tru Alliance | Cornelius "Two Rings" Bishop | North Heights and Old Town; The Estate | Emerald and gold, old money, big rings | Wrestling and judo: power, throws | Nightclubs, real estate, hospitality |

The casting references from your directive stay in the data behind the rights gate and are not written into the story.

**The Crown Syndicate.** Goldie believes power is ownership: of masters, buildings, people. *Lieutenants:* Penny Vaughn, the money mind who wants the crew fully legit, and Mink Ellis, the boxer-enforcer. *Internal conflict:* Penny is quietly selling Goldie out to the feds to save the legal businesses. *With Xavier:* offers him a record deal that would own him. *Boss fight:* Crown Tower ballroom, glass walls over the skyline; Goldie takes his watch off before the bell. Signature: "Gold Standard" counter combo.

**The Slime Circle.** Verde values loyalty above everything and runs his crew like a family band. *Lieutenants:* Kiki Ashford, creative director, and Trey "Smoke" Daniels, a hothead. *Internal conflict:* someone inside is informing; Verde's paranoia nearly tears the crew apart. *With Xavier:* kindred spirits; Verde respects his music before his fists, then tests his loyalty. *Boss fight:* the Slime House rooftop studio in neon; Verde switches stance mid-combo. Signature: "Snake Bite" feint chain.

**The Slaughterhouse.** Blade runs Southside with discipline and a code: no civilians, no snitching, settle it with hands. *Lieutenants:* Big Mike Odom, the old-head gym owner, and Junior Mercer, Blade's nephew who wants a war. *Internal conflict:* Junior is breaking the code behind Blade's back. *With Xavier:* this is his home block; they see him as theirs, or a traitor. *Boss fight:* The Yard pit, chain-link and car headlights. Signature: "Butcher's Hook" clinch knee and elbow.

**The 4PF Empire.** Blueprint is the hustler-CEO: expand or die. *Lieutenants:* Tasha "Stitch" Monroe, who runs the clothing line, and Dante "Ledger" Price, who moves the money. *Internal conflict:* the brand is laundering money, and Stitch wants out. *With Xavier:* business partner offers, investment in his music, a clothing collab. *Boss fight:* The Blueprint warehouse runway, flashbulbs. Signature: "Blueprint" spinning kick.

**The Tru Alliance.** Two Rings is the old guard who remembers Deacon Odell and wants the old order back. *Lieutenants:* C.J. Bishop, the reckless heir, and Vera Lane, who runs the restaurants and knew Grandma Ruth on Pecan Street. *Internal conflict:* succession, C.J. against Vera. *With Xavier:* they know his family history better than he does; Vera is a source of clues. *Boss fight:* the Estate's private dining room, chandeliers and long tables. Signature: "Two Rings" table slam.

## Timeline

The story spans 40 years of backstory and about six in-game months; read top to bottom in order.

| When | Event |
|---|---|
| 1985–2001 | Ruth Hayes keeps the books for Deacon Odell's numbers house on Pecan Street, then leaves that life for the church |
| 1996 | Marcus is born |
| 2004 | Xavier is born |
| 2008 | Ruth teaches 12-year-old Marcus to keep a ledger |
| Summer 2012 | Pecan Street crisis: Deacon's empire collapses, five crews go to war, Calvin is arrested, the drive-by hits the porch, the house faces auction. The photograph of the two boys is taken weeks before |
| Fall 2012 | Marcus makes the deal; Denise takes Xavier to Memphis; Grandma moves to Magnolia Avenue. Ruth writes the Red Ledger |
| 2013–2019 | Marcus works for every crew, becomes the broker, quietly buys property as Avery Holdings |
| 2020 | Marcus founds the Southern Table at a secret meeting in Old Town's Backroom. The crew leaders know only "the Chairman" |
| 2020–2025 | Shootings in Finess City fall; the Table takes a cut of everything; people who threaten the balance disappear |
| Spring 2026 | Denise dies. Marcus pays for the funeral |
| Act 1 (week 1–3) | Xavier comes home. Grandma, Lou, Dre, Rell, the first fights, the first demo. Marcus welcomes him back |
| Act 2 (months 1–3) | The showcase at Crown Tower; Solo vanishes; Xavier deals with each of the five crews |
| Act 3 (months 3–4) | Calvin is paroled; Lou's shop burns; Dre's fate; Grandma recognizes the ledger notation; the crews turn on each other |
| Act 4 (month 5) | The reveal: Marcus is the Chairman |
| Act 5 (month 6) | The war for the Table and the ending |

## Acts and missions

44 main missions across five acts; under half are fights, and every act ends on a turn the player didn't see coming. Missions marked ✓ exist and are tested today.

### Act 1 — Coming Home

Small, personal conflicts on one Southside block; the street war is only rumor.

| Mission | Type | Hook and twist |
|---|---|---|
| Home Again ✓ | Story | Grandma's porch; the photo on the mantel she won't explain |
| Big Brother | Story, Drive | Marcus pulls up, takes Xavier to dinner, hands him the keys to an old Cruiser. He pays without looking at the bill |
| Southside Stories ✓ | Talk, Explore | Lou: "Somebody sits above all five" |
| Old Friends ✓ | Fight (tutorial) | Spar with Dre at the gym |
| Porch Lights | Rival, Fight | Junior Mercer shakes down Grandma's neighbor; Blade himself ends it and remembers Xavier's name |
| First Recording ✓ | Rival, Choice | Rell in Tone's booth: talk, stand your ground or fight |
| Prove Yourself ✓ | Fight | Big Reece's underground card against Brick |
| The Invitation ✓ | Story | Nia's showcase invite. Grandma flinches at "Crown Tower" |

### Act 2 — The Five

The showcase puts Xavier in front of all five leaders; each crew's arc can be played in any order.

| Mission | Type | Hook and twist |
|---|---|---|
| The Showcase | Story, Fight | Xavier performs; a brawl breaks out; Solo King stares and says "You got the Hayes jaw" |
| Where's Solo? | Investigate | Solo is gone by morning; three witnesses give three different stories |
| Contract (Crown) | Negotiate | Goldie's record deal: sign, counter or walk |
| Ghostwriter (Crown) | Infiltrate | Get into a Crown studio at night; find Penny's files on the feds |
| Crown Tower (Crown) | Boss | Goldie in the glass ballroom |
| East End Run (Slime) | Chase | Verde's van, a police tail, the river bridges |
| The Leak (Slime) | Investigate, Choice | Find the informant; expose Smoke or protect him |
| Rooftop (Slime) | Boss | Verde in the neon studio |
| Code of the Yard (Slaughterhouse) | Fight | A one-night tournament at The Yard |
| Junior's War (Slaughterhouse) | Choice, Chase | Junior plans a drive-by on a Westside porch, the 2012 nightmare again. Stop him, warn them, or let it happen |
| The Pit (Slaughterhouse) | Boss | Blade under headlights |
| Stitch Work (4PF) | Business | Launch an XO merch collab with Stitch; run the drop |
| Clean Money (4PF) | Infiltrate | Take Ledger's laundering book, for Blueprint or for Detective Ward |
| Runway (4PF) | Boss | Blueprint on the warehouse runway |
| Old Town Supper (Tru) | Talk | Dinner with Vera Lane, who knew Grandma "when she kept other people's books" |
| Heir Apparent (Tru) | Escort, Escape | Get C.J. out of a deal gone bad, or let him fall |
| The Estate (Tru) | Boss | Two Rings in the dining room |

Throughout Act 2 Marcus helps: a lawyer when Xavier is arrested, a word that ends a beef, a gym that suddenly has room. Every favor is the Table steering him.

### Act 3 — Blood & Loyalty

The crews turn on each other and on Xavier; someone is clearly moving the pieces.

| Mission | Type | Hook and twist |
|---|---|---|
| Out on Parole | Story | Calvin comes home. Marcus won't sit at the same table |
| Smoke in the Shop | Investigate | Lou's barbershop burns; the evidence points at a crew, too neatly |
| The Missing Records | Investigate | With Maya: Avery Holdings owns half of Southside, and pays Grandma's property taxes |
| The Restoration | Investigate | The restored photo shows a scar on the bigger boy's hand. Calvin has one too (red herring) |
| County Line | Escape, Chase | Find Solo at the County Line Motel just as the Table's cleaners arrive |
| What Grandma Saw | Story | Grandma sees a Table tribute note in her own old notation and goes silent |
| Five Against One | Survival fight | The leaders unite against Xavier after a leak he didn't cause |
| Dre's Choice | Choice | Dre cut a side deal with a crew. Cover for him or cut him loose |
| Funeral in Southside | Story | The Table's answer to the war: Dre (or Rell, or Lou, depending on choices) is killed or put in the hospital |

### Act 4 — The Reveal

One week where everything players believed is turned over.

| Mission | Type | Hook and twist |
|---|---|---|
| The Chairman Calls | Story | A voice-only call uses Xavier's childhood nickname, "Baby X," that only family knows |
| What Grandma Knows | Story | Grandma tells the Pecan Street story. Whether she hands over the Red Ledger depends on trust |
| The Backroom | Infiltrate | Sneak into the Table meeting in Old Town. The Chairman's chair is empty. Then Marcus walks in |
| Brothers | Talk, Choice | No fight: Marcus explains everything. Listen, accuse or swing |
| The Offer | Choice | Marcus offers Xavier a seat at the Table, half the South |

### Act 5 — The South Remembers

The player's alliances, the Red Ledger and every relationship decide how the war ends.

| Mission | Type | Hook and twist |
|---|---|---|
| Choose Your Side | Negotiate | Rally the crews that trust you; some won't come |
| Night of the Table | Multi-crew battle, Chase | The assault on Avery Holdings tower, or its defense |
| Grandma's Porch | Escape, Fight | The Table's cleaners come for the Red Ledger at Grandma's house |
| Pecan Street | Final boss, Choice | The empty lot where the old house stood: fight Marcus, or talk him down |
| The South Remembers | Epilogue | The ending the player earned |

**Side content (outside the main line):** Grandma's errands, loyalty missions for Dre, Rell, Nia and Maya, crew favors, the music career (Tone, shows, the label), underground fight ladder, street racing ladder, car meets, basketball at Magnolia Courts, businesses, random encounters.

## Twists and clues

The reveal must feel inevitable on a second look: every clue below is visible the first time, and each has an innocent explanation until Act 4.

### Major twists

- **Act 2:** Solo King disappears after recognizing Xavier. The Table moved him; he is alive.
- **Act 3:** Calvin looks like the Chairman: the scar, the 2012 history, his lies. He is only a weak man hiding debts.
- **Act 3:** Big Reece, Xavier's mentor, has been reporting every fight to the Table.
- **Act 3–4:** Grandma once kept the books for Deacon Odell, and the Table runs on her system.
- **Act 4:** Marcus is the Chairman.
- **Act 4:** Marcus ordered the Act 3 death or injury, to stop a war that would have killed more people.

### Clue map

| Act | Clue the player sees | Innocent reading | Truth |
|---|---|---|---|
| 1 | The photo: "M.A.H. & baby, summer '12" | A cousin, an old neighbor, "Mah" as a nickname | Marcus Avery Hayes |
| 1 | Marcus pays without looking and never says where his office is | He's rich and modest | Avery Holdings is a front |
| 1 | Close-up: a pale scar across the back of Marcus's right hand | A childhood accident | The same scar on the bigger boy in the restored photo |
| 1 | Lou: "Somebody sits above all five" | Barbershop talk | The Table |
| 1 | Grandma flinches at "Crown Tower" | Points at the Crown Syndicate | She knows who built half of downtown's deals |
| 2 | Nia's invitation arrives the day after Marcus asks about the demo | Coincidence | Marcus sent it through her |
| 2 | Marcus's lawyer arrives before Xavier makes his phone call | Marcus is well connected | The Table watches him |
| 2 | Vera Lane: "Ruth kept other people's books" | Grandma did bookkeeping | Deacon Odell's numbers house |
| 3 | Avery Holdings pays Grandma's taxes | A charity, or Marcus helping quietly | Marcus's company, Marcus's money |
| 3 | The restored photo's scar | Calvin's scar (red herring) | Marcus's scar |
| 3 | Grandma's silence after seeing the tribute note | She's scared of the crews | She recognized her own notation |
| 3 | Marcus is never reachable on the nights the Table meets | Business travel | He's at the Table |
| 4 | The Chairman says "Baby X" | Someone who knew the family | Only Marcus and Grandma use it |

## Choices, consequences and endings

Every ending is earned from saved decisions and relationship values across all five acts, never from one last button.

### Key choices

| Choice | When | Carries into |
|---|---|---|
| Rell: talk, stand ground or fight | Act 1 | Rell's arc: friend, rival-ally or enemy who helps the Table in Act 5 |
| Sign with Goldie, counter or walk | Act 2 | Music career path; Crown's attitude; who owns Xavier's masters |
| Expose or protect Smoke | Act 2 | Slime Circle trust; whether the informant feeds Detective Ward or the Table |
| Stop Junior's drive-by, warn the target, or let it happen | Act 2 | Blade's respect; a Westside family alive or a grieving witness later; neighborhood mood |
| Ledger's book to Blueprint or to Detective Ward | Act 2 | 4PF alliance, or evidence for the dismantle ending |
| Save C.J. or let him fall | Act 2 | Tru Alliance succession: C.J. owes you, or Vera takes over and owes you |
| Spare or finish each crew leader after the boss fight | Act 2 | Who can be rallied in Act 5; Fear versus Respect |
| Cover for Dre or cut him loose | Act 3 | Whether Dre or someone else is the Table's victim |
| How Xavier treats Grandma (visits, errands, honesty) | All acts | Whether she hands him the Red Ledger, burns it, or gives it to Marcus |
| Trust Maya with the story | Act 3 | Romance, and whether the press can take down Avery Holdings |
| Listen, accuse or swing at Marcus | Act 4 | Marcus's trust; which endings stay open |
| Accept, refuse or fake-accept the Offer | Act 4 | The Act 5 battle sides |

### Endings

| Ending | Earned by | What happens |
|---|---|---|
| Brothers | High Grandma trust; Solo spared; listened to Marcus; refused the Offer without violence | Marcus dissolves the Table and turns himself in. Family dinner at Grandma's, one empty chair |
| The New Table | Three or more crews allied; high Fear and influence; accepted or seized the Offer | Xavier takes the Chairman's seat. The city is quiet. Grandma stops answering his calls |
| Burn It Down | Red Ledger, Solo's testimony and Ledger's book delivered to Detective Ward | The Table falls in court; Marcus is arrested; the crews fight over the pieces and the streets get worse before they get better |
| Blood | High resentment toward Marcus, or Grandma hurt in Act 5 | Xavier beats Marcus on Pecan Street and decides whether he walks away from that lot alive |
| Nobody Owns the South | Music career high; chose family over power at least three times | Xavier walks away from the Table, leaves it to the crews and takes Grandma to the stage of his first big show |

Each ending is followed by an epilogue that reflects each crew, each friend and the neighborhoods according to choices. Play continues after the ending (New Game+ and post-story activities).

