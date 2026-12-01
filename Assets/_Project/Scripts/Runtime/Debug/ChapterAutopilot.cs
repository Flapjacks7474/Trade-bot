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
    /// Plays Chapter 1 through the live scene the way a player would: goes to places, faces the person or marker,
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

        public const string Ch1Home = "mission.ch1.home_again", Ch1Stories = "mission.ch1.southside_stories",
            Ch1Friends = "mission.ch1.old_friends", Ch1Recording = "mission.ch1.first_recording",
            Ch1Prove = "mission.ch1.prove_yourself", Ch1Invitation = "mission.ch1.the_invitation",
            Ch1Porch = "mission.ch1.porch_lights", Errand = "mission.side.grandmas_errand";

        private static readonly string[] ChapterMissions = { Ch1Home, Ch1Stories, Ch1Friends, Ch1Recording, Ch1Prove, Ch1Invitation, Ch1Porch, Errand };

        private CoreGameManager _gm;
        private string _logPath, _shotDir;
        private int _bugs, _steps, _shots, _warnings;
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
            StartCoroutine(Run());
        }

        private void OnDestroy()
        {
            Application.logMessageReceived -= OnConsole;
            Time.timeScale = 1f;
        }

        // ------------------------------------------------------------------ script

        private IEnumerator Run()
        {
            yield return null; yield return null; // SliceBuilder.Start builds the world and the player first
            _gm = CoreGameManager.Instance;
            Write($"FFTS Chapter 1 autoplay  {DateTime.Now:yyyy-MM-dd HH:mm:ss}  Unity {Application.unityVersion}");
            if (_gm == null || _gm.Player == null) { Bug("No CoreGameManager or player in the scene. Open Southside_Slice."); yield break; }
            Application.logMessageReceived += OnConsole;
            _gm.Toast += t => { _toasts.Add(t); Write("   toast: " + t); };
            Write($"start: day {_gm.Session.Clock.Day} {_gm.Session.Clock.Hour:00}:{_gm.Session.Clock.Minute:00}, tracked {_gm.Session.Missions.TrackedMission}");
            Shot("start");

            // Mission 1 — Home Again
            yield return Go("location.southside.grandma_house"); Expect(Ch1Home, "arrive_home");
            yield return Interact("interact.grandma_house.photo"); Expect(Ch1Home, "look_photo");
            yield return Talk("npc.grandma", "respect", "photo", "ok"); Expect(Ch1Home, null);
            Shot("home_again_done");

            // Porch Lights (opens after Home Again)
            yield return Go("location.southside.tate_house"); Expect(Ch1Porch, "go_porch");
            yield return WaitAt("npc.junior", "location.southside.tate_house");
            yield return Talk("npc.junior", "respect", "refuse"); Expect(Ch1Porch, "confront_junior");
            yield return Fight("npc.junior", "fighter.junior"); Expect(Ch1Porch, "win_junior");
            yield return WaitAt("npc.blade", "location.southside.tate_house");
            yield return Talk("npc.blade", "who", "xavier", "ok"); Expect(Ch1Porch, null);
            ExpectFlag("ch1.blade_met");

            // Grandma's Errand (side)
            yield return Interact("interact.corner_store.prescription"); Expect(Errand, "pickup");

            // Mission 2 — Southside Stories
            yield return Go("location.southside.barbershop");
            yield return WaitAt("npc.lou", "location.southside.barbershop");
            yield return Talk("npc.lou", "ask", "more", "sharp"); Expect(Ch1Stories, "barbershop");
            yield return Go("location.southside.corner_store"); Expect(Ch1Stories, "corner_store");
            yield return Go("location.southside.tone_studio"); Expect(Ch1Stories, null);

            yield return Interact("interact.grandma_house.deliver"); Expect(Errand, null);

            // Mission 3 — Old Friends
            yield return Go("location.southside.basketball_courts");
            yield return WaitAt("npc.dre", "location.southside.basketball_courts");
            yield return Talk("npc.dre", "challenge", "go"); Expect(Ch1Friends, "meet_dre");
            yield return Go("location.southside.community_gym"); Expect(Ch1Friends, "go_gym");
            yield return WaitAt("npc.dre", "location.southside.community_gym");
            yield return Fight("npc.dre", "fighter.dre"); Expect(Ch1Friends, null);

            // Mission 4 — First Recording (fight branch)
            yield return Go("location.southside.tone_studio"); Expect(Ch1Recording, "go_studio");
            yield return WaitAt("npc.rell", "location.southside.tone_studio");
            yield return Talk("npc.rell", "fight"); Expect(Ch1Recording, "handle_rell");
            yield return Fight("npc.rell", "fighter.rell"); Expect(Ch1Recording, "win_rell");
            yield return WaitAt("npc.tone", "location.southside.tone_studio");
            yield return Talk("npc.tone", "record", "thanks"); Expect(Ch1Recording, null);

            // Mission 5 — Prove Yourself
            yield return Go("location.southside.underground_venue"); Expect(Ch1Prove, "go_venue");
            yield return WaitAt("npc.big_reece", "location.southside.underground_venue");
            yield return Talk("npc.big_reece", "yes"); Expect(Ch1Prove, "meet_reece");
            yield return WaitAt("npc.brick", "location.southside.underground_venue");
            yield return Fight("npc.brick", "fighter.brick"); Expect(Ch1Prove, null);

            // Mission 6 — The Invitation
            yield return Go("location.southside.corner_store");
            yield return WaitAt("npc.nia", "location.southside.corner_store");
            yield return Talk("npc.nia", "negotiate", "yes"); Expect(Ch1Invitation, "meet_nia");
            yield return Go("location.southside.grandma_house");
            yield return WaitAt("npc.grandma", "location.southside.grandma_house");
            yield return Talk("npc.grandma", "tell", "promise"); Expect(Ch1Invitation, null);

            Summary();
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
            if (panel.IsOpen) { Bug("Conversation with " + npcId + " is still open after the scripted options; line: " + panel.Runner.CurrentLine); CloseDialogue(); }
        }

        /// <summary>Fights <paramref name="fighterId"/>. If a dialogue option already started the fight, it is used; otherwise talks to the NPC to start it.</summary>
        private IEnumerator Fight(string npcId, string fighterId)
        {
            for (int attempt = 1; attempt <= 3; attempt++)
            {
                if (!_gm.Fights.InFight) yield return Talk(npcId);
                Step($"fight {fighterId} (attempt {attempt})");
                float t = 0;
                while (!_gm.Fights.InFight && t < 2f) { t += Time.unscaledDeltaTime; yield return null; }
                if (!_gm.Fights.InFight) { Bug($"No fight with {fighterId} started after talking to {npcId}."); yield break; }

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
                if (_gm.Fights.InFight) { Bug($"Fight with {fighterId} still running after 240 s real time."); yield break; }
                yield return Frames(3);
                bool won = winner == FightDirector.PlayerFighterId;
                Write($"   result: {(won ? "won" : "lost")} in {real:0}s real time");
                if (won) yield break;
                Write("   retrying (the AI playing XOmeezie lost; not a game bug by itself)");
            }
            Bug($"Lost to {fighterId} three times with an Expert AI playing XOmeezie. Check the difficulty curve.");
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
            Write($"   steps {_steps}, toasts {_toasts.Count}, console warnings {_warnings}, screenshots {_shots}");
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
