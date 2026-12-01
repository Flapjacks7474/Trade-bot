# Mission 3 — First Impressions

| | |
|---|---|
| Mission id | `mission.act1.first_impressions` |
| Act / order | Act 1 "Coming Home", mission 3 of 30 |
| Source | South Side Stories v1.0, Part IV, Mission 3 (a neighborhood event turns into a fight; the combat tutorial; Goldie hears about XOmeezie) |
| Where / when | Grandma's (night and morning), Magnolia Courts (the Back-to-School Jam), Goldie's Detail. Day 1 night to Day 2, 9:00 PM |
| Characters | XOmeezie, Grandma Ruth, Nia, Darius, Lou, Ms. Tate, Malik Turner, Malik's friend (silent), Goldie (first appearance), the crowd |
| Prerequisites | Mission 2 complete |
| Unlocks | Mission 4 "The Introduction" (not yet written: free roam continues); side missions "Spar Day" (Dre) and "Porch Lights" |
| Status | Written 2026-11-30. Built 2026-12-01 (data, seven scenes, tests); Unity play-test pending |
| Additions beyond v1.0 | ADD-009 (the Jam), ADD-010 (Malik is the opponent), ADD-011 (Goldie's Detail), ADD-014 (Goldie's doubt about Malik) |

## What this mission is for
The game's first fight, taught as the fight happens. It must feel forced on Xavier (v1.0: "forced to defend himself"),
public (the whole block is filming) and costly: Nia's event gets ruined either way. It ends by moving the camera to
Goldie, so the player knows a bigger man is now paying attention.

**Beginning:** night at Grandma's, then the Jam: tents, music, kids, everybody we've met.
**Middle:** the 3-on-3. Malik shows up, the game turns ugly, the player decides how the first punch happens; the fight
teaches block, dodge, combos, grappling, health and stamina, with Darius coaching from the sideline.
**End:** the aftermath (how Xavier treats a beaten man), then Goldie's Detail at night: Malik shows Goldie the video.

## Flow
1. **Head home for the night**: use the bed marker at Grandma's (`ia.grandma_house.rest`) → scene 3.1 (time skip to Day 2, 1:40 PM).
2. **Go to the Back-to-School Jam**: Magnolia Courts → scene 3.2.
3. Optional **Help Nia hand out backpacks** (marker at Nia's tent).
4. **Join Darius's 3-on-3** (marker at the court) → scene 3.3 → choice → fight.
5. **Win the fight against Malik**; optional tutorial objectives during it: **Block a punch**, **Dodge an attack**, **Land a three-hit combo**, **Throw him**.
6. After the win: a short beat (Malik on the ground, phones up) → choice → scene 3.4.
7. **Head home**: walking back to Grandma's (ADD-023) → scene 3.5 (Goldie, 9 PM) → mission complete.
Losing the fight plays a short scene (Darius: "Get up. Run it back.") and the fight restarts; the way Xavier started it
the first time stands (ADD-024). Rest, the Jam and joining the game are checkpoints.

---

## Scene 3.1 — Morning
| Field | Direction |
|---|---|
| Scene | 3.1 (cinematic `cs.act1.m03_morning`) |
| Location | Grandma Ruth's porch |
| Time of day | Day 2, 1:40 PM (the scene starts on black: "THE NEXT DAY") |
| Characters | XOmeezie, Grandma Ruth |
| Camera | (a) Title card on black. (b) Wide on the porch: Grandma on the steps with a cooler, Xavier coming out of the door, rested, in a fresh shirt. (c) Two-shot as she hands him the cooler. (d) Close on Grandma for her last line. |
| Positioning | Grandma on the top step, a big cooler beside her. Xavier in the doorway. |
| Animations | Xavier stretches in the doorway. Grandma pats the cooler lid twice. Xavier lifts it (it's heavy: a small stagger). |
| Dialogue | *(with `act1.nia.promised_jam`)* **GRANDMA RUTH:** Nia came by this morning. Said you promised her. **XOMEEZIE:** I did. **GRANDMA RUTH:** Mm-hm. I told her I'd believe it when I see it. (ADD-021)<br>*(without it)* **GRANDMA RUTH:** Nia came by this morning. Asked if you was coming. I said he'll be there.<br>**XOMEEZIE:** I said "we'll see."<br>**GRANDMA RUTH:** You said yes. You just said it the coward way.<br>*(both)* **GRANDMA RUTH:** *(pats the cooler)* Sweet tea. For her tent. Don't drink it all walking down there.<br>**XOMEEZIE:** You coming?<br>**GRANDMA RUTH:** Bernice and me going to sit in the shade and judge everybody. Go on. |
| Expressions | Grandma: teasing, sure of herself. Xavier: caught, amused. |
| Music and sound | Morning birds, a lawnmower two houses down. Distant DJ soundcheck from the courts ("check, check, one two"). |
| Gameplay transition | Control returns on the porch, cooler carried (a hand prop). |
| Objectives | **Head home for the night** ✔. New: **Go to the Back-to-School Jam**. |

## Scene 3.2 — The Jam
| Field | Direction |
|---|---|
| Scene | 3.2 (cinematic `cs.act1.m03_jam`) |
| Location | Magnolia Courts, transformed: three white tents (backpacks, food, Lou's free cuts), a DJ table on the bleachers, a grill smoking, two hundred people |
| Time of day | 2:05 PM, hot, bright |
| Characters | XOmeezie, Nia, Darius, Lou (cutting a kid's hair under a tent), Grandma Ruth and Ms. Tate (lawn chairs in the shade), the crowd |
| Camera | (a) A crane down from the DJ's speaker stack onto the crowd. (b) Following Xavier through the crowd with the cooler, steadicam at shoulder height: kids running past, Lou waves a comb, Grandma and Ms. Tate pointedly don't wave (then do). (c) Nia at the backpack tent, clipboard, headset; she sees the cooler before she sees him. (d) Two-shot over the table. (e) Darius on the court, waving his arms. |
| Positioning | Nia behind the backpack table. Darius at the court's center circle with a teammate (a teenager, background). |
| Animations | Nia: checking boxes on a clipboard, tapping her headset, then taking the cooler without breaking stride. Darius: jumping, waving both arms. Lou: cutting, pointing a comb. Ms. Tate and Grandma: fanning themselves with Nia's flyers. |
| Dialogue | **NIA:** *(into the headset)* —I need another case of water at the food tent, please— *(sees the cooler)* Is that Ruth's sweet tea?<br>**XOMEEZIE:** She said don't drink it walking down here.<br>**NIA:** Did you?<br>**XOMEEZIE:** A little.<br>**NIA:** *(taking it; the corner of her mouth moves)* You came.<br>*(variant with `act1.nia.promised_jam`: "You came. Grab that box: backpacks for the second graders, blue ones.")*<br>**DARIUS:** *(from the court)* X! X! We need a third! Nia, release him!<br>**NIA:** He's not mine to release. *(to Xavier)* Go. Don't break anything. |
| Expressions | Nia: busy, a little warmer than last night. |
| Music and sound | The DJ is playing a crowd-pleaser; grill sizzle; kids screaming happily. |
| Gameplay transition | Control returns by the backpack tent. |
| Objectives | **Go to the Back-to-School Jam** ✔. New: **Join Darius's 3-on-3**; optional **Help Nia hand out backpacks**. |

## Gameplay: backpacks (optional)
Marker at Nia's tent, verb "use", prompt *"Hand out backpacks"*. Toast: *"Twenty backpacks, twenty kids, one little girl
who asks if you're famous. You say no. She says 'You look famous.'"* Nia Affection +1. Trigger
`interact.courts.backpacks`.

Barks around the Jam (talk to them): **Lou:** *"Free cuts till three. You next if you sit still."* **Grandma:**
*"We judging. Don't block the view."* **Ms. Tate:** *"That Nia work too hard. Somebody marry that girl."*

## Scene 3.3 — The 3-on-3
| Field | Direction |
|---|---|
| Scene | 3.3 (cinematic `cs.act1.m03_confrontation`) |
| Location | Magnolia Courts, main court; the crowd lines the fence |
| Time of day | 2:20 PM |
| Characters | XOmeezie, Darius, the teenage teammate, Malik, Malik's friend, the crowd (phones come out), Nia (arriving at the end) |
| Camera | (a) Fast cuts of the game: Xavier's crossover, Darius's layup, the crowd cheering. (b) Wide from the fence: Malik and his friend walk onto the court mid-play. (c) Medium on Malik taking the ball out of the teammate's hands. (d) Over Xavier's shoulder on Malik. (e) The shove: Darius hits the concrete, low angle. (f) The crowd: a ring of phones held up. (g) Close on Xavier deciding. |
| Positioning | Malik at the top of the key; Xavier between Malik and the fallen Darius; the crowd closes into a loose ring. |
| Animations | Malik: palms the ball, bounces it off the teammate's chest, walks into Xavier's space. Shoves Darius (who tries to step between them) to the ground. Darius: hits the ground hard, gets up holding his elbow. Crowd: phones up, a few people backing away with their kids. |
| Dialogue | **MALIK:** *(walking on)* Y'all playing on my court?<br>**DARIUS:** It's the city's court, Malik. Nia got a permit.<br>**MALIK:** Nia got a permit. *(laughs)* *(to Xavier)* Hollywood back for one day and he already at the kiddie park playing hero.<br>**XOMEEZIE:** It's a back-to-school jam, Malik. Go home.<br>**MALIK:** I am home. I never left. *(louder, to the crowd)* Y'all know who this is? This Marcus Hayes' little brother. Left this block like it was on fire, now he back to collect.<br>**DARIUS:** *(stepping between)* Malik, chill, there's kids—<br>*(Malik shoves Darius to the ground.)* |
| Expressions | Malik: performing for the crowd, ugly and wounded at once. Darius: shock, then anger. Xavier: cold. |
| Music and sound | The DJ's record scratches to a stop: someone killed the music. Crowd murmur rising. |
| Gameplay transition | The choice appears (`dialogue.act1.m03_fight_start`). |
| Objectives | — |

### The choice
**MALIK:** What, Hollywood? You gonna do something?
- **"Not here, Malik. There's kids. Walk away."** *(Talk him down)* → **MALIK:** Kids should see this. *(He swings anyway.)* → fight. Flag `act1.m03.tried_to_talk`. Witnesses saw Malik throw first.
- **"Pick him up. Then leave."** *(Stand your ground)* → **MALIK:** Make me. *(he squares up)* → fight. Flag `act1.m03.stood_ground`.
- *(Swing first)* → Xavier throws the first punch. Flag `act1.m03.swung_first`. Witnesses saw Xavier throw first.
All three start the fight with `fighter.malik` (street venue). The crowd is the ring.

## The fight: Malik Turner (combat tutorial)
- **Opponent:** `fighter.malik`. Scrapper, street style, aggressive and easy: he swings wide and gasses out. Built so a
  first-time player wins by learning, not by luck.
- **Teaching:** the tutorial objectives appear in the mission panel during the fight, each with the control, and
  Darius shouts the matching line from the fence when it is next:
  1. **Block a punch** (hold Block) — **DARIUS:** "Hands up, X! He telegraphs everything!"
  2. **Dodge an attack** (Dodge, costs stamina) — **DARIUS:** "Move your feet! Make him miss!"
  3. **Land a three-hit combo** (Light, Light, Heavy) — **DARIUS:** "Now put it together!"
  4. **Throw him** (Grapple when close) — **DARIUS:** "Grab him! Put him on the ground!"
  Health and stamina: the first time Xavier's stamina drops below a third, a toast explains *"Stamina: attacks, blocks
  and dodges spend it. Back off and it comes back."*; the first time his health drops below half, *"Health: if it
  runs out, you lose. Block or dodge to stop the bleeding."*
- **Win:** knockout or more health at time-up. **Lose:** "DEFEATED", then a short scene (`cs.act1.m03_rematch`):
  **DARIUS:** "Get up. Run it back." The fight restarts; nothing else is lost (ADD-024).

## After the win: the choice
`dialogue.act1.m03_aftermath`. Malik is on the ground, the crowd silent, phones still up.

**MALIK:** *(spitting)* ...This what you came back for?
- *(Help him up)* — Xavier offers his hand. **MALIK:** *(slaps it away, gets up alone)* I don't need nothing from you, Hollywood. — Flag `act1.m03.offered_hand`. Malik Resentment +1 (pride), Southside Respect +2, Darius Friendship +1.
- *(Walk away)* — Xavier turns his back and goes to Darius. — Flag `act1.m03.walked_away`. Southside Respect +1.
- **"Tell Goldie I said hi."** — Flag `act1.m03.message_for_goldie`. Southside Fear +2, Malik Resentment +3. (Goldie sees it in the video.)

## Scene 3.4 — The aftermath
| Field | Direction |
|---|---|
| Scene | 3.4 (cinematic `cs.act1.m03_aftermath`) |
| Location | Magnolia Courts |
| Time of day | 2:30 PM |
| Characters | XOmeezie, Darius, Nia, Lou, Grandma Ruth, Ms. Tate, the crowd; Malik and his friend leaving |
| Camera | (a) Wide: Malik and his friend pushing out through the crowd; phones follow them, then swing back to Xavier. (b) Medium on Darius, elbow scraped, grinning. (c) Nia pushing through the crowd, headset around her neck. (d) Two-shot, Nia and Xavier. (e) Across the court: Grandma in her lawn chair, looking straight at him. Slow push in on her. |
| Positioning | Darius beside Xavier; Nia arrives from the tents; Grandma stays in her chair 20 m away: she doesn't come to him. |
| Animations | Darius: shakes out his elbow, throws an arm around Xavier. Nia: stops a step short, looks at the crowd, at the phones, at him. Grandma: doesn't move; Ms. Tate leans over and whispers to her. |
| Dialogue | **DARIUS:** X! *(winces at his elbow)* Okay that hurt. That hurt me. You good?<br>**XOMEEZIE:** I'm good. You?<br>**DARIUS:** I'm great. I'm gonna be on the internet.<br>**NIA:** *(arriving)* My event, Xavier.<br>*(variant `act1.m03.swung_first`: "You hit him first. In front of two hundred kids. At my event.")*<br>*(variant `act1.m03.tried_to_talk`: "I saw. You tried. *(beat)* It doesn't matter. Look at them." She nods at the phones.)*<br>**XOMEEZIE:** Nia—<br>**NIA:** I have a sponsor here. I have to go apologize to a man from a bank. *(she goes)*<br>**LOU:** *(from his tent, not looking up from the head he's cutting)* Somebody turn the music back on. Show's over.<br>*(The DJ starts a record. The crowd breaks up, slowly.)*<br>*(Across the court, Grandma Ruth. She doesn't come over. She looks at him for a long moment.)*<br>*(variant `act1.m03.swung_first`, Grandma, to Ms. Tate, heard faintly: "I didn't raise him to throw the first one.")*<br>*(otherwise: "Go put some ice on that hand," she calls, and goes back to fanning herself.)* |
| Expressions | Darius: thrilled and hurting. Nia: tired, disappointed, embarrassed in front of her sponsor. Grandma: unreadable from far away; close up, worried. |
| Music and sound | Silence, then the DJ's record comes back in mid-song. |
| Gameplay transition | Cut to black. |
| Objectives | **Join Darius's 3-on-3** ✔, **Win the fight** ✔ |

## Scene 3.5 — Goldie
| Field | Direction |
|---|---|
| Scene | 3.5 (cinematic `cs.act1.m03_goldie`) |
| Location | Goldie's Detail, a car-detailing shop on Industrial: one bay open to the night, a gold-trimmed black sedan on the lift, framed photos of Southside youth league teams on the office wall |
| Time of day | Day 2, 9:00 PM |
| Characters | Goldie, Malik, Malik's friend (outside) |
| Camera | (a) Exterior, wide: the shop's sign, light spilling from the open bay. (b) Inside, low and slow: a hand polishing a gold rim, the camera rising to reveal Goldie: late forties, grey waves, neat grey goatee, gold Cuban link, reading glasses pushed up on his head. (c) Malik entering behind him, one eye swelling. (d) Insert: the phone screen playing the fight video (Xavier's last move, the crowd's roar). (e) Two-shot. (f) Close on Goldie as he says "Hayes." (g) Close on Malik when Goldie asks who sent him. (h) Goldie alone, replaying the video, then the phone call. |
| Positioning | Goldie crouched at the car's wheel; Malik standing behind him, then holding the phone out over his shoulder. |
| Animations | Goldie: polishes, doesn't turn around. Takes the phone without looking, watches, a slow smile. Stands (knees crack), takes off the glasses. Malik: shifting his weight, touching his eye. |
| Dialogue | **MALIK:** Goldie. You need to see this.<br>**GOLDIE:** *(polishing)* I need to see a lot of things, young'n. Most of 'em I don't want to.<br>*(Malik holds out the phone. Goldie takes it. The video: the crowd's roar.)*<br>*(variant `act1.m03.message_for_goldie`: on the video, clear as day, Xavier: "Tell Goldie I said hi." Goldie laughs out loud: "He said hi.")*<br>**GOLDIE:** Who's this?<br>**MALIK:** Xavier Hayes. Ruth Hayes' grandson. Been gone six years. Came back two days ago acting like he own Magnolia.<br>**GOLDIE:** *(still watching)* Hayes.<br>**MALIK:** He got lucky. I want him handled.<br>**GOLDIE:** *(hands the phone back; stands slowly)* Handled. *(beat)* Malik, who told you to go in Lou's shop asking for envelopes?<br>**MALIK:** *(a pause too long)* ...Everybody paying, Goldie. I'm just—<br>**GOLDIE:** Everybody paying who?<br>*(Silence.)*<br>**GOLDIE:** Go put some ice on that eye.<br>*(Malik goes. Goldie watches the bay door until he's gone. Then he picks his own phone up off the workbench and dials.)*<br>**GOLDIE:** *(into the phone)* Find out where Ruth Hayes' grandson laying his head. *(beat)* I want to meet him. *(beat)* Politely. |
| Expressions | Goldie: amused, then interested, then (with Malik) very still. Whatever he knows about the envelopes, he doesn't show it. Malik: humiliated twice in one day. |
| Music and sound | Shop radio (slow, old R&B). The polishing cloth. The video's tinny crowd roar. A deep, slow bass motif for Goldie (his theme) under the phone call. |
| Gameplay transition | Fade out. Toast: *"Mission complete: First Impressions."* Free roam at Grandma's, Day 2 evening. |
| Objectives | Mission complete |

Deliberately unresolved: whether Goldie sent Malik. Mission 6 (Southside Problems) answers it: he didn't, and someone
else is behind the pressure.

---

## Branching and consequences
| Choice | Immediate | Carried forward |
|---|---|---|
| Fight start: talk / stand / swing first | Witness memory: who threw first | Nia's reaction (scene 3.4); Grandma's line; Mission 4 Goldie opens with "Heard you tried to talk him out of it" / "Heard you hit him first" |
| After: offer hand / walk away / message | Respect or Fear on Southside; Malik's resentment | `act1.m03.message_for_goldie` makes Goldie's first line in Mission 4 "So. You said hi." Offering a hand is remembered by Darius (his story chain) |
| Help with backpacks | Nia +1 | Counts toward Nia's chain warmth |

## Rewards
Southside Respect +3 for winning (plus the choice above). Darius Friendship +2. Money +$0 (nobody pays you for this).
Flag `act1.goldie_aware` (Mission 4's trigger).

## Completion and failure
- **Complete** after scene 3.5.
- **Fail:** losing to Malik. Recovery: restart from the fight choice (checkpoint); no penalty.

## Save state written
Flags listed above, `act1.goldie_aware`, cinematic seen flags, relationships with Malik, Nia, Darius, Grandma; Southside
reputation; witness memories of the fight (existing witness system).

## Animations needed (final art)
Cooler carry (two-handed, heavy); crowd idle loops (fanning, phone filming, kids running); DJ scratch; clipboard and
headset (Nia); basketball game loops (crossover, layup, check ball); palm the ball and bounce it off a chest (Malik);
shove and fall to concrete (Darius); square-up; the fight set (street style, already in the rig: 252 clips); offered
hand slapped away; arm around the shoulder (Darius); lawn-chair sitting and leaning to whisper (Grandma, Ms. Tate);
crouched rim polishing, standing with stiff knees, glasses off (Goldie); phone hold-out over the shoulder (Malik).

## Implementation map
| Piece | Id |
|---|---|
| Mission | `mission.act1.first_impressions` |
| Cinematics | `cs.act1.m03_morning`, `cs.act1.m03_jam`, `cs.act1.m03_confrontation`, `cs.act1.m03_rematch` (after a loss, once per attempt), `cs.act1.m03_post_fight` (Malik on the ground, then the choice), `cs.act1.m03_aftermath`, `cs.act1.m03_goldie` |
| Dialogues | `dialogue.act1.m03_fight_start`, `dialogue.act1.m03_aftermath` |
| Fighter | `fighter.malik` |
| New characters | `npc.goldie` placed at Goldie's Detail (talkable after this mission: "Not yet, young'n. I'll send for you.") |
| Layout | New location `location.southside.goldies_detail`; Jam tents, DJ table and grill at the courts (visible only during this mission); markers `ia.courts.backpacks`, `ia.courts.game` |
| Triggers | New `combat.tutorial.dodged` (player dodges an attack) |
