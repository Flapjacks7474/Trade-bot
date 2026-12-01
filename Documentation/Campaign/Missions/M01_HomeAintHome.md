# Mission 1 — Home Ain't Home

| | |
|---|---|
| Mission id | `mission.act1.home_aint_home` |
| Act / order | Act 1 "Coming Home", mission 1 of 30 |
| Source | South Side Stories v1.0, Part IV, Mission 1 (opening cinematic and the four objectives) |
| Where / when | Southside Franklin: Magnolia Avenue, Grandma Ruth's porch, Lou's Barbershop. Day 1, 5:30–6:30 PM, late August |
| Characters | XOmeezie, Grandma Ruth, Ms. Bernice Tate (the neighbor), Lou, Malik Turner, Malik's friend (silent), a boy in Lou's chair (one line), the watcher in the black SUV (never seen) |
| Prerequisites | New game |
| Unlocks | Mission 2 "Old Friends" (starts the moment this ends); side mission "Grandma's Errand" |
| Status | Written 2026-11-30. Built 2026-12-01 (data, six scenes, tests); Unity play-test pending. See `../README.md` |
| Additions beyond v1.0 | ADD-001 to ADD-008 in StoryBible.md (season, Ms. Tate as the neighbor, six years in Memphis, why Grandma called, the SUV, Marcus's call, Malik's "dues", "Hollywood") |

## What this mission is for
The player meets the neighborhood before anything is asked of them. They learn three things: Grandma Ruth is the
center of this family, Marcus is present in everyone's mouth but nowhere in sight, and somebody on Southside is
squeezing the small businesses. The mission ends on the first conflict (v1.0), at Lou's, with the player's first real
choice.

**Beginning:** the opening cinematic. Xavier comes home; Ms. Tate and Grandma greet him; a black SUV watches.
**Middle:** free play on Magnolia Avenue. Talk to Grandma properly, catch up with Ms. Tate, walk to Lou's past the
corner store. Marcus calls; Xavier lets it ring.
**End:** Lou's Barbershop. Lou's welcome is cut short by Malik Turner demanding an envelope "for Goldie". The player
chooses how Xavier handles it.

## Flow
1. Opening cinematic (scenes 1.1–1.6) → objective **Come home** done.
2. **Visit Grandma Ruth**: talk to her on the porch (interactive dialogue) → done.
3. Optional **Look at the family photos** (marker inside the porch door).
4. Optional **Explore the neighborhood**: talk to Ms. Tate (she mentions the "dues").
5. **Walk through Southside**: reach the corner store at Pecan and the Boulevard. Marcus calls (scene 1.7).
6. **Visit Lou's barbershop**: arrive → scene 1.8 (Lou) → scene 1.9 (Malik) → choice → scene 1.10a/b/c → mission complete.

Objectives 2–5 can be done in any order except that Lou's scene waits for **Visit Grandma Ruth** (Lou's first line
asks if he's seen his grandmother; skipping her would break that) and for Marcus's call: if Xavier reaches Lou's
without passing the corner store, the call (1.7) plays outside Lou's door first. Ms. Tate and the photos stay
available afterwards.

---

## Scene 1.1 — Black
| Field | Direction |
|---|---|
| Scene | 1.1 (cinematic `cs.act1.m01_opening`, shot 1) |
| Location | None: black screen |
| Time of day | Day 1, 5:30 PM |
| Characters | None |
| Camera | Black |
| Positioning | — |
| Animations | — |
| Dialogue | None |
| Expressions | — |
| Music and sound | Cold open, no music. Traffic hiss, a bus brake, a distant siren rising and fading, a car going by with the bass up (the bass bleeds in and out as it passes). Cicadas under everything. |
| Gameplay transition | Title cards fade in and out over the sound: **FRANKLIN CITY, GEORGIA**, then **SOUTHSIDE**. |
| Objectives | None yet |

## Scene 1.2 — Southside from above
| Field | Direction |
|---|---|
| Scene | 1.2 |
| Location | Above Magnolia Avenue, looking west down the street toward the courts |
| Time of day | 5:30 PM, golden hour, long shadows |
| Characters | Background only: kids on bikes, a man hosing down a car, somebody's grill smoking |
| Camera | Starts 40 m up, slow crane down and forward along Magnolia over 7 seconds, ending at roofline height. 50° field of view narrowing to 40°. |
| Positioning | Grandma Ruth's house and Ms. Tate's sit on the north side of Magnolia; the black SUV is already parked on the south side, across from Grandma's. A sharp-eyed player can spot it here. |
| Animations | Ambient only |
| Dialogue | None |
| Expressions | — |
| Music and sound | A slow, warm organ-and-bass theme ("Southside Arrival") fades in under the street sound. |
| Gameplay transition | Cut on the beat to 1.3. |
| Objectives | None |

## Scene 1.3 — The car
| Field | Direction |
|---|---|
| Scene | 1.3 |
| Location | Magnolia Avenue, east end, rolling west |
| Time of day | 5:31 PM |
| Characters | XOmeezie (in the back seat, seen through the window), the rideshare driver (silhouette) |
| Camera | Tracking shot alongside a black sedan at walking pace, low, from the sidewalk. Then a slow push on the rear window: Xavier's face in profile, sunlight strobing across it through the trees. |
| Positioning | Car in the westbound lane, moving from Pecan Street toward Grandma's |
| Animations | Xavier: still, head turned to the window, watching the houses pass. One slow blink. |
| Dialogue | None |
| Expressions | Unreadable. Not happy, not sad: taking inventory. |
| Music and sound | Theme continues; car engine low; the driver's radio faint (sports talk). |
| Gameplay transition | Car slows; brakes squeak. Cut. |
| Objectives | None |

## Scene 1.4 — Out of the car
| Field | Direction |
|---|---|
| Scene | 1.4 |
| Location | North curb of Magnolia, between Ms. Tate's and Grandma's |
| Time of day | 5:32 PM |
| Characters | XOmeezie, Ms. Bernice Tate (on her porch), two kids on bikes (background) |
| Camera | (a) Ground-level close on the rear door: it opens, sneakers hit the curb. (b) Medium from the street: Xavier stands, shoulders a duffel bag, the car pulls away behind him. (c) His point of view, a slow pan: the court lights down the street, a "WE BUY HOUSES" sign on a pole, Ms. Tate on her porch already looking at him. (d) Over Ms. Tate's shoulder onto Xavier for the exchange. |
| Positioning | Xavier on the sidewalk facing north; Ms. Tate on her porch 8 m away, standing at her rail; kids stopped on bikes at the corner. |
| Animations | Xavier: step out, shoulder bag, look left, look right, a small exhale through the nose. The kids stop pedaling and stare. Ms. Tate: hand on hip, then the other hand on the rail, leaning to see better. |
| Dialogue | **MS. TATE:** Well, look who finally decided to come back.<br>**XOMEEZIE:** Ain't nothing changed around here.<br>**MS. TATE:** You'd be surprised.<br>**MS. TATE:** Your grandmama been sweeping that porch three times a day. Like company was coming.<br>**XOMEEZIE:** Company's here, Ms. Tate.<br>**MS. TATE:** Mm-hm. Go on, before she sees me holding you up. |
| Expressions | Ms. Tate: delighted and nosy, trying to look stern. Xavier: a half smile on "Company's here", the first crack in his face. |
| Music and sound | Theme drops to a single bass line under the dialogue. Bike chains ticking. |
| Gameplay transition | Xavier nods to her and turns toward Grandma's. Cut. |
| Objectives | None |

## Scene 1.5 — The porch
| Field | Direction |
|---|---|
| Scene | 1.5 |
| Location | Grandma Ruth's front porch: wooden steps, rail, a rocking chair, a bowl of green beans |
| Time of day | 5:33 PM |
| Characters | XOmeezie, Grandma Ruth |
| Camera | (a) Low from the bottom of the steps up at Grandma in her rocker, snapping beans, not looking up. (b) Reverse: Xavier at the foot of the walk, bag on his shoulder. (c) Two-shot in profile as he climbs the steps. (d) Close on the hug, over his shoulder onto her face. (e) Medium two-shot, slow push in during "You only got one." |
| Positioning | Grandma seated in the rocker, left of the door. Xavier stops at the bottom step, then climbs to her. |
| Animations | Grandma: snaps a bean, drops it in the bowl, keeps rocking. On "Somebody gotta make sure..." she sets the bowl down, stands slowly with a hand on the rail. The hug: she holds on, two pats on his back, then holds him at arm's length to look at him. Xavier: drops the duffel at the top step, bends into the hug (he's taller). |
| Dialogue | **GRANDMA RUTH:** (not looking up) You planning on standing out there all day?<br>**XOMEEZIE:** You still watching everybody on this street?<br>**GRANDMA RUTH:** Somebody gotta make sure these people act right.<br>*(She stands. They hug. She holds on.)*<br>**GRANDMA RUTH:** (into his shoulder) You got thin.<br>**XOMEEZIE:** You got short.<br>**GRANDMA RUTH:** Boy. *(she laughs, swats his arm, then holds him at arm's length)*<br>**GRANDMA RUTH:** Your brother been asking about you.<br>**XOMEEZIE:** Marcus?<br>**GRANDMA RUTH:** You only got one.<br>*(Xavier looks away, toward the street.)*<br>**GRANDMA RUTH:** Mm. We'll talk. Sit down a minute before you go running off. |
| Expressions | Grandma: dry, then her eyes go wet on the hug and she hides it with the swat. On "You only got one" she watches his face closely: she's reading him. Xavier: a real smile at "You got short"; on "Marcus?" surprise he tries to swallow; looking away = he doesn't want this conversation yet. |
| Music and sound | Theme swells softly on the hug, then drops out completely at "Your brother been asking about you." Only cicadas for "Marcus?" and "You only got one." |
| Gameplay transition | Hold on Xavier's face looking out at the street. Cut. |
| Objectives | None |

## Scene 1.6 — Across the street
| Field | Direction |
|---|---|
| Scene | 1.6 |
| Location | South curb of Magnolia, across from Grandma's: a black SUV, tinted windows, engine idling |
| Time of day | 5:34 PM |
| Characters | The watcher (never seen; see ADD-005) |
| Camera | (a) Wide from Grandma's yard: the SUV parked across the street, Xavier and Grandma small on the porch in the foreground. (b) Slow push on the driver's window over 4 seconds. Through the tint, a phone screen glows. |
| Positioning | SUV facing east, parked; nothing moves |
| Animations | The phone screen lights up. The driver's window rolls up the last inch. |
| Dialogue | None |
| Expressions | — |
| Music and sound | A camera shutter sound from inside the SUV, close and quiet. One low piano note. Engine idle. |
| Gameplay transition | Cut to black, half a second. Fade up on gameplay: Xavier standing on the porch, Grandma back in her rocker, the SUV still parked (it stays until Mission 1 ends, then is gone). HUD and objectives appear. |
| Objectives | **Come home** ✔ (done by this scene). New: **Visit Grandma Ruth**, **Explore the neighborhood**, **Walk through Southside**, **Visit Lou's barbershop**, optional **Look at the family photos**. |

---

## Gameplay: Grandma Ruth (objective "Visit Grandma Ruth")
Interactive dialogue `dialogue.act1.ruth_homecoming`, started by talking to her (E). She stays in the rocker; the camera
frames them two-shot. Every path ends with her sending him to Lou.

**GRANDMA RUTH:** I made smothered chicken, and you gonna eat it whether you hungry or not.
- **"I'm starving, Grandma."** *(Respectful)* → **GRANDMA RUTH:** That's the first smart thing you said since you got out that car. → *node B*
- **"You ain't have to cook for me."** *(Neutral)* → **GRANDMA RUTH:** I didn't have to do a lot of things. Sit. → *node B*

*Node B.* **GRANDMA RUTH:** Now. You gonna tell me what you been doing out there, or do I gotta hear it from Bernice Tate?
- **"Working. Saving. Trying to figure out what's next."** *(Truth; Grandma Trust +2, Affection +1; flag `act1.ruth.told_truth`)* → **GRANDMA RUTH:** Figuring it out. *(she nods slowly)* Well. Figuring takes as long as it takes. I'm proud of you for coming. That's all I'm saying about it. → *node C*
- **"A little bit of everything."** *(Joke)* → **GRANDMA RUTH:** A little bit of everything is a whole lot of nothing, baby. *(she lets it go)* → *node C*
- **"Why'd you call me, Grandma?"** *(Neutral)* → *node D*

*Node C.* **GRANDMA RUTH:** Go on and ask what you want to ask. You been looking at that street like it owes you money.
- **"Why'd you call me?"** → *node D*
- **"Where's Marcus at?"** → *node E*

*Node D.* **GRANDMA RUTH:** I'm sixty-eight years old. I don't need a reason to want my grandbaby home. *(beat; she looks at the street)* This street been changing. Your brother been changing. I wanted my boys under one roof again. At least once.
- **"Changing how?"** → **GRANDMA RUTH:** You'll see it. Folks moving out. Folks moving in that don't wave. Young boys on corners that used to be on that court. *(beat)* Go see Lou. That man knows everything that happens on this side of town, and some things that don't. → *end*
- **"Where's Marcus at?"** → *node E*

*Node E.* **GRANDMA RUTH:** Busy. Always busy. He send money, he send flowers, he send men to fix my gutters. *(a smile that doesn't finish)* He'll come by when he comes by. He always does. *(beat)* Go see Lou before he closes. He been asking about you too. And Xavier — *(he turns back)* — your room's how you left it. Don't touch my good towels.
- **"Yes ma'am."** → *end*

Ends → trigger `dialogue.act1.ruth_homecoming.done` → objective **Visit Grandma Ruth** ✔. Afterwards Grandma's
default line (bark): *"Food's on the stove. Go see Lou, then come eat."*

## Gameplay: the family photos (optional)
Marker on the porch by the door, verb "look", prompt *"Look at the photos in the window"*. Toast text:
*"School pictures, three rows deep. Marcus at twelve with a gap tooth. You at six in a too-big suit. Grandma in all of
them, in the back, not smiling for the camera."* Trigger `interact.grandma_house.photo` (existing marker, already in the
layout). Sets the existing flag `clue.photo.first_seen`.

## Gameplay: Ms. Tate (objective "Explore the neighborhood", optional)
Interactive dialogue `dialogue.act1.tate_porch`, on her porch next door.

**MS. TATE:** Back two minutes and already wandering. You eat yet?
- **"Grandma's feeding me. What's new around here?"** → **MS. TATE:** What's new? *(she lowers her voice)* Them boys by the corner store asking folks for "dues" now. Dues! Like it's the Elks Lodge. Mr. Hector at the store paying. Half the street paying. → *node B*
- **"Who's in the black truck across the street?"** → **MS. TATE:** That thing? Been sitting there since this morning. I told my nephew to go knock on it. He said "Auntie, I like my teeth." *(she shrugs)* Probably the city. They always looking at something. → *node B*

*Node B.* **MS. TATE:** You going up to Lou's?
- **"Yeah. Who's asking for the dues?"** *(flag `act1.tate.heard_about_dues`)* → **MS. TATE:** Some of them that run with Goldie. Or say they do. Can't tell nobody apart no more. *(beat)* You watch yourself, Xavier. You ain't the only one who came back different. → *end*
- **"Yeah. Good seeing you, Ms. Tate."** → **MS. TATE:** Mm-hm. Tell Lou he still owe me for that pound cake. → *end*

Ends → trigger `dialogue.act1.tate_porch.done` → **Explore the neighborhood** ✔. Her default bark after: *"Go on, now."*

## Scene 1.7 — The phone (objective "Walk through Southside")
Triggered when Xavier reaches the corner store at Pecan and the Boulevard (location trigger
`location.southside.corner_store`). A short in-engine moment; controls lock for 6 seconds.

| Field | Direction |
|---|---|
| Scene | 1.7 (cinematic `cs.act1.m01_phone`) |
| Location | Sidewalk outside the corner store |
| Time of day | About 5:45 PM |
| Characters | XOmeezie; Mr. Hector (store owner) in the doorway, background |
| Camera | (a) Medium on Xavier as he stops walking. (b) Insert: the phone in his hand, screen reads **MARCUS** with a photo of the two of them at a cookout, years ago. (c) Close on Xavier's face, lit by the screen. |
| Positioning | Xavier on the sidewalk facing the Boulevard; the store door behind him. |
| Animations | Pulls the phone from his pocket mid-stride, stops, looks at it. Thumb hovers. Presses decline. Puts it face down in his pocket and keeps walking. |
| Dialogue | None. |
| Expressions | A flicker: he almost answers. Then his jaw sets. |
| Music and sound | The ringtone (the default one: he never set Marcus a custom ring). Three rings, the decline tone. Street noise resumes. |
| Gameplay transition | Control returns; objective updates. Toast: *"Missed call: Marcus."* |
| Objectives | **Walk through Southside** ✔ |

## Scene 1.8 — Lou's (objective "Visit Lou's barbershop")
Triggered when Xavier reaches Lou's (location trigger) after **Visit Grandma Ruth** is done. If he gets there first,
Lou waves through the window (bark: *"Boy, go see your grandmama first, then come see me!"*) and the scene waits.

| Field | Direction |
|---|---|
| Scene | 1.8 (cinematic `cs.act1.m01_lous`) |
| Location | Inside Lou's Barbershop: three chairs, a long mirror, a counter with a register and a radio, a bench along the window, framed photos of old customers |
| Time of day | 6:05 PM |
| Characters | XOmeezie, Lou, a boy in Lou's chair (about 9, "Lil Man") |
| Camera | (a) From inside, through the window: Xavier pushes the door; the bell rings. (b) Over Lou's shoulder into the mirror: Lou sees Xavier in the reflection and stops cutting. (c) Medium on Lou turning around, clippers still buzzing. (d) Two-shot for the exchange; (e) the hug, wide, the kid watching in the chair. |
| Positioning | Lou behind chair 1 (nearest the window), the boy in it. Xavier inside the door. |
| Animations | Lou: clippers in his right hand, comb in his left. Sees Xavier in the mirror, freezes, switches the clippers off, turns around slowly with both hands up like it's a robbery. Points the comb. Hugs Xavier one-armed so the clippers don't touch him. Boy: looks between them. |
| Dialogue | **LOU:** *(to the mirror)* Hold up. Hold UP. *(turns)* Somebody check the calendar, 'cause it must be Judgment Day. Xavier Hayes. In my shop.<br>**XOMEEZIE:** Lou.<br>**LOU:** Don't "Lou" me. Six years. Six. I cut your hair for your eighth-grade graduation and you ain't send me so much as a postcard.<br>**XOMEEZIE:** They still make postcards?<br>**LOU:** See, that's that big-city mouth. *(he hugs him, clippers held out)* You seen your grandmother?<br>**XOMEEZIE:** First stop.<br>**LOU:** Good answer. Only answer. *(to the boy)* Lil Man, this is the one I told you about. Used to hit threes on Magnolia with his eyes closed.<br>**LIL MAN:** He don't look like he can hoop.<br>**LOU:** He can't no more. Look at him. He soft. *(Xavier laughs)* |
| Expressions | Lou: theatrical outrage that is pure joy underneath. Xavier: relaxed for the first time in the game. |
| Music and sound | The shop radio plays old soul quietly. Clippers buzz, stop. Door bell. |
| Gameplay transition | The bell rings again. Cut to 1.9 without returning control. |
| Objectives | — |

## Scene 1.9 — The envelope
| Field | Direction |
|---|---|
| Scene | 1.9 (continues `cs.act1.m01_lous`) |
| Location | Lou's Barbershop |
| Time of day | 6:07 PM |
| Characters | XOmeezie, Lou, Lil Man, Malik Turner, Malik's friend (silent, stays by the door) |
| Camera | (a) From behind the counter: Malik walks in, the friend holds the door. (b) Medium on Malik, low angle, as he stops in the middle of the floor. (c) Lou, not looking up, back to cutting. (d) Malik turns, recognizes Xavier: a slow push on Malik. (e) Three-shot: Lou, Xavier and Malik in a triangle, the boy small in the chair between them. |
| Positioning | Malik center of the shop, facing Lou. The friend in the doorway. Xavier by the bench, to Malik's left. |
| Animations | Malik: walks in like he owns the floor, holds out his open hand palm up. When he sees Xavier, his hand drops. Lou: switches the clippers back on deliberately and keeps cutting. Lil Man shrinks in the chair. |
| Dialogue | **MALIK:** Lou. It's the first.<br>**LOU:** *(cutting)* First of what?<br>**MALIK:** Don't play. Envelope.<br>**LOU:** I been paying rent on this building since you was in Pull-Ups. I don't pay nobody else.<br>**MALIK:** It ain't rent. It's dues. Southside dues. Goldie's.<br>**LOU:** Goldie got my number. In twenty years Goldie never sent nobody in my shop for nothing.<br>**MALIK:** Times changed, old man. *(he turns, sees Xavier)* ...Oh, word? Hollywood.<br>**XOMEEZIE:** Malik.<br>**MALIK:** Look at you. Left without saying nothing to nobody, come back in them clean shoes. *(to Lou)* Envelope, Lou.<br>**LOU:** Malik, I been cutting your hair since you was five. You gonna stand in my shop and say "dues"? |
| Expressions | Malik: a performer's toughness, bitterness under it when he sees Xavier ("Hollywood" is an old wound: Xavier got out). Lou: calm on the surface, a muscle working in his jaw. The boy: scared. |
| Music and sound | Radio still playing; the song ends and the DJ talks under the scene. A low synth drone enters on "Hollywood." |
| Gameplay transition | The camera settles on Xavier. The choice appears (interactive dialogue, `dialogue.act1.m01_standoff`). |
| Objectives | — |

### The choice
**MALIK:** *(to Xavier, without turning his head)* You got something to say, Hollywood, or you just visiting?
- **"He said he ain't paying."** *(Stand your ground)* → scene 1.10a
- **"It's Lou's shop. Lou's call."** *(Stay out of it)* → scene 1.10b
- **"How much?"** *(Pay it)* → **MALIK:** Two hundred. → **XOMEEZIE:** I got forty. → **MALIK:** *(grins)* Then it's forty. → scene 1.10c

## Scene 1.10a — Stand your ground
| Field | Direction |
|---|---|
| Location / time | Lou's, 6:08 PM |
| Characters | Xavier, Malik, Lou, Lil Man, Malik's friend |
| Camera | Tight two-shot, Malik and Xavier chest to chest, profile. Cut to Lou setting the clippers down on the counter (insert: the clippers, still running, rattling on the glass). Wide as Malik backs off. |
| Positioning | Xavier steps between Malik and Lou's chair. |
| Animations | Malik steps in until they're inches apart. Xavier doesn't move. Lou sets down the clippers and turns around. Malik looks past Xavier at Lou, then backs up two steps, palms out, smiling. |
| Dialogue | **MALIK:** This ain't got nothing to do with you.<br>**XOMEEZIE:** I'm making it something to do with me.<br>**LOU:** *(quietly)* Not in my shop, Malik.<br>**MALIK:** *(backing off, grinning)* Aight. Aight, Hollywood. Southside got a long memory.<br>*(He leaves. The friend lets the door slam.)*<br>**LOU:** *(exhales)* ...Well. Welcome home. |
| Expressions | Xavier: very still. Malik: smiling with his mouth only. Lou: relief he covers with a joke. |
| Music and sound | The drone cuts on the door slam. Door bell. |
| Consequences | Lou Respect +3, Trust +2. Malik Resentment +3, Rivalry +2. Southside Respect +1. Flag `act1.m01.stood_up_to_malik`. |

## Scene 1.10b — Stay out of it
| Field | Direction |
|---|---|
| Location / time | Lou's, 6:08 PM |
| Camera | Medium on Lou walking around the chair to Malik; Malik shrinking in frame as Lou gets closer. Xavier in the background, arms folded, watching. |
| Animations | Lou switches the clippers off, wipes his hands on a towel, walks to Malik and stands over him (Lou is shorter; he doesn't need to be taller). Malik leaves first. Xavier allows himself a small smile. |
| Dialogue | **XOMEEZIE:** It's Lou's shop. Lou's call.<br>**LOU:** *(towel over his shoulder)* Malik. Your mama still on the usher board at Greater Mount Zion?<br>**MALIK:** ...What that got to do with—<br>**LOU:** I'm gonna see her Sunday. You want me to tell her what you came in here for? Or you want to go home?<br>**MALIK:** *(after a beat)* Goldie gonna hear about this.<br>**LOU:** Tell him I said hey.<br>*(Malik leaves.)*<br>**LOU:** *(to Xavier)* You always did know when to let a grown man work. |
| Expressions | Lou: utterly unbothered. Malik: embarrassed in front of Xavier, which is worse for him than a fight. |
| Consequences | Lou Respect +1, Trust +1. Malik Resentment +1. Flag `act1.m01.let_lou_handle_it`. |

## Scene 1.10c — Pay it
| Field | Direction |
|---|---|
| Location / time | Lou's, 6:08 PM |
| Camera | Insert on two twenties going from Xavier's hand to Malik's. Medium on Malik folding them away. Close on Lou's face in the mirror, staring at Xavier. |
| Animations | Xavier peels the bills from his pocket and holds them out without looking at Malik. Malik snaps them up, salutes with two fingers, leaves. Lou turns the clippers off and stares at Xavier in the mirror. |
| Dialogue | **MALIK:** Look at that. Hollywood got Hollywood money. *(leaves)*<br>**LOU:** *(still looking in the mirror)* You know what you just did?<br>**XOMEEZIE:** Got him out your shop.<br>**LOU:** You told him where the money at. He'll be back. And he'll bring a bigger envelope. |
| Expressions | Lou: disappointed, which on Lou looks like tired. Xavier: knows he's right, doesn't say so. |
| Consequences | Money −$40 (all of it). Lou Trust −1. Malik Resentment +1. Flag `act1.m01.paid_malik` (Mission 6: Malik's pressure on the Boulevard shops is heavier). |

## Closing beat (all three)
Back to a two-shot. **LOU:** Sit down, let me finish this boy's head. Darius been asking about you all week. Somebody
must have told him you was coming, 'cause he been by here three times today. → **Mission complete: Home Ain't Home.**
Mission 2 begins immediately (the door bell rings: scene 2.1).

---

## Branching and consequences
| Choice | Immediate | Carried forward |
|---|---|---|
| Ruth: tell the truth (node B) | Grandma Trust +2, Affection +1 | `act1.ruth.told_truth`: Mission 5 Grandma backs Xavier when Marcus pushes money on him |
| Tate: ask about the dues | Information only | `act1.tate.heard_about_dues`: an extra line in Mission 6 ("Ms. Tate told me about the dues") |
| Malik: stand your ground | Lou +, Malik ++ resentment | `act1.m01.stood_up_to_malik`: Malik starts Mission 3 angrier; Mission 4 Goldie has heard "you stood in Lou's shop" |
| Malik: let Lou handle it | Lou +, Malik + | `act1.m01.let_lou_handle_it`: Lou mentions it fondly in Mission 2 |
| Malik: pay | −$40, Lou −trust | `act1.m01.paid_malik`: Mission 6 starts with a second, bigger demand on Lou |

No choice here is "good" or "bad": standing up wins Lou's respect and makes an enemy; staying out keeps Xavier's head
down and lets Lou keep his dignity; paying protects Lou tonight and makes things worse later.

## Rewards
- Contact: Lou. Contact: Grandma Ruth (already known; the phone lists her as "Grandma").
- Relationships as above.
- Southside Respect +1 (any choice: he came back and he came to Lou's).

## Completion and failure
- **Complete** when Come home, Visit Grandma Ruth, Walk through Southside and Visit Lou's barbershop are done and
  the standoff choice has been made (its outcome scene reports `cutscene.cs.act1.m01_resolve_*.done`).
- **Cannot fail.** There is no combat or timer.

## Save state written
Flags `act1.ruth.told_truth`, `act1.tate.heard_about_dues`, `act1.m01.stood_up_to_malik` / `let_lou_handle_it` /
`paid_malik`, `clue.photo.first_seen`, `cutscene.<id>.seen` for each scene played. Relationships with Grandma, Lou,
Malik. Money. Clock (Day 1, about 6:10 PM at the end).

## Animations needed (final art)
Rideshare exit with duffel; duffel shoulder and drop; look-around idle; porch rocking + bean snapping (Grandma);
stand-from-rocker with rail support (Grandma, age 68); long hug with two back pats and arm's-length look; phone
pull-out, look, decline, pocket (Xavier); barber cutting loop with clippers and comb (Lou); "hands up" turn with
clippers; one-armed hug holding clippers; chest-to-chest standoff and back-off with palms out (Malik); towel over the
shoulder, walk-and-loom (Lou); cash hand-off; two-finger salute (Malik); seated kid fidget (Lil Man); Ms. Tate porch
lean, hand on hip.

## Implementation map
| Piece | Id |
|---|---|
| Mission | `mission.act1.home_aint_home` in `Data/Missions/act1.json` |
| Cinematics | `cs.act1.m01_opening`, `cs.act1.m01_phone`, `cs.act1.m01_lous`, `cs.act1.m01_resolve_stand`, `cs.act1.m01_resolve_lou`, `cs.act1.m01_resolve_pay` in `Data/Cinematics/act1_cinematics.json` |
| Dialogues | `dialogue.act1.ruth_homecoming`, `dialogue.act1.tate_porch`, `dialogue.act1.m01_standoff` in `Data/Dialogue/act1_dialogue.json` |
| New characters | `npc.malik` (Malik Turner) |
| Props | rideshare sedan (cinematic only), black SUV (until Mission 1 ends), Grandma's porch (steps, rail, rocker), Lou's interior (chairs, mirror, counter, bench) |
