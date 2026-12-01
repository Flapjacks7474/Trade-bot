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
| What people call him | Grandma: "Xavier", or "baby" when she's soft. Darius, Lou and the block: "X" (he calls Darius "D"). Nia: "Xavier", pointedly. Malik: "Hollywood". Police and paperwork: "Xavier Hayes". |
| IDs | `fighter.player` (DisplayName "XOmeezie"), `look.player.default`, `PlayerIdentity.Name` / `StageName` |
| Visual authority | `ArtSource/Reference/player_xomeezie_reference.png`: short dreads under a black knit beanie, black XO hoodie (XO on the back), black tee, silver rope chain with XO pendant, black cargos, black two-tone high-tops |
| Age | **25** (v1.0). Left Southside at 19 for Memphis, back after six years (ADD-003) |
| Starting style | Street fighting |
| Personality (v1.0) | Intelligent, observant, ambitious, stubborn. Doesn't want to run the streets; keeps getting pulled in. His weakness: trusting people he considers family |
| Dialogue identity | Short sentences, dry, deflects with a one-liner, then says the true thing once. Notices details out loud ("It's August. There's no wind."). Never brags. Softens only with Grandma and, slowly, Nia |
| Arc (v1.0) | Figuring out his next move → respected across Franklin → discovers the family's secrets → decides what kind of man to be |

## Main cast (v1.0)
| ID | Name | Age | Role | Dialogue identity | Status |
|---|---|---|---|---|---|
| — | **Marcus Hayes** | 33 | Older brother; secretly controls the five crews | Warm, unhurried, big-brother teasing that becomes instruction; "you think accepting help means you owe somebody". Never raises his voice; asks questions he knows the answers to | First appears Mission 5 (not yet built) |
| `npc.grandma` | **Grandma Ruth** (Ruth Hayes) | 68 | Matriarch; knows more about Marcus than she says | Church-mother authority, short sentences, never curses; "Mm." as a full reply; "baby" when soft, "Xavier" when serious, "Boy." as a warning. Feeds people instead of saying she loves them | Missions 1 and 3 |
| `npc.lou` | **Lou** | 46 | Barber, Southside's memory | Theatrical, roasts everyone, long run-up to a punchline, then one sharp truth; calls Xavier "Young Hayes" or "X". Points with whatever is in his hand | Missions 1–3 |
| `npc.nia` | **Nia Brooks** | 25 | Childhood friend, event management; possible romance | Precise, busy, dry; talks in logistics; uses his full name like a verdict; softens in half-sentences she doesn't finish | Missions 2–3 |
| `npc.darius` | **Darius Cole** | 27 | Closest childhood friend | Loud, fast, joyful; jokes as armor; "I got a guy"; hypes Xavier up in public, worries about him in private | Missions 2–3 |
| `npc.malik` | **Malik Turner** | 29 | Former friend, now rival | Performs for a crowd; sarcastic nicknames; bitterness about who got out; "I never left" | Missions 1 and 3 (ADD-007, ADD-010) |
| — | **Det. Elena Price** | 39 | Investigator of the crews' connections | Measured, precise, lets silence do the work; never threatens, just states what she knows | First appears Mission 7 |
| — | **Andre "Ace" Mitchell** | 31 | Marcus's associate; runs communications between the crews | Polite, careful, speaks in maybes; always "on behalf of" someone | Unseen in Mission 1 (ADD-005); speaks first in Act 3 |

## The five crew leaders (original characters, v1.0)
Every leader is a Boss-level fighter (`fighters.json`) with an authored look (`appearance_catalog.json`). Fighting
styles and personalities follow v1.0 (CHG-003, CHG-004). Real names and looks come from the earlier bible where v1.0
says nothing that disagrees; where a look no longer fits, it is flagged for redesign before that leader's missions.

### Aurelius "Goldie" Crane — The Southside Syndicate (Southside)
- **v1.0:** charismatic, strategic, proud, extremely protective of his reputation. Believes Southside belongs to him.
  Deep community connections. The first major crew Xavier meets.
- **Business (ADD-011):** Goldie's Detail on Industrial, a car wash, interests in corner stores; sponsors youth leagues.
  Keeps order on Southside "so the police don't have to".
- **Appearance:** late 40s, tall and lean, grey waves and a neat grey goatee, long face. Black varsity jacket with a gold
  crest over a crisp white shirt, black slacks, gold Cuban link, gold watch; reading glasses pushed up on his head at
  work. (`look.goldie`)
- **Fighting style:** aggressive boxing and close-range combinations (`style.boxing`, AI Aggressive, Boss).
- **Voice:** smooth, amused, measured; calls younger men "young'n"; a question is how he gives an order.
- **Story:** hears about Xavier after the Jam (M3), meets him (M4), denies ordering the pressure on businesses (M6),
  later confronts Xavier about conflicting information (M20).

### Jaylen "Verde" Moss — The East Ridge Collective (East Ridge)
- **v1.0:** intelligent, patient, business-oriented, suspicious of everybody; prefers negotiation; extensive business
  connections. Introduces the business and influence side of Franklin (M8).
- **Fighting style:** defensive counter-fighting (`style.kung_fu` + `style.karate`, AI Defensive, Boss).
- **Appearance:** current look (`look.verde`: platinum afro, purple puffer, streetwear) predates v1.0's businessman.
  **Redesign before Mission 8.**
- **Voice:** quiet, exact, never in a hurry; answers questions with questions.

### Silas "Blade" Mercer — The West End Reapers (West End)
- **v1.0:** aggressive, intimidating, unpredictable, loyal to his inner circle; respect must be earned. The most
  physically intimidating leader; becomes a recurring rival after Mission 10.
- **Appearance:** mid 30s, broad and heavily muscled, shaved head, chin-strap beard. Red rashguard under a black work
  jacket, black carpenter pants, work boots, red hand wraps. (`look.blade`) Fits v1.0.
- **Fighting style:** wrestling, grappling and powerful strikes (`style.wrestling` + `style.muay_thai`, AI Wrestler,
  Boss).
- **Voice:** few words, flat; the quieter he gets, the worse it is.
- **Side content:** his nephew Junior Mercer and the Porch Lights side mission (see open question 1 in StoryBible.md).

### Desmond "Blueprint" Hale — The Downtown Circle (Downtown) *(first name proposed; the earlier bible had "Darius")*
- **v1.0:** calculated, sophisticated, manipulative, socially connected; understands money and influence; avoids
  direct confrontation. Introduces the conspiracy (M12), later admits Marcus's influence (M22: "You should be asking who
  put them there.").
- **Fighting style:** technical kickboxing and counters (`style.kickboxing` + `style.karate`, AI Technical, Boss).
- **Appearance:** current look (`look.blueprint`: varsity jacket and fitted cap) reads younger and louder than v1.0's
  sophisticate. **Redesign before Mission 12.**
- **Voice:** warm, salesman-smooth, asks a lot of questions, never answers one directly.

### Cornelius "Two Rings" Bishop — The Heights Organization (The Heights)
- **v1.0:** flashy, confident, competitive, extremely ambitious; status and reputation; hosts the Heights event where
  he says "Marcus always did have a plan" (M13); the final crew leader Xavier must confront.
- **Fighting style:** fast combinations and evasive movement (`style.street` + `style.taekwondo`, AI Showman, Boss).
- **Appearance:** current look (`look.two_rings`: late 50s, big and heavy) contradicts a fast, evasive, flashy fighter.
  **Redesign before Mission 13.** The two championship rings stay.
- **Voice:** loud, quick, performs every sentence; laughs before the punchline.

## Side cast (kept from the built Chapter 1, Omar 2026-11-30)
| ID | Name | Role now | Notes |
|---|---|---|---|
| `npc.tate` | Ms. Bernice Tate | Grandma's next-door neighbor; the "Neighbor" in the opening (ADD-002); Porch Lights giver | Nosy, warm, church-lady gossip; "Mm-hm" |
| `npc.dre` | Dre | Friend from the courts and the gym (CHG-011); "Spar Day" side mission | No longer "best friend since childhood" |
| `npc.tone` | Tone | Producer; the optional music side story (CHG-009) | First Recording |
| `npc.rell` | Rell | Rival in the studio | First Recording |
| `npc.big_reece` | Big Reece | Underground fight promoter | Prove Yourself |
| `npc.brick` | Darnell "Brick" Hollis | Underground fighter | Prove Yourself (difficulty spike, BUG-028) |
| `npc.junior` | Junior Mercer | Blade's nephew | Porch Lights |
| `npc.blade` | Blade | (above) | Porch Lights ending |
| `npc.marlo` | Marlo | Owner, Southside Motors | Garage |

Retired from the main story by v1.0 (CHG-006 to CHG-008): Calvin and Denise Hayes, Maya Reyes, Det. Angela Ward,
Deacon Odell Pruitt, Solomon "Solo" King. Their profiles remain in the archived bible.

## Supporting roster casting proposal (licensed configuration only — design note, not in shipped data)
- **Southside Syndicate (was Crown Syndicate):** Quavo, Rick Ross, Rod Wave, JID, Ace Hood, Yo Gotti, NLE Choppa, BigXthaPlug.
- **East Ridge Collective (was Slime Circle):** Gunna, Offset, Lil Wayne, Juvenile, Fredo Bang, Kodak Black, Luh Tyler, TiaCorine.
- **West End Reapers (was Slaughterhouse):** Young Nudy, Takeoff, Hunxho, Trick Daddy, Yungeen Ace, Scarface, Bun B, Moneybagg Yo, Key Glock, OMB Peezy.
- **Downtown Circle (was 4PF Empire):** Kevin Gates, Latto, Megan Thee Stallion, That Mexican OT, Rob49, Project Pat, GloRilla, Flo Milli, DaBaby, J. Cole.
- **Heights Organization (was Tru Alliance):** Master P, Lil Yachty, Playboi Carti, Childish Gambino, Paul Wall, Mike Jones, Boosie Badazz, Juicy J, Big K.R.I.T.
- **Possible Georgia DLC:** T.I., Jeezy, Gucci Mane, Ludacris, Waka Flocka Flame.

Some named people are deceased or have sensitive legal histories. Each needs an individual rights, estate and
editorial review before inclusion.

Personality values (Confidence, Temper, Loyalty, Ambition, Trust, Patience, Intelligence, Sociability, Courage,
Composure) are supported by `Personality`. Authored values per character are still to be written.
