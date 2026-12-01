using System;
using System.Collections.Generic;
using FFTS.Core;
using FFTS.Missions;
using FFTS.Session;
using FFTS.World;
using Newtonsoft.Json;

namespace FFTS.Cinematics
{
    /// <summary>
    /// Data-driven story scenes (TD-025). A cinematic is a list of shots; each shot has a camera move, actor blocking and
    /// subtitled lines. The simulation owns what plays and when (<see cref="CinematicDirector"/>) and what a scene changes
    /// (time, flags, rewards, where NPCs are left); the Unity player only presents it. All positions are metres relative
    /// to an origin: a location's centre, or "player" (where the player stood when the scene started).
    /// </summary>
    public enum CinematicRepeat { Once, PerAttempt }

    /// <summary>When a cinematic plays. All conditions must hold.</summary>
    public sealed class CinematicTrigger
    {
        public string MissionActive;
        public List<string> ObjectivesDone = new List<string>();     // "missionId/objectiveId"
        public List<string> ObjectivesNotDone = new List<string>();
        public string Branch;                                         // "missionId:branchId" chosen
        public List<string> RequireFlags = new List<string>();
        public List<string> ForbidFlags = new List<string>();
        public List<string> AtLocations = new List<string>();        // player inside one of these; empty = anywhere
        public float FreeSeconds;    // presentation pacing: seconds of free play after the previous scene before this one may start
    }

    public sealed class CinematicActor
    {
        public string Id;            // used by actions and lines, e.g. "lou"
        public string Character;     // "player", an NPC id (their world body hides while the scene plays), or null for an extra
        public string Name;          // subtitle name; defaults to the NPC's display name
        public string Color = "#9a9a9a";
        public string Kind = "person"; // person, child, car, prop
        public float[] Size;         // car/prop box size [w, h, d]
    }

    public sealed class CinematicCamera
    {
        public float[] From;         // [x, y, z]
        public float[] To;           // optional end position (dolly/crane), eased over the shot
        public float[] LookAt;       // [x, y, z]
        public float[] LookAtEnd;    // optional end target (pan/tilt)
        public string LookAtActor;   // look at this actor's head instead of LookAt (tracks movement)
        public float Fov = 45f;
        public float FovEnd;         // 0 = same as Fov
        public bool Blend;           // ease in from the previous shot's camera instead of cutting
        public bool Handheld;        // slight drift
    }

    public sealed class CinematicAction
    {
        public float At;             // seconds into the shot
        public string Actor;
        public string Do;            // see CinematicVocabulary.Actions
        public float[] To;           // [x, z] for place / walk / run
        public float[] Face;         // [x, z] point to face
        public string FaceActor;     // or face another actor
        public string Gesture;       // see CinematicVocabulary.Gestures
        public float Time;           // walk/run duration override, gesture length; 0 = default
    }

    public sealed class CinematicLine
    {
        public string Speaker;       // actor id
        public string Text;
        public string Direction;     // parenthetical, e.g. "not looking up"
        public string Expression;    // facial direction for the animation phase (capsules can't show it)
        public string Vo;            // voice-over id for casting, e.g. vo.act1.m01.ruth.001
        public float Duration;       // 0 = from the text length
        public List<string> RequireFlags = new List<string>(); // line variants: shown only when these flags are set
        public List<string> ForbidFlags = new List<string>();
    }

    public sealed class CinematicShot
    {
        public string Id;            // scene/shot number from the mission document, e.g. "1.5d"
        public string Origin;        // overrides the cinematic's origin for this shot
        public float Duration;       // minimum seconds; stretched to fit the lines
        public float LinesAt;        // seconds before the first line (let the blocking land first)
        public CinematicCamera Camera = new CinematicCamera();
        public bool FadeIn;          // from black over the first 0.8 s
        public bool FadeOut;         // to black over the last 0.8 s
        public bool Black;           // the whole shot is black (title cards)
        public string Title;         // title card text
        public string Insert;        // close-up insert shown as a card (a phone screen, a plaque)
        public string Music;         // cue id; "silence" stops music
        public List<string> Sounds = new List<string>();
        public List<CinematicAction> Actions = new List<CinematicAction>();
        public List<CinematicLine> Lines = new List<CinematicLine>();
        public string Note;          // direction for the art/animation phase
    }

    /// <summary>What happens the moment the scene ends.</summary>
    public sealed class CinematicThen
    {
        public string Dialogue;      // open this dialogue
        public string DialogueNpc;   // with this NPC (held still, named on the panel)
        public string Fight;         // or start a fight with this fighter
        public VenueType Venue = VenueType.Street;
    }

    /// <summary>Where a scene leaves a real NPC (scripted placement, TD-024).</summary>
    public sealed class CinematicStage
    {
        public string Npc;
        public string Location;
        public float[] At;           // [x, z] relative to the location centre; null = their usual spot there
    }

    public sealed class CinematicDefinition
    {
        public string Id;
        public string Title;
        public string Mission;       // the mission this scene belongs to (documentation, PerAttempt counting)
        public string Scene;         // scene numbers in the mission document
        public string Origin;        // location id or "player"
        public CinematicTrigger Trigger = new CinematicTrigger();
        public CinematicRepeat Repeat = CinematicRepeat.Once;
        public int MinAttempt = 1;   // PerAttempt: first mission attempt it plays on
        public bool Skippable = true;
        public bool Letterbox = true;
        public int[] TimeAtLeast;    // [hour, minute]: story time jumps forward to this when the scene starts
        public List<CinematicActor> Actors = new List<CinematicActor>();
        public List<CinematicShot> Shots = new List<CinematicShot>();
        public CinematicThen Then;
        public List<CinematicStage> Stage = new List<CinematicStage>();
        public List<RewardDefinition> Effects = new List<RewardDefinition>();
        public string Toast;         // shown when it ends ("Missed call: Marcus")
        public string PlayerHolds;   // hand prop the player keeps afterwards ("cooler"); "" drops it; null leaves it

        public CinematicActor Actor(string id) => Actors.Find(a => a.Id == id);
    }

    public sealed class CinematicFile { public List<CinematicDefinition> Cinematics = new List<CinematicDefinition>(); }

    public static class CinematicVocabulary
    {
        public const string PlayerOrigin = "player";
        public static readonly HashSet<string> Actions = new HashSet<string> { "place", "walk", "run", "face", "sit", "stand", "gesture", "hide", "show", "carry", "drop" };
        public static readonly HashSet<string> Kinds = new HashSet<string> { "person", "child", "car", "prop" };

        /// <summary>Procedural gestures the graybox player can stage. The art phase replaces each with a real clip.</summary>
        public static readonly HashSet<string> Gestures = new HashSet<string>
        {
            "nod", "shake_head", "laugh", "shrug", "lean", "point", "wave", "wave_arms", "hug", "hug_lift", "dap", "shove",
            "stagger", "fall", "get_up", "lie", "hands_up", "palms_out", "cross_arms", "phone", "decline_call", "look_around",
            "look_away", "freeze", "cut_hair", "set_down", "hand_over", "hand_out", "take_ball", "shoot", "dribble",
            "spin_ball", "stretch", "lift", "polish", "crouch", "stand_stiff", "sweep", "salute", "whisper", "fan",
            "phone_up", "snap_beans", "shoulder_bag", "towel", "jump", "pass", "catch"
        };
    }

    public static class CinematicTiming
    {
        public const float LineGap = 0.25f;

        /// <summary>Reading time for a subtitle: about 15 characters a second, never under 1.8 s.</summary>
        public static float LineSeconds(CinematicLine l)
        {
            if (l.Duration > 0) return l.Duration;
            int chars = (l.Text?.Length ?? 0) + (l.Direction?.Length ?? 0) / 3;
            return Math.Max(1.8f, 0.9f + chars * 0.065f);
        }

        /// <summary>Shot length: its Duration, stretched so every line that will show fits.</summary>
        public static float ShotSeconds(CinematicShot s, Func<CinematicLine, bool> shows = null)
        {
            float lines = s.LinesAt;
            foreach (var l in s.Lines) if (shows == null || shows(l)) lines += LineSeconds(l) + LineGap;
            float actions = 0;
            foreach (var a in s.Actions) actions = Math.Max(actions, a.At + 0.2f);
            return Math.Max(Math.Max(s.Duration, lines + 0.4f), actions);
        }
    }

    public static class CinematicLoader
    {
        public static List<CinematicDefinition> Parse(string json, ValidationReport report)
        {
            CinematicFile file;
            try { file = JsonConvert.DeserializeObject<CinematicFile>(json); }
            catch (JsonException e) { report.Error("Cinematics: bad JSON: " + e.Message); return new List<CinematicDefinition>(); }
            var list = file?.Cinematics ?? new List<CinematicDefinition>();
            foreach (var c in list) ValidateShape(c, report);
            return list;
        }

        private static bool Vec(float[] v, int n) => v != null && v.Length == n;

        /// <summary>Checks a cinematic on its own (references to missions, NPCs and places are checked in CrossCheck).</summary>
        public static void ValidateShape(CinematicDefinition c, ValidationReport report)
        {
            string id = c.Id ?? "(no id)";
            if (!Ids.IsValid(c.Id)) report.Error($"Cinematic {id}: invalid id.");
            if (c.Shots.Count == 0) report.Error($"Cinematic {id}: no shots.");
            if (c.TimeAtLeast != null && (c.TimeAtLeast.Length != 2 || c.TimeAtLeast[0] < 0 || c.TimeAtLeast[0] > 23 || c.TimeAtLeast[1] < 0 || c.TimeAtLeast[1] > 59))
                report.Error($"Cinematic {id}: TimeAtLeast must be [hour, minute].");
            if (c.Repeat == CinematicRepeat.PerAttempt && c.Mission == null) report.Error($"Cinematic {id}: PerAttempt needs a Mission.");

            var actors = new HashSet<string>();
            int players = 0;
            foreach (var a in c.Actors)
            {
                if (string.IsNullOrEmpty(a.Id) || !actors.Add(a.Id)) report.Error($"Cinematic {id}: missing or duplicate actor id '{a.Id}'.");
                if (a.Character == CinematicVocabulary.PlayerOrigin) players++;
                else if (a.Character != null && !Ids.IsValid(a.Character)) report.Error($"Cinematic {id}/{a.Id}: invalid character '{a.Character}'.");
                if (!CinematicVocabulary.Kinds.Contains(a.Kind ?? "")) report.Error($"Cinematic {id}/{a.Id}: unknown kind '{a.Kind}'.");
                if ((a.Kind == "prop" || a.Kind == "car") && a.Size != null && a.Size.Length != 3) report.Error($"Cinematic {id}/{a.Id}: Size must be [w, h, d].");
            }
            if (players > 1) report.Error($"Cinematic {id}: more than one player actor.");

            var placed = new HashSet<string>();
            foreach (var a in c.Actors) if (a.Character == CinematicVocabulary.PlayerOrigin) placed.Add(a.Id); // starts where the player is
            var shotIds = new HashSet<string>();
            foreach (var s in c.Shots)
            {
                string sid = $"{id}/{s.Id}";
                if (string.IsNullOrEmpty(s.Id) || !shotIds.Add(s.Id)) report.Error($"Cinematic {id}: missing or duplicate shot id '{s.Id}'.");
                if (s.Duration < 0 || s.LinesAt < 0) report.Error($"{sid}: negative duration.");
                var cam = s.Camera;
                if (cam == null || !Vec(cam.From, 3)) report.Error($"{sid}: camera needs From [x, y, z].");
                else
                {
                    if (cam.To != null && !Vec(cam.To, 3)) report.Error($"{sid}: camera To must be [x, y, z].");
                    if (cam.LookAtActor == null && !Vec(cam.LookAt, 3)) report.Error($"{sid}: camera needs LookAt [x, y, z] or LookAtActor.");
                    if (cam.LookAtEnd != null && !Vec(cam.LookAtEnd, 3)) report.Error($"{sid}: camera LookAtEnd must be [x, y, z].");
                    if (cam.LookAtActor != null && !actors.Contains(cam.LookAtActor)) report.Error($"{sid}: camera looks at unknown actor {cam.LookAtActor}.");
                    if (cam.Fov < 10 || cam.Fov > 100 || (cam.FovEnd != 0 && (cam.FovEnd < 10 || cam.FovEnd > 100))) report.Error($"{sid}: field of view out of range.");
                }
                foreach (var a in s.Actions)
                {
                    string aid = $"{sid} {a.Do} {a.Actor}";
                    if (!actors.Contains(a.Actor ?? "")) { report.Error($"{aid}: unknown actor."); continue; }
                    if (!CinematicVocabulary.Actions.Contains(a.Do ?? "")) { report.Error($"{aid}: unknown action."); continue; }
                    if (a.At < 0) report.Error($"{aid}: negative start time.");
                    switch (a.Do)
                    {
                        case "place": if (!Vec(a.To, 2)) report.Error($"{aid}: needs To [x, z]."); placed.Add(a.Actor); break;
                        case "walk": case "run":
                            if (!Vec(a.To, 2)) report.Error($"{aid}: needs To [x, z].");
                            if (!placed.Contains(a.Actor)) report.Error($"{aid}: actor moves before being placed.");
                            break;
                        case "face": if (!Vec(a.Face, 2) && (a.FaceActor == null || !actors.Contains(a.FaceActor))) report.Error($"{aid}: needs Face [x, z] or a known FaceActor."); break;
                        case "gesture": if (!CinematicVocabulary.Gestures.Contains(a.Gesture ?? "")) report.Error($"{aid}: unknown gesture '{a.Gesture}'."); break;
                        case "carry": if (a.FaceActor == null || !actors.Contains(a.FaceActor)) report.Error($"{aid}: carry needs the carried actor in FaceActor."); break;
                    }
                    if (a.Face != null && !Vec(a.Face, 2)) report.Error($"{aid}: Face must be [x, z].");
                    if (a.Do != "place" && a.Do != "hide" && a.Do != "show" && !placed.Contains(a.Actor)) report.Error($"{aid}: actor is used before being placed.");
                }
                foreach (var l in s.Lines)
                {
                    if (!actors.Contains(l.Speaker ?? "")) report.Error($"{sid}: line by unknown speaker '{l.Speaker}'.");
                    if (string.IsNullOrWhiteSpace(l.Text)) report.Error($"{sid}: empty line.");
                }
                if (s.Black && s.Title == null && s.Lines.Count == 0) report.Error($"{sid}: black shot with nothing on it.");
            }
            if (c.Then != null)
            {
                int n = (c.Then.Dialogue != null ? 1 : 0) + (c.Then.Fight != null ? 1 : 0);
                if (n != 1) report.Error($"Cinematic {id}: Then must name exactly one dialogue or fight.");
            }
            foreach (var st in c.Stage)
                if (st.At != null && !Vec(st.At, 2)) report.Error($"Cinematic {id}: stage {st.Npc} At must be [x, z].");
        }

        /// <summary>References to the rest of the content: missions, objectives, places, NPCs, dialogues and fighters.</summary>
        public static void CrossCheck(GameContent content, DistrictLayout layout, ICollection<string> knownNpcs, ValidationReport report)
        {
            var ids = new HashSet<string>();
            foreach (var c in content.Cinematics)
            {
                string id = c.Id;
                if (!ids.Add(id)) report.Error($"Cinematic {id}: duplicate id.");
                if (c.Mission != null && !content.Missions.Exists(m => m.Id == c.Mission)) report.Error($"Cinematic {id}: unknown mission {c.Mission}.");
                var t = c.Trigger;
                if (t.MissionActive != null && !content.Missions.Exists(m => m.Id == t.MissionActive)) report.Error($"Cinematic {id}: trigger on unknown mission {t.MissionActive}.");
                foreach (var o in t.ObjectivesDone) NpcConversationRules.CheckObjectiveRef(o, content, report);
                foreach (var o in t.ObjectivesNotDone) NpcConversationRules.CheckObjectiveRef(o, content, report);
                if (t.Branch != null)
                {
                    var parts = t.Branch.Split(':');
                    var m = content.Missions.Find(x => x.Id == parts[0]);
                    if (m == null || parts.Length != 2 || !m.Branches.Exists(b => b.Id == parts[1])) report.Error($"Cinematic {id}: unknown branch {t.Branch}.");
                }
                if (layout != null)
                {
                    foreach (var l in t.AtLocations) if (layout.Find(l) == null) report.Error($"Cinematic {id}: unknown location {l}.");
                    CheckOrigin(c.Origin, $"Cinematic {id}", layout, report, required: true);
                    foreach (var s in c.Shots) CheckOrigin(s.Origin, $"Cinematic {id}/{s.Id}", layout, report, required: false);
                    foreach (var st in c.Stage) if (layout.Find(st.Location) == null) report.Error($"Cinematic {id}: stage location {st.Location} unknown.");
                }
                foreach (var a in c.Actors)
                    if (a.Character != null && a.Character != CinematicVocabulary.PlayerOrigin && knownNpcs != null && !knownNpcs.Contains(a.Character))
                        report.Error($"Cinematic {id}/{a.Id}: unknown NPC {a.Character}.");
                foreach (var st in c.Stage)
                    if (knownNpcs != null && !knownNpcs.Contains(st.Npc)) report.Error($"Cinematic {id}: stage for unknown NPC {st.Npc}.");
                if (c.Then?.Dialogue != null && !content.Dialogues.ContainsKey(c.Then.Dialogue)) report.Error($"Cinematic {id}: unknown dialogue {c.Then.Dialogue}.");
                if (c.Then?.Fight != null && content.Combat?.GetFighter(c.Then.Fight) == null) report.Error($"Cinematic {id}: unknown fighter {c.Then.Fight}.");
                foreach (var e in c.Effects)
                    if (e.Type != RewardType.Money && e.Type != RewardType.Reputation && !Ids.IsValid(e.Target)) report.Error($"Cinematic {id}: effect has invalid target '{e.Target}'.");
            }
        }

        private static void CheckOrigin(string origin, string where, DistrictLayout layout, ValidationReport report, bool required)
        {
            if (origin == null) { if (required) report.Error($"{where}: needs an Origin (a location id or \"player\")."); return; }
            if (origin != CinematicVocabulary.PlayerOrigin && layout.Find(origin) == null) report.Error($"{where}: unknown origin {origin}.");
        }
    }

    /// <summary>
    /// Decides which cinematic plays next and applies what a cinematic changes. Engine-free so it is unit-tested; the
    /// Unity player asks <see cref="Next"/> whenever the player is free, calls <see cref="Begin"/>, presents the shots and
    /// calls <see cref="Finish"/> (also when the player skips).
    /// </summary>
    public sealed class CinematicDirector
    {
        private readonly GameSession _s;
        public CinematicDirector(GameSession session) { _s = session; }

        public IReadOnlyList<CinematicDefinition> All => _s.Content.Cinematics;
        public CinematicDefinition Find(string id) => _s.Content.Cinematics.Find(c => c.Id == id);

        public static string SeenFlag(string id) => "cutscene." + id + ".seen";
        public static string DoneTrigger(string id) => "cutscene." + id + ".done";

        public CinematicDefinition Next(ICollection<string> playerLocations)
        {
            foreach (var c in _s.Content.Cinematics) if (IsEligible(c, playerLocations)) return c;
            return null;
        }

        public bool IsEligible(CinematicDefinition c, ICollection<string> playerLocations)
        {
            var t = c.Trigger;
            if (t.MissionActive != null && _s.Missions.Status(t.MissionActive) != MissionStatus.Active) return false;
            foreach (var o in t.ObjectivesDone) if (!NpcConversationRules.ObjectiveDone(_s, o)) return false;
            foreach (var o in t.ObjectivesNotDone) if (NpcConversationRules.ObjectiveDone(_s, o)) return false;
            if (t.Branch != null)
            {
                int i = t.Branch.IndexOf(':');
                if (i < 0 || _s.Missions.Progress(t.Branch.Substring(0, i))?.ChosenBranch != t.Branch.Substring(i + 1)) return false;
            }
            foreach (var f in t.RequireFlags) if (!_s.Story.Has(f)) return false;
            foreach (var f in t.ForbidFlags) if (_s.Story.Has(f)) return false;

            if (c.Repeat == CinematicRepeat.Once) { if (_s.Story.Has(SeenFlag(c.Id))) return false; }
            else
            {
                var p = _s.Missions.Progress(c.Mission);
                if (p == null || p.Attempts < c.MinAttempt || _s.Story.Get(SeenFlag(c.Id)) >= p.Attempts) return false;
            }

            if (t.AtLocations.Count > 0)
            {
                bool inside = false;
                if (playerLocations != null) foreach (var l in t.AtLocations) if (playerLocations.Contains(l)) { inside = true; break; }
                if (!inside) return false;
            }
            return true;
        }

        /// <summary>True when this line plays given the current flags (line variants).</summary>
        public bool Shows(CinematicLine l)
        {
            foreach (var f in l.RequireFlags) if (!_s.Story.Has(f)) return false;
            foreach (var f in l.ForbidFlags) if (_s.Story.Has(f)) return false;
            return true;
        }

        /// <summary>Called when the scene starts: the story time jump.</summary>
        public void Begin(CinematicDefinition c)
        {
            if (c.TimeAtLeast != null) _s.Clock.AdvanceToAtLeast(c.TimeAtLeast[0], c.TimeAtLeast[1]);
        }

        /// <summary>
        /// Called once when the scene ends or is skipped: marks it seen, applies its effects once, leaves NPCs where the
        /// scene put them, then reports cutscene.&lt;id&gt;.done (which usually completes an objective).
        /// </summary>
        public void Finish(CinematicDefinition c)
        {
            int attempt = c.Mission != null ? Math.Max(1, _s.Missions.Progress(c.Mission)?.Attempts ?? 1) : 1;
            _s.Story.TrySet(SeenFlag(c.Id), c.Repeat == CinematicRepeat.PerAttempt ? attempt : 1);
            for (int i = 0; i < c.Effects.Count; i++) _s.ApplyEffect($"cinematic.{c.Id}.{i}", c.Effects[i]);
            var layout = _s.Content.Layout;
            if (_s.LivingWorld != null && layout != null)
                foreach (var st in c.Stage)
                {
                    var l = layout.Find(st.Location);
                    if (l == null) continue;
                    if (st.At != null) _s.LivingWorld.PlaceAt(st.Npc, st.Location, l.X + st.At[0], l.Z + st.At[1]);
                    else _s.LivingWorld.PlaceAt(st.Npc, st.Location);
                }
            _s.ReportTrigger(DoneTrigger(c.Id));
        }
    }
}
