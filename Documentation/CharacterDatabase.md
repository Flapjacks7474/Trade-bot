# Character Database

## Two content configurations (decision 2026-11-28, TD-020)
- **Commercial configuration (default, the one we build and ship):** every character is original. The five crew
  leaders are Goldie, Verde, Blade, Blueprint and Two Rings, with their own names, faces, bodies, voices, backstories
  and fighting styles below. No real person's name, likeness, voice or music appears.
- **Licensed configuration (optional, inactive):** Omar's original creative inspiration — Future, Young Thug,
  21 Savage, Lil Baby and 2 Chainz — kept as `CastingReference` on each leader in `crews.json`. It switches on per
  leader only when `LikenessRightsCleared` is true, which requires a signed agreement on file (ASSET_REGISTER.md). All
  five are false. See `Documentation/LicensedContent.md`.

The inspiration artists shape each leader's *role and energy* only. Original leaders must not copy an artist's face,
tattoos, hairstyle, signature jewelry, catchphrases, ad-libs, logos or music. Character artists get the profiles
below, never photos of the artists.

## The protagonist
| Field | Value |
|---|---|
| Full name | **Xavier Omari Hayes** (first Xavier, middle Omari, last Hayes) |
| Stage / street name | **XOmeezie** |
| What people call him | Grandma: "Xavier" or "baby". Dre and the block: "X". Industry, promoters, posters: "XOmeezie". Police and paperwork: "Xavier Hayes". |
| IDs | `fighter.player` (DisplayName "XOmeezie"), `look.player.default`, `PlayerIdentity.Name` / `StageName` |
| Visual authority | `ArtSource/Reference/player_xomeezie_reference.png`: short dreads under a black knit beanie, black XO hoodie (XO on the back), black tee, silver rope chain with XO pendant, black cargos, black two-tone high-tops |
| Age | 22; he was 8 when the family broke apart (summer 2012) |
| Starting style | Street fighting; learns any style through Big Reece and the venues |
| Personality | Quiet confidence, quick humor with people he trusts, stubborn, protective of Grandma; the player shapes how he grows |

## The five crew leaders (original characters)
These profiles match the Master Plan's story bible (five crews section). Every leader is a Boss-level fighter
(`fighters.json`) with an authored look (`appearance_catalog.json`). The looks pass the distinctness test against every
other named character (all pairs under 0.6 similarity; the leaders score 0.45 or lower). In summer 2012 all five were
the young crews fighting over Deacon Odell Pruitt's collapsing empire; since 2020 all five sit at the Southern Table
without knowing the Chairman is Marcus. Final models need individual character art (Master Plan, character pipeline).

### Aurelius "Goldie" Crane — The Crown Syndicate (black & gold, Crown Tower, Crown Center)
- **Identity:** the kingmaker. Labels, recording studios, luxury lounges, property. Believes power is ownership — of
  masters, buildings and people.
- **Personality:** unhurried, polished, never raises his voice. Treats people as investments and talks in money terms.
  Patient to the point of coldness. His fear is becoming irrelevant.
- **Appearance:** late 40s, tall and lean, grey waves and a neat grey goatee, long face. Black varsity jacket with a gold
  crown crest over a crisp white shirt, black slacks, black dress shoes, gold Cuban link, gold watch, black square
  shades. Quiet luxury. (`look.goldie`)
- **Backstory:** came up running Friday fight nights at the old Crown Theater; when it went bankrupt he bought it and
  built Crown Tower on the lot. In 2012 he wanted Pecan Street, which is part of why Grandma flinches at "Crown Tower".
- **Crew:** Penny Vaughn (the money mind who wants the crew fully legit, and is quietly selling Goldie out to the feds
  to save the legal businesses) and Mink Ellis (boxer-enforcer).
- **With Xavier:** offers a record deal that would own him (Act 2 *Contract*: sign, counter or walk).
- **Fighting style:** boxing (`style.boxing`). Out-boxer: jab, check hook, counters; lets you make the mistake. AI
  Technical, Boss. Signature: **"Gold Standard"** counter combo. Boss arena: the Crown Tower ballroom, glass walls over
  the skyline; he takes his watch off before the bell.
- **Voice:** low, smooth, deliberate; finishes other people's sentences.

### Jaylen "Verde" Moss — The Slime Circle (purple & lime, Slime House, East End)
- **Identity:** the independent. Independent labels, fashion, events, artist development. Values loyalty above
  everything and runs his crew like a family band.
- **Personality:** restless, playful, unpredictable, generous to his people. Talks in jokes and riddles, then says the
  one serious thing that matters. Betrayal is the one thing he never forgives, which makes him paranoid.
- **Appearance:** early 30s, slim and wiry, a bleached platinum afro (the bold hair), stubble, heart-shaped face, hazel
  eyes, clear-frame glasses. Purple puffer over a black graphic tee with a lime print, camo cargos, lime runners,
  layered silver chains. Designer streetwear. (`look.verde`)
- **Backstory:** started a pirate radio station and a screen-print shop in the back of an East End laundromat; the
  collective that grew out of it became the Slime Circle. Sits at the Table mainly to stop Goldie buying his artists.
- **Crew:** Kiki Ashford (creative director) and Trey "Smoke" Daniels (hothead). Someone inside is informing, and
  Verde's paranoia nearly tears the crew apart.
- **With Xavier:** kindred spirits; respects his music before his fists, then tests his loyalty.
- **Fighting style:** kung fu + judo, which unlocks the **Flowing Water** hybrid (`style.kung_fu`, `style.judo`).
  Feints and flow; switches stance mid-combo. AI Showman, Boss. Signature: **"Snake Bite"** feint chain. Boss arena:
  the Slime House rooftop studio in neon.
- **Voice:** quick, musical, laughs at his own jokes.

### Silas "Blade" Mercer — The Slaughterhouse (red & black, The Yard, Southside)
- **Identity:** Southside's crew, the vertical slice's home crew. Gyms, fight venues, security, auto shops. Runs
  Southside with discipline and a code: no civilians, no snitching, settle it with hands.
- **Personality:** few words. Punishes disrespect, respects anyone who stands up to him. Proud of Southside, suspicious
  of everyone outside it.
- **Appearance:** mid 30s, broad and heavily muscled, shaved head, chin-strap beard, square jaw. Red rashguard under a
  black work jacket, black carpenter pants, black work boots, red hand wraps he never takes off. No face tattoos.
  (`look.blade`)
- **Backstory:** regional amateur champion whose pro debut fell apart when a promoter walked off with his purse. He
  built The Yard so no Southside fighter would get robbed again.
- **Crew:** Big Mike Odom (old-head gym owner) and Junior Mercer (Blade's nephew, who wants a war and is breaking the
  code behind Blade's back).
- **With Xavier:** this is Xavier's home block, so the crew sees him as theirs, or as a traitor. First meeting is Act 1
  *Porch Lights*: Junior shakes down Grandma's neighbor, and Blade himself ends it and remembers Xavier's name.
- **Fighting style:** Muay Thai + MMA (`style.muay_thai`, `style.mma`). Clinch, knees, elbows, relentless pressure.
  AI Aggressive, Boss. Signature: **"Butcher's Hook"** clinch knee and elbow. Boss arena: The Yard pit, chain-link and
  car headlights.
- **Voice:** quiet, flat, Southside to the bone; the quieter he gets, the worse it is.

### Darius "Blueprint" Hale — The 4PF Empire* (blue & white, The Blueprint, Westside)
- **Identity:** the hustler-CEO. Clothing brand, restaurants, talent management. Expand or die. The youngest seat at
  the Table and the one most likely to want to know who the Chairman is.
- **Personality:** charming, ambitious, always three moves ahead. Keeps paper notebooks of plans (the "blueprints").
  Believes anyone can be recruited; sees in Xavier who he used to be.
- **Appearance:** late 20s, athletic and light on his feet, low taper fade under a royal-blue fitted cap,
  clean-shaven, youthful face. Navy varsity over a white tee, denim slim jeans, clean white high-tops, silver Cuban
  link. (`look.blueprint`)
- **Backstory:** sold shirts out of a car trunk on the Westside at 15, then opened a shop, then three. Earned his seat
  by making more money for the Table than anyone expected.
- **Crew:** Tasha "Stitch" Monroe (runs the clothing line) and Dante "Ledger" Price (moves the money). The brand is
  laundering money, and Stitch wants out.
- **With Xavier:** business-partner offers, investment in his music, a clothing collab.
- **Fighting style:** kickboxing + taekwondo (`style.kickboxing`, `style.taekwondo`). Studies you for a round, then
  takes everything from range with fast kicks. AI Defensive, Boss. Signature: **"Blueprint"** spinning kick. Boss
  arena: The Blueprint warehouse runway, flashbulbs.
- **Voice:** warm, salesman-smooth, asks a lot of questions.

### Cornelius "Two Rings" Bishop — The Tru Alliance* (emerald & gold, The Estate, North Heights & Old Town)
- **Identity:** the old guard. Nightclubs, real estate, hospitality, restaurants that have been in Old Town since the
  70s. Remembers Deacon Odell and wants the old order back.
- **Personality:** folksy, hospitable, speaks in proverbs and Sunday manners, calls everyone "son". Ruthless the
  moment his family's place is threatened.
- **Appearance:** late 50s, big and heavy, grey short hair and a full grey beard, broad face. Emerald polo, khaki
  slacks, tan dress shoes, gold watch, round gold shades, and two big state championship rings on his right hand.
  (`look.two_rings`)
- **Backstory:** won two state wrestling titles in high school and has worn the rings ever since. Ran the family's
  soul-food restaurants, then turned them into a crew when the young crews came for Old Town in 2012.
- **Crew:** C.J. Bishop (the reckless heir) and Vera Lane (runs the restaurants, knew Grandma Ruth on Pecan Street).
  Succession war: C.J. against Vera.
- **With Xavier:** they know his family history better than he does; Vera is a source of clues.
- **Fighting style:** wrestling + judo (`style.wrestling`, `style.judo`). Slow to start, impossible to move, ends it
  with a throw. AI Wrestler, Boss. Signature: **"Two Rings"** table slam. Boss arena: the Estate's private dining room,
  chandeliers and long tables.
- **Voice:** deep, slow, Southern preacher cadence.

\* Crew names "The Slime Circle", "The Slaughterhouse", "The 4PF Empire" and "The Tru Alliance" echo the inspiration
artists' own labels and slogans. For the commercial configuration they should get original names; proposed names are
in the Master Plan, awaiting Omar's choice. Until then the current names stay in the data.

## Supporting roster casting proposal (licensed configuration only — design note, not in shipped data)
- **Crown Syndicate:** Quavo, Rick Ross, Rod Wave, JID, Ace Hood, Yo Gotti, NLE Choppa, BigXthaPlug.
- **Slime Circle:** Gunna, Offset, Lil Wayne, Juvenile, Fredo Bang, Kodak Black, Luh Tyler, TiaCorine.
- **Slaughterhouse:** Young Nudy, Takeoff, Hunxho, Trick Daddy, Yungeen Ace, Scarface, Bun B, Moneybagg Yo, Key Glock, OMB Peezy.
- **4PF Empire:** Kevin Gates, Latto, Megan Thee Stallion, That Mexican OT, Rob49, Project Pat, GloRilla, Flo Milli, DaBaby, J. Cole.
- **Tru Alliance:** Master P, Lil Yachty, Playboi Carti, Childish Gambino, Paul Wall, Mike Jones, Boosie Badazz, Juicy J, Big K.R.I.T.
- **Possible Georgia DLC:** T.I., Jeezy, Gucci Mane, Ludacris, Waka Flocka Flame.

Some named people are deceased or have sensitive legal histories. Each needs an individual rights, estate and
editorial review before inclusion.

## Original characters
| ID | Name | Role | Personality / arc | Implemented |
|---|---|---|---|---|
| `npc.grandma` | Grandma Ruth Hayes | Family anchor | Warm, guarded, knows more than she says; calls him "Xavier" | Dialogue (welcome, home, invitation), errand |
| `npc.dre` | Dre | Best friend | Loyal, funny, ambitious; jealous if left behind; can leave or reconcile | Reunion, sparring fight (Showman AI) |
| `npc.rell` | Rell | Rival | Competitive, strategic, remembers humiliation; can become ally or major enemy | Confrontation (talk / stand / fight), Technical AI |
| `npc.tone` | Tone | Producer | Dry, demanding; gatekeeper of recording progression | First-demo dialogue |
| `npc.big_reece` | Big Reece | Fight trainer / promoter | Gruff mentor; styles, tournaments | Venue dialogue |
| `npc.brick` | Darnell "Brick" Hollis | Underground fighter | Wrestler who wants you on the wall | Wrestler AI fight |
| `npc.nia` | Nia | Promoter | Sharp, transactional, unknowingly delivers the Chairman's invitation | Invitation dialogue |
| `npc.marlo` | Marlo | Business owner (Southside Motors) | Introduces business ownership | Intro line |
| `npc.lou` | Lou | Barber | Neighborhood memory; first mention of the Table | Gossip dialogue |
| — | Solomon "Solo" King | Music executive | Knew the brother; disappears in Ch2 | Not yet |
| — | Marcus Avery Hayes | Xavier's brother, 8 years older; secretly the Chairman | In the story from Act 1 (StoryBible.md) | Not yet |
| — | Maya Reyes | Investigative reporter; romance option | Own goals, schedule, boundaries; can reject, forgive or move on; wants to expose Avery Holdings | Not yet |
| — | Calvin Hayes | Father, paroled in Act 3 | Weak, owes everyone; knows what Marcus did in 2012 | Not yet |
| — | Denise Hayes | Mother (died spring 2026) | Took Xavier to Memphis in 2012; appears in memories and photos | Not yet |
| — | Det. Angela Ward | Police detective, Table task force | Will use anyone; ally, handler or the one who arrests Xavier | Not yet |
| — | Deacon Odell Pruitt | Southside's old boss, now in a nursing home | Bitter; tells the 2012 story as a half-truth | Not yet |
| `npc.junior` | Junior Mercer | Blade's nephew (Slaughterhouse) | 20, hothead, wants a war, breaks Blade's code; red snapback and jersey, red-dyed curls. Street + Muay Thai, Aggressive/Normal (`fighter.junior`, `look.junior`) | Porch Lights (shakedown, fight) |
| `npc.tate` | Ms. Bernice Tate | Grandma Ruth's next-door neighbor | Late 70s, short grey afro, reading glasses, slides on the porch; warm, stubborn, pays Junior because she is scared to say no (`look.tate`) | Porch Lights (giver), barks |
| `npc.blade` | Silas "Blade" Mercer | Slaughterhouse leader (profile above) | First appears at the end of Porch Lights and learns Xavier's name (`fighter.blade`, `look.blade`) | Porch Lights (ending dialogue) |

Personality values (Confidence, Temper, Loyalty, Ambition, Trust, Patience, Intelligence, Sociability, Courage,
Composure) are supported by `Personality`. Authored values per character are still to be written.
