#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using FFTS.Combat;
using FFTS.Core;
using FFTS.Missions;
using UnityEngine;

namespace FFTS.Runtime
{
    /// <summary>
    /// Plays the opening and Missions 1-3 through the live scene the way a player would: lets each story scene play
    /// (at 4x, one capture per shot), goes to places, faces the person or marker,
    /// checks that the interaction prompt picks the right thing, presses Interact, picks dialogue options and fights
    /// (an AI drives the player's fighter). Every step is checked against the mission state, and anything that goes
    /// wrong, plus every Console error, is written to Logs/ffts_autoplay.txt as a BUG line.
    /// Movement between places is a teleport, so this tests the mission, dialogue and fight wiring, not the walking.
    /// Start it with FFTS > Autoplay Chapter 1 (editor) or by adding the component in a development build.
    /// </summary>
    public sealed class ChapterAutopilot : MonoBehaviour
    {
        /// <summary>Set by the editor tools: renders the main camera into the given PNG path.</summary>
        public static Action<string> Capture;

        public const string M1 = "mission.act1.home_aint_home", M2 = "mission.act1.old_friends", M3 = "mission.act1.first_impressions",
            SparDay = "mission.ch1.old_friends", Recording = "mission.ch1.first_recording", Porch = "mission.ch1.porch_lights",
            Errand = "mission.side.grandmas_errand", LegacyHome = "mission.ch1.home_again";
        private const string Grandma = "location.southside.grandma_house", Shop = "location.southside.barbershop",
            Courts = "location.southside.basketball_courts", Goldies = "location.southside.goldies_detail";

        private static readonly string[] ChapterMissions = { M1, M2, M3, Errand, Recording, SparDay, Porch, LegacyHome };

        private CoreGameManager _gm;
        private string _logPath, _shotDir;
        private int _bugs, _steps, _shots, _warnings, _scenes;
        private readonly List<string> _waits = new List<string>();
        private readonly List<string> _toasts = new List<string>();

        private static string Root => Application.isEditor ? Path.GetDirectoryName(Application.dataPath) : Application.persistentDataPath;

        private void Start()
        {
            _logPath = Path.Combine(Root, "Logs", "ffts_autoplay.txt");
            _shotDir = Path.Combine(Root, "Logs", "autoplay");
            Directory.CreateDirectory(_shotDir);
            foreach (var f in Directory.GetFiles(_shotDir, "*.png")) File.Delete(f);
            File.WriteAllText(_logPath, "");
            CinematicPlayer.ShotMidpoint += OnShot;
            StartCoroutine(Run());
        }

        private void OnDestroy()
        {
            Application.logMessageReceived -= OnConsole;
            CinematicPlayer.ShotMidpoint -= OnShot;
            Time.timeScale = 1f;
        }

        private void OnShot(FFTS.Cinematics.CinematicDefinition c, FFTS.Cinematics.CinematicShot s)
        {
            Shot(c.Id.Replace("cs.act1.", "") + "_" + s.Id);
        }

        // ------------------------------------------------------------------ script

        /// <summary>The opening and Missions 1-3 (South Side Stories v1.0), then a check of the side content they unlock.</summary>
        private IEnumerator Run()
        {
            yield return null; yield return null; // SliceBuilder.Start builds the world and the player first
            _gm = CoreGameManager.Instance;
            Write($"FFTS Act 1 autoplay (opening + Missions 1-3)  {DateTime.Now:yyyy-MM-dd HH:mm:ss}  Unity {Application.unityVersion}");
            if (_gm == null || _gm.Player == null) { Bug("No CoreGameManager or player in the scene. Open Southside_Slice."); yield break; }
            Application.logMessageReceived += OnConsole;
            _gm.Toast += t => { _toasts.Add(t); Write("   toast: " + t); };
            Write($"start: {ClockText()}, tracked {_gm.Session.Missions.TrackedMission}");
            if (_gm.Session.Missions.Status(LegacyHome) != MissionStatus.Locked) Bug("The retired Home Again mission is not locked in a new game.");

            // Mission 1: Home Ain't Home
            yield return WaitScene("cs.act1.m01_opening"); Expect(M1, "come_home");
            ExpectClock(17, 30);
            yield return Talk("npc.grandma", "starving", "ok", "truth", "ok", "marcus", "yes"); Expect(M1, "visit_grandma");
            ExpectFlag("act1.ruth.told_truth");
            yield return Interact("interact.grandma_house.photo"); Expect(M1, "look_photos"); ExpectFlag("clue.photo.first_seen");
            yield return Talk("npc.tate", "new", "ok", "who", "ok"); Expect(M1, "explore"); ExpectFlag("act1.tate.heard_about_dues");
            yield return Go("location.southside.corner_store");
            yield return WaitScene("cs.act1.m01_phone"); Expect(M1, "walk_southside");
            yield return Go(Shop);
            yield return WaitScene("cs.act1.m01_lous"); Expect(M1, "visit_lou");
            yield return Choose("npc.malik", "stand");
            yield return WaitScene("cs.act1.m01_resolve_stand"); Expect(M1, null);
            ExpectFlag("act1.m01.stood_up_to_malik");

            // Mission 2: Old Friends
            yield return WaitScene("cs.act1.m02_reunion"); Expect(M2, "meet_darius");
            ExpectAt("npc.darius", Courts); ExpectAt("npc.nia", Shop);
            yield return Talk("npc.lou", "crews", "ok", "marcus", "unhappy", "ok"); Expect(M2, "talk_lou"); Expect(M2, "learn_neighborhood");
            ExpectFlag("act1.lou.asked_about_marcus");
            yield return Talk("npc.nia", "sorry", "ok", "promise", "ok"); Expect(M2, "meet_nia"); ExpectFlag("act1.nia.promised_jam");
            yield return Go(Courts);
            yield return WaitScene("cs.act1.m02_courts"); Expect(M2, "visit_courts");
            yield return Interact("interact.courts.shoot"); Expect(M2, "shoot");
            yield return WaitScene("cs.act1.m02_goodnight", 60f); Expect(M2, null);
            ExpectClock(20, 0);

            // Mission 3: First Impressions
            yield return Interact("interact.grandma_house.rest"); Expect(M3, "rest");
            yield return WaitScene("cs.act1.m03_morning"); ExpectClock(13, 40);
            yield return Go(Courts);
            yield return WaitScene("cs.act1.m03_jam"); Expect(M3, "go_jam");
            foreach (var npc in new[] { "npc.nia", "npc.lou", "npc.grandma", "npc.tate", "npc.darius" }) ExpectAt(npc, Courts); // staged, no waiting (BUG-027)
            yield return Interact("interact.courts.backpacks"); Expect(M3, "backpacks");
            yield return Interact("interact.courts.game"); Expect(M3, "join_game");
            yield return WaitScene("cs.act1.m03_confrontation");
            yield return Choose("npc.malik", "stand", "fight");
            yield return FightMalik(); Expect(M3, "win_fight");
            yield return WaitScene("cs.act1.m03_post_fight");
            yield return Choose("npc.malik", "offer", "ok"); Expect(M3, "aftermath");
            yield return WaitScene("cs.act1.m03_aftermath");
            yield return Go(Grandma); Expect(M3, "head_home");
            yield return WaitScene("cs.act1.m03_goldie"); Expect(M3, null);
            ExpectFlag("act1.goldie_aware");
            ExpectClock(21, 0);

            // What the opening unlocks
            foreach (var m in new[] { Errand, Recording, SparDay, Porch })
                if (_gm.Session.Missions.Status(m) != MissionStatus.Active) Bug($"{m} should be active after Mission 3; it is {_gm.Session.Missions.Status(m)}.");
                else Write("   ok: " + m + " active");
            yield return Go(Goldies);
            yield return Talk("npc.goldie");
            if (!_toasts.Any(t => t.Contains("I'll send for you"))) Bug("Goldie's after-mission bark didn't show.");

            Summary();
        }

        /// <summary>Waits for a story scene to start on its own, plays it at 4x (a capture per shot), and checks it ended.</summary>
        private IEnumerator WaitScene(string id, float timeout = 15f)
        {
            Step("scene " + id);
            var seen = FFTS.Cinematics.CinematicDirector.SeenFlag(id);
            float real = 0;
            Time.timeScale = 4f;
            while (!IsPlaying(id) && !_gm.Session.Story.Has(seen) && real < timeout) { real += Time.unscaledDeltaTime; yield return null; }
            if (!IsPlaying(id))
            {
                Time.timeScale = 1f;
                if (_gm.Session.Story.Has(seen)) { Write("   (already played)"); yield break; }
                Bug($"Scene {id} did not start within {timeout:0} s (playing: {_gm.Cinematics.Current?.Id ?? "nothing"}; player at {_gm.CurrentLocationId() ?? "?"}; {ClockText()}).");
                yield break;
            }
            float start = Time.unscaledTime;
            while (IsPlaying(id) && Time.unscaledTime - start < 180f) yield return null;
            Time.timeScale = 1f;
            if (IsPlaying(id)) { Bug($"Scene {id} still playing after 180 s real time."); yield break; }
            _scenes++;
            Write($"   played in {Time.unscaledTime - start:0.0} s real time (4x)");
            if (!_gm.Session.Story.Has(seen)) Bug($"Scene {id} ended without being marked seen.");
            yield return Frames(3);
        }

        private bool IsPlaying(string id) => _gm.Cinematics.Current != null && _gm.Cinematics.Current.Id == id;

        /// <summary>The Mission 3 fight: started by the choice; a loss restarts it through the "Run it back" scene.</summary>
        private IEnumerator FightMalik()
        {
            for (int attempt = 1; attempt <= 3; attempt++)
            {
                Step($"fight fighter.malik (attempt {attempt})");
                float wait = 0;
                Time.timeScale = 4f;
                while (!_gm.Fights.InFight && wait < 20f) { wait += Time.unscaledDeltaTime; yield return null; } // the rematch scene plays first
                Time.timeScale = 1f;
                if (!_gm.Fights.InFight) { Bug("The fight with Malik didn't start."); yield break; }
                bool won = false;
                yield return RunFight("npc.malik", "fighter.malik", attempt, w => won = w);
                if (won) yield break;
                Write("   retrying through the rematch scene (the AI playing XOmeezie lost; not a game bug by itself)");
            }
            Bug("Lost to Malik three times with an Expert AI playing XOmeezie: the tutorial fight is too hard.");
        }

        // ------------------------------------------------------------------ steps

        private IEnumerator Go(string locationId)
        {
            Step("go to " + locationId);
            var l = _gm.Layout.Find(locationId);
            if (l == null) { Bug("Location " + locationId + " is not in the layout."); yield break; }
            var center = new Vector3(l.X, 0, l.Z);
            Vector3[] sides = { new Vector3(0, 0, -(l.Depth / 2f + 2f)), new Vector3(0, 0, l.Depth / 2f + 2f), new Vector3(-(l.Width / 2f + 2f), 0, 0), new Vector3(l.Width / 2f + 2f, 0, 0) };
            var spot = sides.Select(o => center + o).FirstOrDefault(IsClear);
            if (spot == default) { spot = center + sides[0]; Write("   note: every side of " + locationId + " is blocked; using the south side"); }
            Teleport(spot, center - spot);
            yield return Frames(6);
        }

        /// <summary>Uses the world marker whose layout interaction reports <paramref name="trigger"/>.</summary>
        /// <summary>
        /// Stands still (game time runs 4x faster) until the NPC's story pin has brought them to the place, the way a player
        /// would wait there. Long waits are reported as WAIT lines: not crashes, but dead time for the player.
        /// </summary>
        private IEnumerator WaitAt(string npcId, string locationId)
        {
            var lw = _gm.Session.LivingWorld;
            if (lw == null || lw.Get(npcId) == null) yield break;
            if (lw.IsAt(npcId, locationId)) { Write($"   {npcId} is already at {locationId}"); yield break; }
            Step($"wait for {npcId} to reach {locationId}");
            float gameSeconds = 0;
            while (!lw.IsAt(npcId, locationId) && gameSeconds < 600f) { Time.timeScale = 4f; gameSeconds += Time.deltaTime; yield return null; }
            Time.timeScale = 1f;
            if (!lw.IsAt(npcId, locationId)) { Bug($"{npcId} never reached {locationId} (waited {gameSeconds:0} s of play time)."); yield break; }
            string line = $"{npcId} took {gameSeconds:0} s of play time to reach {locationId} after the player got there";
            Write("   " + (gameSeconds > 20f ? "WAIT: " : "") + line);
            if (gameSeconds > 20f) _waits.Add(line);
        }

        private IEnumerator Interact(string trigger)
        {
            Step("use the marker for " + trigger);
            var def = _gm.Layout.Locations.SelectMany(l => l.Interactions).FirstOrDefault(i => i.Trigger == trigger);
            if (def == null) { Bug("No interaction in the layout reports " + trigger + "."); yield break; }
            var w = WorldInteractable.All.FirstOrDefault(x => x != null && x.Id == def.Id);
            if (w == null) { Bug("Interaction " + def.Id + " is not in the scene."); yield break; }
            if (w.IsAvailable != null && !w.IsAvailable()) Bug("Interaction " + def.Id + " is hidden (the mission doesn't want its trigger yet).");
            yield return Approach(w, w.transform.position);
            yield return Frames(4);
        }

        private IEnumerator Talk(string npcId, params string[] options)
        {
            Step("talk to " + npcId + (options.Length > 0 ? " [" + string.Join(", ", options) + "]" : ""));
            var w = FindNpc(npcId);
            if (w == null) { Bug(npcId + " is not in the scene (or hidden) at " + ClockText()); yield break; }

            float waited = 0;
            while (w != null && w.IsAvailable != null && !w.IsAvailable() && waited < 20f) { Time.timeScale = 4f; waited += Time.unscaledDeltaTime; yield return null; }
            Time.timeScale = 1f;
            if (w == null || (w.IsAvailable != null && !w.IsAvailable())) { Bug(npcId + " can't be talked to (driving or away) after waiting until " + ClockText()); yield break; }
            if (waited > 0.5f) Write($"   waited {waited:0.0}s real time for {npcId} to stop");

            yield return Approach(w, w.transform.position);
            Write($"   found {npcId} at {_gm.CurrentLocationId() ?? "no location (open street)"}");
            yield return Frames(2);
            var panel = _gm.Dialogue;
            if (!panel.IsOpen)
            {
                if (options.Length > 0 && !_gm.Fights.InFight) Bug(npcId + " didn't open a conversation (expected options " + string.Join(", ", options) + ").");
                yield break;
            }
            yield return PickAll(npcId, options);
        }

        /// <summary>Plays the fight that is already running with an AI on the player's side; reports whether XOmeezie won.</summary>
        private IEnumerator RunFight(string npcId, string fighterId, int attempt, Action<bool> done)
        {
            if (FindNpc(npcId) != null) Bug($"{npcId}'s world body is still out during the fight (two bodies on screen).");
            var sim = _gm.Fights.Sim;
            var brain = new FighterAI(sim.A, AIStyle.Technical, AIDifficulty.Expert, new DeterministicRandom(0x5eed0000UL + (ulong)attempt));
            _gm.Fights.PlayerBrain = brain.Think;
            string winner = null;
            Time.timeScale = 3f;
            float real = 0; bool shot = false;
            while (_gm.Fights.InFight && real < 240f)
            {
                real += Time.unscaledDeltaTime;
                var live = _gm.Fights.Sim;
                if (live != null && live.IsOver && live.Result != null) winner = live.Result.WinnerId;
                if (!shot && real > 1.5f) { Shot("fight_" + fighterId.Replace("fighter.", "")); shot = true; }
                yield return null;
            }
            Time.timeScale = 1f;
            if (_gm.Fights.InFight) { Bug($"Fight with {fighterId} still running after 240 s real time."); done(false); yield break; }
            yield return Frames(3);
            bool won = winner == FightDirector.PlayerFighterId;
            Write($"   result: {(won ? "won" : "lost")} in {real:0}s real time");
            done(won);
        }

        /// <summary>Picks options in a conversation a scene opened (no talking needed).</summary>
        private IEnumerator Choose(string npcId, params string[] options)
        {
            Step("choose [" + string.Join(", ", options) + "] with " + npcId);
            float t = 0;
            while (!_gm.Dialogue.IsOpen && t < 3f) { t += Time.unscaledDeltaTime; yield return null; }
            if (!_gm.Dialogue.IsOpen) { Bug($"No conversation with {npcId} opened after the scene."); yield break; }
            yield return PickAll(npcId, options);
        }

        private IEnumerator PickAll(string npcId, string[] options)
        {
            var panel = _gm.Dialogue;
            foreach (var opt in options)
            {
                if (!panel.IsOpen) { Bug("Conversation with " + npcId + " closed before option '" + opt + "'."); yield break; }
                var r = panel.Runner;
                Write($"   {r.Current.Speaker ?? npcId}: {r.CurrentLine}");
                var offered = r.AvailableOptions().Select(o => o.Id).ToList();
                if (!panel.Pick(opt)) { Bug($"Option '{opt}' not offered by {npcId} at {ClockText()}. Offered: {string.Join(", ", offered)}"); CloseDialogue(); yield break; }
                Write("   > " + opt);
                yield return Frames(2);
            }
            if (panel.IsOpen && !_gm.Fights.InFight) { Bug("Conversation with " + npcId + " is still open after the scripted options; line: " + panel.Runner.CurrentLine); CloseDialogue(); }
        }

        // ------------------------------------------------------------------ helpers

        private IEnumerator Approach(WorldInteractable w, Vector3 target)
        {
            target.y = 0;
            foreach (float dist in new[] { 1.6f, 1.0f })
            {
                Vector3 from = _gm.Player.position; from.y = 0;
                var dirs = new List<Vector3>();
                if ((from - target).sqrMagnitude > 0.01f) dirs.Add((from - target).normalized);
                for (int i = 0; i < 8; i++) dirs.Add(Quaternion.Euler(0, i * 45f, 0) * Vector3.back);
                var spot = dirs.Select(d => target + d * dist).FirstOrDefault(IsClear);
                if (spot == default) spot = target + dirs[0] * dist;
                Teleport(spot, target - spot);
                yield return Frames(3);
                var im = _gm.Player.GetComponent<InteractionManager>();
                if (im != null && im.Current == w) { w.OnInteract?.Invoke(); yield break; }
                if (dist < 1.5f)
                {
                    Bug($"Pressing Interact next to {w.Id} would pick {(im != null && im.Current != null ? im.Current.Id : "nothing")} instead. Nearby: {Nearby()}");
                    w.OnInteract?.Invoke(); // carry on so later steps still get tested
                }
            }
        }

        private string Nearby()
        {
            var p = _gm.Player.position; var f = _gm.Player.forward; f.y = 0; f.Normalize();
            var parts = new List<string>();
            foreach (var x in WorldInteractable.All)
            {
                if (x == null) continue;
                var to = x.transform.position - p; to.y = 0;
                if (to.magnitude > 4f) continue;
                float dot = to.magnitude < 0.25f ? 1f : Vector3.Dot(f, to.normalized);
                parts.Add($"{x.Id} d={to.magnitude:0.0} dot={dot:0.00} on={(x.Candidate.Enabled ? 1 : 0)}");
            }
            return parts.Count == 0 ? "none within 4 m" : string.Join("; ", parts);
        }

        private WorldInteractable FindNpc(string npcId)
        {
            foreach (var a in FindObjectsByType<NpcAgent>(FindObjectsSortMode.None))
                if (a.NpcId == npcId && a.gameObject.activeInHierarchy) return a.GetComponent<WorldInteractable>();
            foreach (var p in FindObjectsByType<NpcPresence>(FindObjectsSortMode.None))
                if (p.Placement != null && p.Placement.NpcId == npcId && p.gameObject.activeInHierarchy) return p.GetComponent<WorldInteractable>();
            return null;
        }

        private bool IsClear(Vector3 feet)
        {
            var hits = Physics.OverlapCapsule(feet + Vector3.up * 0.5f, feet + Vector3.up * 1.6f, 0.45f);
            return hits.All(h => h.transform == _gm.Player || h.transform.IsChildOf(_gm.Player) || h.GetComponent<NpcPresence>() != null);
        }

        private void Teleport(Vector3 feet, Vector3 face)
        {
            var p = _gm.Player;
            var cc = p.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;
            face.y = 0;
            p.SetPositionAndRotation(feet + Vector3.up * 1.05f, face.sqrMagnitude > 0.001f ? Quaternion.LookRotation(face) : p.rotation);
            if (cc != null) cc.enabled = true;
        }

        private void CloseDialogue()
        {
            // Walk-away so the run can continue; the dialogue panel closes itself on an ending option.
            var r = _gm.Dialogue.Runner;
            if (r == null) return;
            var leave = r.AvailableOptions().FirstOrDefault(o => o.Next == null);
            if (leave != null) _gm.Dialogue.Pick(leave.Id);
        }

        private static IEnumerator Frames(int n) { for (int i = 0; i < n; i++) yield return null; }

        private void Expect(string missionId, string objectiveId)
        {
            var p = _gm.Session.Missions.Progress(missionId);
            var status = _gm.Session.Missions.Status(missionId);
            bool ok = objectiveId == null
                ? status == MissionStatus.Completed
                : status == MissionStatus.Completed || (p != null && p.CompletedObjectives.Contains(objectiveId));
            string what = objectiveId == null ? missionId + " completed" : missionId + "/" + objectiveId;
            if (ok) Write("   ok: " + what);
            else Bug($"Expected {what}; mission is {status}, done: [{(p != null ? string.Join(", ", p.CompletedObjectives) : "")}]");
        }

        private void ExpectAt(string npcId, string locationId)
        {
            var lw = _gm.Session.LivingWorld;
            if (lw == null) return;
            if (lw.IsAt(npcId, locationId)) Write($"   ok: {npcId} at {locationId}");
            else Bug($"Expected {npcId} at {locationId} right after the scene; they are {(lw.Get(npcId)?.LocationId ?? "travelling")} (players would wait: BUG-027).");
        }

        private void ExpectClock(int hour, int minute)
        {
            var c = _gm.Session.Clock;
            if (c.Hour * 60 + c.Minute >= hour * 60 + minute) Write($"   ok: clock {c.Hour:00}:{c.Minute:00} (scene time {hour:00}:{minute:00})");
            else Bug($"Expected the story clock at {hour:00}:{minute:00} or later; it reads {c.Hour:00}:{c.Minute:00}.");
        }

        private void ExpectFlag(string flag)
        {
            if (_gm.Session.Story.Has(flag)) Write("   ok: flag " + flag);
            else Bug("Expected story flag " + flag);
        }

        private void Summary()
        {
            Write("");
            Write("== summary");
            foreach (var m in ChapterMissions) Write($"   {m}: {_gm.Session.Missions.Status(m)}");
            Write($"   chapter now {_gm.Session.Story.Chapter}; clock day {_gm.Session.Clock.Day} {_gm.Session.Clock.Hour:00}:{_gm.Session.Clock.Minute:00}");
            Write($"   contacts: {string.Join(", ", _gm.Session.Player.Contacts)}");
            Write($"   steps {_steps}, scenes {_scenes}, toasts {_toasts.Count}, console warnings {_warnings}, screenshots {_shots}");
            foreach (var w in _waits) Write("   WAIT: " + w);
            Write(_bugs == 0 ? "RESULT: PASS, no bugs found" : $"RESULT: {_bugs} BUG(S) found, see BUG lines above");
            Shot("end");
            Debug.Log($"[FFTS] Autoplay finished: {(_bugs == 0 ? "no bugs" : _bugs + " bug(s)")}. Report: Logs/ffts_autoplay.txt");
        }

        private string ClockText() => $"day {_gm.Session.Clock.Day} {_gm.Session.Clock.Hour:00}:{_gm.Session.Clock.Minute:00}";

        private void Step(string text) { _steps++; Write($"-- {_steps:00} {text}  ({ClockText()})"); }

        private void Bug(string text) { _bugs++; Write("   BUG: " + text); }

        private void Shot(string name)
        {
            if (Capture == null) return;
            _shots++;
            try { Capture(Path.Combine(_shotDir, $"{_shots:00}_{name}.png")); }
            catch (Exception ex) { Write("   note: screenshot failed: " + ex.Message); }
        }

        private void OnConsole(string message, string stack, LogType type)
        {
            if (message.StartsWith("[FFTS]")) return;
            if (type == LogType.Warning) { _warnings++; return; }
            if (type == LogType.Log) return;
            Bug($"Console {type}: {message}\n      {stack.Trim().Replace("\n", "\n      ")}");
        }

        private void Write(string line)
        {
            try { File.AppendAllText(_logPath, line + "\n"); } catch (IOException) { }
        }
    }
}
#endif
