# Mission 2 — Old Friends

| | |
|---|---|
| Mission id | `mission.act1.old_friends` |
| Act / order | Act 1 "Coming Home", mission 2 of 30 |
| Source | South Side Stories v1.0, Part IV, Mission 2 (barbershop reunion, the Darius and Lou lines, the five objectives) |
| Where / when | Lou's Barbershop, then Magnolia Courts. Day 1, 6:10–8:00 PM |
| Characters | XOmeezie, Lou, Darius Cole, Nia Brooks, Lil Man (leaving) |
| Prerequisites | Mission 1 complete |
| Unlocks | Mission 3 "First Impressions"; side mission "First Recording" (Tone's studio) |
| Status | Written 2026-11-30. Built 2026-12-01 (data, three scenes, tests); Unity play-test pending |
| Additions beyond v1.0 | ADD-009 (Nia's Back-to-School Jam), ADD-012 (the court lights), ADD-013 (Darius's sneaker hustle) |

## What this mission is for
The friends the player will care about before the city turns: Darius (the laugh), Nia (the one Xavier owes an
apology), Lou (the memory of the block). It introduces Goldie's crew through gossip, plants Marcus as the neighborhood's
quiet benefactor, and sets up tomorrow's event where Mission 3's fight happens.

**Beginning:** Darius bursts into Lou's; Nia follows with a box of flyers; the v1.0 conversation about the crews.
**Middle:** free conversations: Lou on the neighborhood (and Marcus), Nia on six years of silence.
**End:** Magnolia Courts at dusk with Darius: a few shots, old jokes, and the lights Marcus paid for.

## Flow
1. Scene 2.1 (reunion) → **Meet Darius** ✔.
2. Any order: **Talk to Lou** (dialogue; the crew questions also complete **Learn about the neighborhood**), **Meet Nia**
   (dialogue with Nia on the sidewalk outside the shop).
3. **Visit a local basketball court**: walk to Magnolia Courts → scene 2.2.
4. Optional: **Shoot around with Darius** (hoop marker at the courts).
5. Scene 2.3 (goodbye at the courts) once objectives 1–3 are done and Xavier has had a moment on the court (25 seconds
   of free play after scene 2.2, so the shoot-around is offered) → mission complete.

---

## Scene 2.1 — Old friends
| Field | Direction |
|---|---|
| Scene | 2.1 (cinematic `cs.act1.m02_reunion`) |
| Location | Lou's Barbershop |
| Time of day | Day 1, 6:12 PM |
| Characters | XOmeezie, Lou, Lil Man, Darius Cole, Nia Brooks |
| Camera | (a) Wide from the back of the shop: the door flies open, the bell nearly comes off. (b) Medium on Darius scanning the room. (c) Whip to Xavier on the bench. (d) Two-shot on the dap that turns into a hug that lifts Xavier off the floor. (e) Over Lou's shoulder: Nia in the doorway with a box of flyers. (f) Single on Nia, cool. (g) Single on Xavier, caught. (h) Four-shot for the crew talk: Lou at his chair, Darius perched on the counter, Nia by the door, Xavier on the bench. Slow push in as Lou talks about Goldie. |
| Positioning | Lil Man leaves as Darius arrives (they nearly collide). Darius ends up sitting on the counter; Nia stays standing near the door the whole scene: she hasn't decided to stay. |
| Animations | Darius: bursts in, points, two-hand dap, bear hug with a lift, sits on the counter (Lou slaps his leg; he stays). Nia: shoulders the door open, stops dead, sets the box on the bench, arms folded. Lou: back to sweeping hair, pointing with the broom. Xavier: stands for Darius, sits back down slowly for Nia. |
| Dialogue | **LIL MAN:** *(hopping down)* Thanks, Mr. Lou.<br>**LOU:** Tell your mama it's twelve dollars, not ten.<br>*(The door bursts open.)*<br>**DARIUS:** Where he at? WHERE HE— *(sees Xavier)* Nah. NAH. Somebody pinch me.<br>**XOMEEZIE:** D.<br>**DARIUS:** "D." He said "D" like he saw me yesterday. *(dap, hug, lifts him)* X! Look at you! You look rich. You rich? Tell me you rich.<br>**XOMEEZIE:** I'm not rich.<br>**DARIUS:** You smell rich.<br>**LOU:** That's my aftershave. He been in here ten minutes.<br>*(The door again. Nia, with a box of flyers. She stops.)*<br>**NIA:** So it's true.<br>**XOMEEZIE:** Nia.<br>**NIA:** Six years, Xavier. Not a call. Not a text. Not a "hey, I'm alive."<br>**XOMEEZIE:** I—<br>**NIA:** Don't. I'm working. *(to Lou)* Can I leave these? Back-to-School Jam tomorrow at Magnolia Courts. Free cuts, free backpacks, food, a 3-on-3. And nobody acting stupid.<br>**LOU:** Nobody acting stupid on Southside? Baby, you gonna need more than flyers.<br>**DARIUS:** *(to Xavier)* You picked a hell of a time to come back.<br>**XOMEEZIE:** What happened?<br>**DARIUS:** Same old stuff. Everybody trying to run something.<br>**LOU:** Everybody ain't running nothing. Half these boys don't even own the shoes they standing in.<br>**DARIUS:** Lou, tell him about Goldie.<br>**LOU:** *(leaning on the broom)* Goldie been running Southside long as I can remember. Car wash, the detail shop on Industrial, couple of the corner stores. Mostly he keep folks in line so the police don't have to.<br>**DARIUS:** And now everybody want to be under Goldie. Malik walking around saying "dues" like he got a badge.<br>**NIA:** Malik doesn't work for Goldie.<br>**DARIUS:** That's what I'm saying! Nobody know who work for who no more.<br>**NIA:** *(picking up her phone, already leaving)* Lou, thank you. *(at the door, without turning)* Welcome back, Xavier. |
| Expressions | Darius: joy, full volume. Nia: controlled anger that is mostly hurt; her "Welcome back" is the first thing she says softly. Lou: amused by everybody. Xavier: delighted by Darius, ashamed in front of Nia. |
| Music and sound | Radio: an upbeat old-school track that Darius's entrance seems to cue. It dips for Nia's entrance. Broom on tile. |
| Gameplay transition | Nia steps outside onto the sidewalk and stops to answer a call: she's still there when control returns. Darius stays on the counter. |
| Objectives | **Meet Darius** ✔. New: **Talk to Lou**, **Meet Nia**, **Learn about the neighborhood**, **Visit a local basketball court**, optional **Shoot around with Darius**. |

### Variants
- If `act1.m01.let_lou_handle_it`: after "nobody acting stupid", **LOU:** Malik came in here asking for envelopes tonight. I sent him home to his mama. **DARIUS:** *(cackling)* To his MAMA?
- If `act1.m01.stood_up_to_malik`: **DARIUS:** Wait. Malik was just in here? And you— X, you been back an hour!
- If `act1.m01.paid_malik`: **LOU:** And this one paid him. **DARIUS:** You PAID Malik? **XOMEEZIE:** Forty dollars. **DARIUS:** That's worse!

## Gameplay: Lou (objectives "Talk to Lou", "Learn about the neighborhood")
`dialogue.act1.lou_neighborhood`. Lou sweeps while he talks.

**LOU:** Go 'head. I see you got questions. You always had questions. Drove your grandmama crazy.
- **"Who's running what these days?"** → **LOU:** Whole city's cut up five ways. Goldie got Southside. East Ridge got that quiet fella, Verde: suits, businesses, never raises his voice. West End belong to Blade, and Blade is exactly what he sounds like. Downtown, the one they call Blueprint. And up in the Heights, Two Rings, who never met a camera he didn't like. *(beat)* They mostly stay out each other's way. Mostly. *(trigger: learn)* → *node B*
- **"What's Goldie like?"** → **LOU:** Proud. Smart. He'll sponsor a kids' league and break your car window the same week, and he'll tell you about both. He don't hide. That's what scares me about these new ones running around in his name. *(trigger: learn)* → *node B*
- **"How's Marcus?"** → *node C*

*Node B.* **LOU:** Anything else, or you gonna stand there while I sweep around you?
- **"How's Marcus?"** → *node C*
- **"That's enough for one night."** → *end*

*Node C (flag `act1.lou.asked_about_marcus`).* **LOU:** Your brother? *(the broom stops)* Marcus doing good. Real good. Too good to get his hair cut in here anymore, I'll tell you that. He got a man that comes to his house now. *(beat)* He paid for the new lights at the court, you know that? Didn't put his name on it big. Just a little plaque. That's Marcus. Always helping. *(he starts sweeping again)* Always.
- **"You don't sound happy about it."** → **LOU:** I'm happy for anybody who made it off Magnolia. I just like to know how. *(he shrugs)* Old man talking. Don't listen to me. → *end*
- **"That's Marcus."** → **LOU:** That's Marcus. → *end*

Ends → `dialogue.act1.lou_neighborhood.done` → **Talk to Lou** ✔. The crew answers report
`act1.m02.learned_neighborhood` → **Learn about the neighborhood** ✔ (if the player only asks about Marcus, the
objective stays open and Lou's next conversation offers the crew questions again).

## Gameplay: Nia (objective "Meet Nia")
`dialogue.act1.nia_sidewalk`, on the sidewalk outside Lou's. She finishes her call as he walks up.

**NIA:** *(into the phone)* —no, the tents come at ten, the DJ at one, and if the backpacks aren't there by noon I'm driving to the warehouse myself. Thank you. *(hangs up; to Xavier)* What.
- **"I'm sorry. I should've called."** *(Apologize; Nia Affection +2, Trust +1)* → **NIA:** Yeah. You should have. *(beat)* Okay. I heard you. → *node B*
- **"You look good, Nia."** *(Flirt; Nia Affection −1)* → **NIA:** Six years and that's your opener? Try again. → *(returns to the start with the apology and the explanation only)*
- **"I had to get out. I couldn't explain it then."** *(Truth; Nia Trust +2)* → **NIA:** You could've tried. *(beat)* I'm not mad you left, Xavier. Everybody wants to leave. I'm mad you left like we were part of what you were leaving. → *node B*

*Node B.* **NIA:** I'm running the Back-to-School Jam tomorrow. Sponsor money, city permit, two hundred kids. I could use somebody who can carry things and doesn't start trouble.
- **"I'll be there."** *(flag `act1.nia.promised_jam`; Affection +1)* → **NIA:** Two o'clock. Don't make me regret it. → *end*
- **"We'll see."** → **NIA:** That's what you said last time. *(she gets in her car)* → *end*

Ends → `dialogue.act1.nia_sidewalk.done` → **Meet Nia** ✔. Nia then drives off (she is next seen at the courts in
Mission 3).

## Gameplay: Darius
Scene 2.1 ends with Darius hopping off the counter: **DARIUS:** Courts, X. I'll meet you there. I got the ball in the car.
He leaves, and is already at the courts when the player gets there (ADD-022; he drove). Talking to him before scene 2.2
repeats the line as a bark.

## Scene 2.2 — Magnolia Courts (objective "Visit a local basketball court")
| Field | Direction |
|---|---|
| Scene | 2.2 (cinematic `cs.act1.m02_courts`) |
| Location | Magnolia Courts: two full courts, chain nets, new LED light poles, bleachers on one side |
| Time of day | About 7:20 PM, dusk; the court lights buzz on during the scene |
| Characters | XOmeezie, Darius |
| Camera | (a) Wide from the far baseline as Xavier walks onto the court; Darius shooting alone. (b) Medium on Darius missing a jumper badly. (c) Two-shot from the bleachers as they talk, passing the ball. (d) The lights flicker on one pole at a time; the camera tilts up to the last one and finds the small plaque on the pole: **"Lights donated by Marcus Hayes. For Magnolia."** (e) Close on Xavier reading it. |
| Positioning | Darius at the free-throw line, Xavier walking in from the sideline. They end up side by side under the rim. |
| Animations | Darius: dribbles between the legs, shoots, misses, chases the ball. Passes to Xavier (chest pass). Xavier: catches, spins it in his hands, doesn't shoot yet. Looks up at the lights. |
| Dialogue | **DARIUS:** *(missing)* That's the wind.<br>**XOMEEZIE:** It's August. There's no wind.<br>**DARIUS:** It's Southside wind. You been gone, you forgot. *(passes)* So what you doing back for real? Don't give me the grandma speech. I already know she called you. She called me too.<br>**XOMEEZIE:** She called you?<br>**DARIUS:** Asked if you was eating. I said how would I know, he don't call nobody. *(beat)* She was worried, X.<br>**XOMEEZIE:** About me?<br>**DARIUS:** About everybody. *(he gestures at the block)* Malik's brother got locked up last year. Since then Malik been... I don't know. Loud. Mad at everybody who got something.<br>**XOMEEZIE:** And you?<br>**DARIUS:** Me? I'm GOOD. I'm in sneakers now. Resale. Legit. Mostly legit. I got a guy.<br>**XOMEEZIE:** You always got a guy.<br>**DARIUS:** And I'm always right about the guy! ...Sometimes.<br>*(The lights come on, pole by pole.)*<br>**DARIUS:** Your brother did that. Paid for all of it. Didn't even come to the ribbon thing.<br>**XOMEEZIE:** *(reading the plaque)* "For Magnolia."<br>**DARIUS:** He'll do anything for this block. Except come to it. |
| Expressions | Darius: jokes as armor, a real flash of worry when he talks about Grandma and Malik. Xavier: something complicated at the plaque: pride, and a little resentment that Marcus is everywhere without being anywhere. |
| Music and sound | Ball bouncing on concrete, chain net rattle, the electrical hum of the lights turning on. Low, warm theme returns under the plaque shot. |
| Gameplay transition | Control returns on the court. Ball marker at the free-throw line. |
| Objectives | **Visit a local basketball court** ✔. Optional **Shoot around with Darius** appears. |

## Gameplay: shoot around (optional)
Hoop marker, verb "shoot", prompt *"Shoot around with Darius"*. Three uses, each a toast and a Darius bark:
1. *"Swish."* — **DARIUS:** Okay, okay. Lucky.
2. *"Off the back iron."* — **DARIUS:** THERE it is. Hollywood got Hollywood range.
3. *"Swish."* — **DARIUS:** ...Aight, you still got it. Don't tell nobody I said that.
Trigger `interact.courts.shoot` (completes the optional objective on the first shot). A real shooting minigame is a
later feature (Part VII "Basketball"); this is the placeholder that keeps the beat.

## Scene 2.3 — Tomorrow
Plays when **Meet Darius**, **Talk to Lou**, **Meet Nia** and **Visit a local basketball court** are done and Xavier is
at the courts.

| Field | Direction |
|---|---|
| Scene | 2.3 (cinematic `cs.act1.m02_goodnight`) |
| Location | Magnolia Courts, under the lights |
| Time of day | About 8:00 PM, dark, lights on |
| Characters | XOmeezie, Darius |
| Camera | Wide two-shot from half court, both small under the lights, then a medium on Darius walking backwards toward his car. |
| Positioning | Darius walks toward the parking side, still talking. |
| Animations | Darius: spins the ball on a finger (it falls), picks it up, points at Xavier while walking backwards. |
| Dialogue | **DARIUS:** Tomorrow. Nia's thing. 3-on-3, two o'clock. I need you, my last teammate pulled a hamstring getting out of his car.<br>**XOMEEZIE:** Getting out of his car.<br>**DARIUS:** He's forty. *(beat)* And X? Wear something that ain't from 2019.<br>*(He's gone. Xavier alone under the lights, ball in hand. He shoots. Swish. Nobody sees.)* |
| Expressions | Xavier, alone: the first unguarded smile of the game. |
| Music and sound | The theme resolves. The swish is the last sound before the fade. |
| Gameplay transition | Fade to black, fade up on free roam. Toast: *"Mission complete: Old Friends."* Mission 3 objective appears: **Head home for the night**. |
| Objectives | Mission complete |

## Branching and consequences
| Choice | Immediate | Carried forward |
|---|---|---|
| Nia: apologize / truth / flirt | Affection and Trust as listed | Mission 3 opening line varies; Nia's story chain (Part VI) starts warmer or colder |
| Nia: promise to come | Affection +1 | `act1.nia.promised_jam`: in Mission 3 she has a job waiting for him ("You came. Grab that box.") |
| Lou: ask about Marcus | — | `act1.lou.asked_about_marcus`: Lou brings Marcus up first in later visits |

## Rewards
Contacts: Darius Cole, Nia Brooks. Relationships as above; Darius Friendship +3 (automatic: he's just happy).

## Completion and failure
Complete when Meet Darius, Talk to Lou, Meet Nia, Learn about the neighborhood and Visit a local basketball court are
done (scene 2.3 then plays). Cannot fail.

## Save state written
Flags `act1.nia.promised_jam`, `act1.lou.asked_about_marcus`, `act1.m02.learned_neighborhood`, cinematic seen flags.
Relationships: Lou, Nia, Darius.

## Animations needed (final art)
Door burst; two-hand dap into a lifting bear hug; sitting on a counter; arms-folded standing (Nia); phone call walk-and-
talk (Nia); sweeping with a broom and pointing with it (Lou); dribble, jumper, miss, chase; chest pass and catch; ball
spin on a finger and drop; walking backwards while talking; car door in and out (Nia, Darius).

## Implementation map
| Piece | Id |
|---|---|
| Mission | `mission.act1.old_friends` |
| Cinematics | `cs.act1.m02_reunion`, `cs.act1.m02_courts`, `cs.act1.m02_goodnight` |
| Dialogues | `dialogue.act1.lou_neighborhood`, `dialogue.act1.nia_sidewalk` |
| New character | `npc.darius` (Darius Cole) |
| Layout | Hoop marker at Magnolia Courts (`ia.courts.shoot`); court light poles and plaque (props) |
