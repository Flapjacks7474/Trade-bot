# Technical Decisions

Each entry: decision · reason · tradeoffs · rejected alternatives.

## TD-001 — Gameplay rules live in an engine-independent assembly
`FFTS.Simulation` has `noEngineReferences: true`. All rules (combat, economy, missions, memory, saves) are plain C#.
- **Why:** determinism, fast tests outside the editor (the dev environment had no Unity), clean separation of
  gameplay and presentation as the brief requires, and future server-authoritative multiplayer.
- **Tradeoffs:** a bridge layer (`FFTS.Runtime`) is needed. Vectors use `System.Numerics` in simulation and `UnityEngine` in runtime.
- **Rejected:** MonoBehaviour-centric logic (untestable without the editor, encourages monolithic scripts).

## TD-002 — Compile the simulation as netstandard2.1 / C# 9 in CI
`Tests/DotNet/Simulation/FFTS.Simulation.csproj` targets Unity's API surface and language level, with warnings as errors.
- **Why:** catches use of APIs or syntax Unity can't compile (records, file-scoped namespaces, newer BCL) without Unity.
- **Tradeoffs:** the same tests also need Unity's Test Runner to confirm the editor environment.

## TD-003 — Fixed-tick deterministic combat (60 Hz), 1D fight line
- **Why:** frame data (startup/active/recovery) must be exact for a fighting-game feel; determinism allows replays,
  AI regression tests and later netcode.
- **Tradeoffs:** fights happen on a line through the world (Def Jam-style arena feel), not free 3D. Group combat
  (RivalEncounter) will need an N-fighter extension with lane/target selection.
- **Rejected:** physics-driven hit detection (nondeterministic, hard to tune, expensive on mobile).

## TD-004 — Rock-paper-scissors core with explicit sub-states
Strikes beat grapples, grapples beat blocks/counters, blocks/counters beat strikes, dodges beat all during
invulnerability but cost stamina. Added states: HitStun, BlockStun, Dodging, Grappled, FinisherVictim.
- **Parry on PC:** the key list has no counter key, so a tap of Block within the Technique-scaled parry window counters.
  The window is measured from the *press edge*, so holding block never auto-parries (tested).

## TD-005 — Infinite-combo prevention is layered
Finite combo DAG (validator rejects cycles) + damage scaling + hitstun decay + stamina costs + breakaway escape.
Each layer has a test.

## TD-006 — AI perceives through delayed snapshots
The AI never reads opponent input. It sees opponent state `ReactionTicks` late and learns habits through decayed
counts. Normal reaction (14 ticks) is shorter than the haymaker's 16-tick startup, so heavies are reactable while jabs
(≈5) are not. Tuned after a test showed the original 20-tick reaction made all defence luck-based.

## TD-007 — Idempotency keys everywhere money or rewards move
Bank posts require a key; missions grant rewards under `reward.<mission>.<n>` and `branch.<mission>.<branch>.<n>`;
dialogue effects under `dialogue.<id>.<option>.<n>`. The reward ledger is saved. Replays run sandboxed.
- **Tradeoff:** ambient repeatable dialogue can't grant repeated effects. Intended: those need explicit keys per occurrence.

## TD-008 — Content as JSON TextAssets referenced by a ScriptableObject
`ContentLibrary` (ScriptableObject) lists TextAssets so the identical files are validated by the test suite.
- **Addressables:** planned for streaming district content (M11). Not used yet, because one district fits in memory and
  Addressables couldn't be verified without the editor.
- **Rejected for now:** ScriptableObject-per-move authoring (not testable outside Unity, merge-unfriendly).

## TD-009 — Hand-written camera rig instead of Cinemachine (temporary)
Cinemachine 3 is in the manifest, but its API couldn't be compile-checked here. `CameraRig` is small and isolated
behind explore/fight/finisher modes, so swapping in Cinemachine later is local. **Action:** replace in M2 polish once in-editor.

## TD-010 — Input System actions are built in code from engine-independent binding data
`InputBindingMap` holds defaults and overrides (saved with settings later). `InputSystemSource` creates actions at
runtime, and a legacy fallback compiles when `ENABLE_INPUT_SYSTEM` is absent. Kick is bound to **I** (not in the brief's list).

## TD-011 — Placeholder UI is IMGUI
The HUD, dialogue and fight bars use `OnGUI`: zero assets, works immediately, but is slow and not mobile-friendly.
FINESS OS and final HUD will be uGUI/UI Toolkit (KNOWN_LIMITATIONS).

## TD-012 — Graybox world generated at runtime from layout data
`SliceBuilder` builds Southside from `southside_layout.json`. **Why:** no editor to author scenes; data stays
validated and merge-friendly. **Later:** bake to authored scenes or prefabs per streaming cell once art exists.

## TD-013 — Likeness-rights gate in data
`CastingInfo.DisplayName` shows `PlaceholderName` unless `LikenessRightsCleared`. A test asserts all shipped crews default closed.

## TD-014 — Save envelope stores the payload as a string
The checksum then covers exact bytes. Newer-version saves are refused rather than "best effort" loaded.
`TypeNameHandling.None` prevents type-injection from tampered files.

## TD-015 — Story reveal is guarded in code and in content validation
`story.chairman.identity_revealed` requires chapter ≥ 7 **and** the reveal mission active/completed. The mission
validator rejects earlier missions setting it, and the dialogue parser rejects any dialogue setting it.

## TD-016 — Vehicle physics is a deterministic simulation model, collisions come from Unity
`VehicleDynamics` is a hand-written ground-plane model (drift angle instead of a tyre model), stepped at 60 Hz. Unity sweeps a box
toward the simulated position and reports closing speed back as an impact.
- **Why:** testable without the editor, deterministic for AI racers and future replays, consistent across PC/mobile, no
  WheelCollider tuning that can't be verified here.
- **Tradeoffs:** no suspension, ramps or rollovers; car-to-car contact is a stop-and-damage, not a shove. A WheelCollider or
  custom raycast-suspension upgrade can replace the presentation later without changing ownership, racing or save code.

## TD-017 — Racing AI uses the player's physics, no rubber-banding
AI cars run the same `VehicleDynamics` with their definition's stats. Difficulty comes only from skill (line, braking points,
mistakes). A test asserts no AI car ever exceeds its top speed.

## TD-018 — NPC travel happens in real seconds on a road graph; tiers change frequency, not movement
Schedules are evaluated in game hours; travel advances in real seconds at walking or driving speed along the road graph.
Distance tiers only batch updates (60 m every frame, 250 m every second, beyond that every 5 seconds), so off-screen NPCs
are never placed instantly. **Tradeoff:** a walker crossing the district can take hours of game time, so schedules start
trips early and important NPCs drive. Story pins outrank routines so a mission never waits on someone's day off.

## TD-019 — The protagonist is Xavier Omari Hayes, "XOmeezie"
Approved by Omar on 2026-11-28. First name Xavier, middle name Omari, last name Hayes; stage and street name XOmeezie.
The name is part of the story (Grandma, the photograph, the Chairman's messages), so it is fixed rather than player-chosen.
`PlayerIdentity.Name` defaults to "Xavier Omari Hayes", `StageName` to "XOmeezie", and `fighter.player` displays "XOmeezie".
The look is `look.player.default`, which follows `ArtSource/Reference/player_xomeezie_reference.png`.
- **Rejected:** a player-chosen first name (breaks voiced dialogue and the reveal clues).

## TD-020 — Two content configurations: commercial (original characters) and licensed (real artists)
Approved by Omar on 2026-11-28. The commercial-ready game is built around the original leaders Goldie, Verde, Blade,
Blueprint and Two Rings, each with their own identity, look, backstory and fighting style (`CharacterDatabase.md`). The
real-artist version (Future, Young Thug, 21 Savage, Lil Baby, 2 Chainz) is an optional licensed configuration that stays
off until rights are signed. It reuses the TD-013 gate. Details and rules: `LicensedContent.md`.
- **Pending approval:** move `CastingReference` out of the shipped data into a licensed-only file; give the crews
  original commercial names.

## TD-021 — Unity is the one official project; Unreal and the browser build are reference-only
Approved by Omar on 2026-11-28 (reverses the 2026-11-17 move to Unreal). All new work goes into the Unity project
(Unity 6.3 LTS, URP). `Unreal/` and `WebPrototype/` are kept, unmodified except for fixes the owner asks for, as
references for code, assets and ideas. They are no longer kept in sync: `Tools/sync-unreal-data.sh` is retired (kept, not
run), and the Unreal copy of the data will drift from `Assets/_Project/Data`, which stays the single source of truth.
- **Why:** one engine, one build, one place to judge quality. Unity covers PC (and, if ever wanted, other platforms) from one project
  and its C# simulation already holds the tested rules.
- **What carries over:** the C# simulation and data (already Unity-native); from the browser build, the procedural body
  builder, look mapping, fight staging and grade ideas; from Unreal, the FFTSCore rule ports as a cross-check.
- **Rejected:** keeping three builds in step (triples the work, and none reaches the visual bar).

## TD-022 — Free software only
Owner's rule (2026-11-28): every tool and piece of software in the pipeline is free. Unity Personal 6.3 LTS, Blender
(modeling, sculpting, retopology, UVs, cloth, texture painting, rigging), Material Maker, Krita, MakeHuman/MPFB (CC0
assets), MetaHuman (free, allowed in Unity), Mixamo, Rokoko Video free tier, Poly Haven and KayKit (CC0), Xcode with a
free Apple ID for iPhone test installs. Dropped: Character Creator, Headshot, Marvelous Designer, Substance Painter,
paid mocap tiers and paid Unity cloud builds. Freelance artists must deliver Blender-openable files.
Money that remains in the plan is people and store fees, not software: an optional freelance character artist, the Apple
Developer Program ($99/yr) when publishing to iPhone, Google Play ($25 once) when publishing to Android.
Update (same day): the owner chose no freelance artist; XOmeezie and the cast are built in Blender with these free tools.
With PC only (TD-023) the Apple and Google fees no longer apply; Steam's $100 Steam Direct fee applies only if the game is
sold on Steam (itch.io is free).

## TD-023 — PC only: desktops and laptops
Owner's decision (2026-11-28): the game ships for PC only, desktops and laptops. No iPhone (and no Android). Performance
targets: 60+ fps on Omar's desktop, a steady 30+ fps on a typical laptop, with two quality tiers (Desktop High, Laptop
Low). Mobile-specific work (touch controls, iOS builds, ASTC textures, Apple/Google accounts) leaves the plan. Existing
mobile-friendly code (the browser build's touch controls, the input abstraction) is kept, not deleted. Unity 6.3 LTS was
installed with Windows build support; the iOS and Android modules that were already queued are unused.

## TD-024 — Story scenes may place NPCs directly (scripted staging)
2026-11-30. NPCs normally move by walking their schedules (TD-016), and story pins send them to where a mission needs
them; the player then waits while they walk (BUG-027). For the v1.0 opening, a cinematic may end by **placing** named
NPCs at a location (`Stage` in the cinematic data → `LivingWorldManager.PlaceAt`). This is a story-scripted cut, the way
a film cuts to people already in place, not a change to travel: everywhere else NPCs still walk. Rule: a staged NPC's
story pin must agree with the place, otherwise the next schedule pass walks them away again (tests check both). The
general BUG-027 decision (approval #8) stays open for non-cinematic moments.

## TD-025 — Data-driven cinematics, presented by a small Unity player
2026-11-30. Story scenes are JSON (`Data/Cinematics/*.json`), not Timeline assets. The engine-free simulation owns the
data model, validation, *when* a scene plays (`CinematicDirector`: mission state, objectives, chosen branch, flags,
player location, once or once per mission attempt) and *what it changes* (story time, seen flags, effects through the
reward ledger, NPC staging, the `cutscene.<id>.done` trigger). The Unity `CinematicPlayer` only presents: a scripted
camera, graybox stand-ins for actors, procedural gestures, subtitles, cards, fades and a letterbox. Why: scenes are
reviewable as text and diffable, every condition is unit-tested without Unity, writers can add variants by flags, and
the same data drives the autoplay's captures. Unity Timeline/Cinemachine remain options for final art (the data maps
onto them: shots → camera clips, actions → animation tracks, lines → dialogue/VO tracks). Skipping a scene still applies
its end state, so skipping never breaks the story.

*Addendum 2026-12-01 (camera rules, after the first frame review in Unity).* The scene data stays as authored; the
player corrects where the graybox world and the blocking disagree: stand-ins are human width (0.6 x 0.5 m), the camera
never sits inside a person or behind a wall from its subject, it stays far enough from the subject that about a metre of
them fills the frame height at the shot's lens (at least 1 m), and when someone stands on the line to the subject it
slides sideways until they frame the shot from the edge. World labels hide while a scene plays. These rules can be
relaxed once characters have faces, so tighter close-ups read.

## TD-026 — Objectives can require earlier objectives
2026-11-30. Missions were a set of objectives completable in any order. v1.0's missions are scripted stories, so an
objective may now list `Requires` (objectives of the same mission that must be done first). Triggers for a blocked
objective are ignored (`MissionActionResult.Blocked`), markers stay hidden, and the HUD lists only open steps. Also
added: `Hidden` (story beats that complete inside a scene), per-objective `Rewards` (granted once, never on replay) and
`Hint` (shown as coaching during tutorial fights). Existing missions are unaffected (no `Requires` = old behaviour).
