using System.Collections;
using System.Collections.Generic;
using FFTS.Cinematics;
using FFTS.Input;
using FFTS.World;
using UnityEngine;

namespace FFTS.Runtime
{
    /// <summary>
    /// Presents the data-driven story scenes (TD-025). Whenever the player is free it asks the simulation's
    /// <see cref="CinematicDirector"/> which scene is due, then plays it shot by shot: a scripted camera, graybox stand-ins
    /// for every actor (real NPC bodies and the player's body hide meanwhile), procedural gestures, subtitles, title cards,
    /// inserts, fades and a letterbox. Esc skips the scene (its blocking still lands where it would have), E skips a line.
    /// When it ends the player is left where their stand-in stood, the director applies the scene's consequences, and the
    /// scene's follow-up (a dialogue or a fight) starts.
    /// </summary>
    public sealed class CinematicPlayer : MonoBehaviour
    {
        public bool Playing => Current != null;
        public CinematicDefinition Current { get; private set; }
        public CinematicShot CurrentShot { get; private set; }
        /// <summary>Raised once per shot, half way through it (the autopilot captures a frame for review).</summary>
        public static System.Action<CinematicDefinition, CinematicShot> ShotMidpoint;
        /// <summary>Raised when a scene has ended and its consequences are applied.</summary>
        public static System.Action<CinematicDefinition> Finished;

        private const float Fade = 0.8f, BlendTime = 0.6f, WalkSpeed = 1.4f, RunSpeed = 3.6f;
        /// <summary>
        /// Stand-ins are human width (about 0.6 m across the shoulders, 0.5 m front to back), not the 1 m Unity capsule:
        /// the shots are blocked for people, and a fat capsule put over-the-shoulder cameras inside the shoulder.
        /// </summary>
        private const float BodyWidth = 0.6f, BodyDepth = 0.5f;
        /// <summary>How close the camera may get to a stand-in's centre line (its body radius plus a margin).</summary>
        private const float CameraKeepOut = 0.42f;
        /// <summary>
        /// The closest the camera comes to the person a shot is about: head and shoulders at the usual 30-40 degree lens.
        /// Closer than this a faceless stand-in is a wall of colour; when the characters have faces this can come down.
        /// </summary>
        private const float SubjectMinDistance = 1.0f;
        private static Vector3 BodyScale(float s, float sy) => new Vector3(s * BodyWidth, sy, s * BodyDepth);

        private readonly Dictionary<string, Actor> _actors = new Dictionary<string, Actor>();
        private readonly List<GameObject> _hiddenBodies = new List<GameObject>();
        private readonly List<Renderer> _hiddenPlayerRenderers = new List<Renderer>();
        private bool _skip, _skipLine;
        private Vector3 _playerOrigin; private float _playerYaw;

        // overlay state
        private string _speaker, _line, _direction, _expression, _title, _insert, _music;
        private float _black, _titleAlpha, _musicShownAt = -10f;
        private GameObject _handProp;

        private void Update()
        {
            var gm = CoreGameManager.Instance;
            if (gm == null || gm.Session == null) return;
            if (Playing)
            {
                if (Current.Skippable && gm.Frame.WasPressed(ButtonMask.Pause)) _skip = true;
                if (gm.Frame.WasPressed(ButtonMask.Interact)) _skipLine = true;
                return;
            }
            if (!CanStart(gm)) return;
            var tracker = gm.Player.GetComponent<LocationTracker>();
            var next = gm.Session.Cinematics.Next(tracker != null ? tracker.Inside : null);
            if (next == null) return;
            if (next.Trigger.FreeSeconds > 0 && Time.time - _lastEndedAt < next.Trigger.FreeSeconds) return; // let the player breathe
            StartCoroutine(Play(next));
        }

        private float _readyAt, _lastEndedAt = -999f;

        /// <summary>The player is free (and a beat has passed since the last scene, so its toasts can be read).</summary>
        private bool CanStart(CoreGameManager gm) =>
            Time.time >= _readyAt && gm.Player != null && !gm.Fights.InFight && !gm.Dialogue.IsOpen && !gm.Garages.IsOpen && !gm.Races.Active && !gm.Driving.IsDriving;

        // ------------------------------------------------------------------ playback

        private IEnumerator Play(CinematicDefinition c)
        {
            var gm = CoreGameManager.Instance;
            var director = gm.Session.Cinematics;
            Current = c; _skip = false; _skipLine = false; _music = null; _black = 0; _title = null; _insert = null; ClearLine();
            gm.Lock(this);
            director.Begin(c);
            Debug.Log("[FFTS] Cinematic: " + c.Id + " (" + c.Title + ")");

            var cam = Camera.main;
            var rig = cam != null ? cam.GetComponent<CameraRig>() : null;
            if (rig != null) rig.enabled = false;
            float fov0 = cam != null ? cam.fieldOfView : 60f;
            _playerOrigin = gm.Player.position - Vector3.up; _playerYaw = gm.Player.eulerAngles.y;
            HidePlayer(gm, true);
            try { HideWorldLabels(true); } catch (System.Exception ex) { Debug.LogException(ex); }
            try { BuildActors(gm, c); } catch (System.Exception ex) { Debug.LogException(ex); _skip = true; }

            Vector3 camPos = cam != null ? cam.transform.position : Vector3.zero;
            Quaternion camRot = cam != null ? cam.transform.rotation : Quaternion.identity;
            int i = 0;
            for (; i < c.Shots.Count; i++)
            {
                var shot = c.Shots[i];
                CurrentShot = shot;
                var origin = OriginFor(gm, c, shot);
                var lines = ScheduleLines(director, shot);
                float len = CinematicTiming.ShotSeconds(shot, director.Shows);
                var actions = new List<RunningAction>();
                foreach (var a in shot.Actions) actions.Add(new RunningAction { Def = a });
                _title = shot.Title; _insert = shot.Insert;
                if (shot.Music != null && shot.Music != _music) { _music = shot.Music; _musicShownAt = Time.time; Debug.Log("[FFTS] music cue " + shot.Music); }
                foreach (var snd in shot.Sounds) Debug.Log("[FFTS] sound cue " + snd);
                Vector3 blendFromPos = camPos; Quaternion blendFromRot = camRot;
                bool midpointRaised = false;

                float t = 0;
                while (t < len)
                {
                    if (_skip) break;
                    try
                    {
                        if (_skipLine) { _skipLine = false; t = NextLineBoundary(lines, t, len); }
                        StepActions(actions, origin, t);
                        StepActors(t);
                        if (cam != null)
                        {
                            PoseCamera(cam, shot, origin, Mathf.Clamp01(t / len), out camPos, out camRot);
                            if (shot.Camera.Blend && t < BlendTime)
                            {
                                float b = Smooth(t / BlendTime);
                                camPos = Vector3.Lerp(blendFromPos, camPos, b); camRot = Quaternion.Slerp(blendFromRot, camRot, b);
                            }
                            cam.transform.SetPositionAndRotation(camPos, camRot);
                        }
                        UpdateOverlay(shot, lines, t, len);
                        if (!midpointRaised && t >= len * 0.5f) { midpointRaised = true; ShotMidpoint?.Invoke(c, shot); }
                    }
                    catch (System.Exception ex)
                    {
                        // A presentation fault must never leave the player locked in a scene: log it and skip to the end.
                        Debug.LogException(ex); _skip = true; break;
                    }
                    yield return null;
                    t += Time.deltaTime;
                }
                try { FinishShot(shot, origin); } catch (System.Exception ex) { Debug.LogException(ex); }
                if (_skip) { i++; break; }
            }
            try
            {
                for (; i < c.Shots.Count; i++) FinishShot(c.Shots[i], OriginFor(gm, c, c.Shots[i])); // skipped: blocking still lands
                var player = FindPlayerActor();
                if (player != null && player.Placed && player.Root.activeSelf) TeleportPlayer(gm, player.Root.transform.position, player.Root.transform.rotation);
            }
            catch (System.Exception ex) { Debug.LogException(ex); }

            // Hand back control.
            DestroyActors();
            HidePlayer(gm, false);
            HideWorldLabels(false);
            if (cam != null) cam.fieldOfView = fov0;
            if (rig != null) { rig.enabled = true; rig.SetExplore(); }
            if (c.PlayerHolds != null) SetHandProp(gm, c.PlayerHolds);
            Current = null; CurrentShot = null; ClearLine(); _title = null; _insert = null; _black = 0;
            _readyAt = Time.time + 1.5f; _lastEndedAt = Time.time;
            gm.Unlock(this);

            director.Finish(c);
            foreach (var st in c.Stage) SnapAgent(st.Npc);
            if (c.Toast != null) gm.Notify(c.Toast);
            Finished?.Invoke(c);
            if (c.Then?.Dialogue != null)
            {
                var runner = gm.Session.StartDialogue(c.Then.Dialogue);
                if (runner != null) gm.Dialogue.Open(runner, NameOf(gm, c.Then.DialogueNpc), c.Then.DialogueNpc);
            }
            else if (c.Then?.Fight != null) gm.Fights.Begin(c.Then.Fight, c.Then.Venue, gm.CurrentLocationId());
        }

        private struct Origin { public Vector3 Pos; public Quaternion Rot; public Vector3 World(float x, float y, float z) => Pos + Rot * new Vector3(x, y, z); }

        /// <summary>A location's centre (world axes), or where the player stood with their facing (+z ahead, +x right).</summary>
        private Origin OriginFor(CoreGameManager gm, CinematicDefinition c, CinematicShot s)
        {
            string id = s.Origin ?? c.Origin;
            if (id == CinematicVocabulary.PlayerOrigin) return new Origin { Pos = _playerOrigin, Rot = Quaternion.Euler(0, _playerYaw, 0) };
            var l = gm.Layout.Find(id);
            return new Origin { Pos = l != null ? new Vector3(l.X, 0, l.Z) : Vector3.zero, Rot = Quaternion.identity };
        }

        // ------------------------------------------------------------------ lines and overlay

        private struct ScheduledLine { public CinematicLine Line; public float Start, End; }

        private static List<ScheduledLine> ScheduleLines(CinematicDirector director, CinematicShot shot)
        {
            var list = new List<ScheduledLine>();
            float t = shot.LinesAt;
            foreach (var l in shot.Lines)
            {
                if (!director.Shows(l)) continue;
                float d = CinematicTiming.LineSeconds(l);
                list.Add(new ScheduledLine { Line = l, Start = t, End = t + d });
                t += d + CinematicTiming.LineGap;
            }
            return list;
        }

        private static float NextLineBoundary(List<ScheduledLine> lines, float t, float len)
        {
            foreach (var l in lines) if (t < l.End) return t < l.Start ? l.Start : l.End;
            return len;
        }

        private void UpdateOverlay(CinematicShot shot, List<ScheduledLine> lines, float t, float len)
        {
            ClearLine();
            foreach (var l in lines)
                if (t >= l.Start && t < l.End)
                {
                    var a = _actors.TryGetValue(l.Line.Speaker, out var ac) ? ac : null;
                    _speaker = a != null ? a.Name : l.Line.Speaker; _line = l.Line.Text; _direction = l.Line.Direction; _expression = l.Line.Expression;
                }
            if (shot.Black) _black = 1;
            else if (shot.FadeIn && t < Fade) _black = 1 - t / Fade;
            else if (shot.FadeOut && t > len - Fade) _black = Mathf.Clamp01((t - (len - Fade)) / Fade);
            else _black = 0;
            _titleAlpha = shot.Title == null ? 0 : Mathf.Clamp01(Mathf.Min(t / 0.6f, (len - t) / 0.6f));
        }

        private void ClearLine() { _speaker = _line = _direction = _expression = null; }

        private GUIStyle _style;
        private static Texture2D _px;

        private void OnGUI()
        {
            if (!Playing) return;
            if (_px == null) { _px = new Texture2D(1, 1); _px.SetPixel(0, 0, Color.white); _px.Apply(); }
            if (_style == null) _style = new GUIStyle(GUI.skin.label) { richText = true, wordWrap = true, alignment = TextAnchor.MiddleCenter };
            float w = Screen.width, h = Screen.height;
            var old = GUI.color;

            if (_black > 0) { GUI.color = new Color(0, 0, 0, _black); GUI.DrawTexture(new Rect(0, 0, w, h), _px); }
            float bar = Current.Letterbox ? h * 0.11f : 0;
            if (bar > 0)
            {
                GUI.color = Color.black;
                GUI.DrawTexture(new Rect(0, 0, w, bar), _px);
                GUI.DrawTexture(new Rect(0, h - bar, w, bar), _px);
            }
            GUI.color = old;

            if (_title != null && _titleAlpha > 0)
            {
                GUI.color = new Color(1, 1, 1, _titleAlpha);
                GUI.Label(new Rect(0, h * 0.4f, w, 60), "<size=34><b>" + _title + "</b></size>", _style);
                GUI.color = old;
            }
            if (_insert != null)
            {
                var r = new Rect(w / 2 - 230, h * 0.3f, 460, 150);
                GUI.color = new Color(0.05f, 0.05f, 0.07f, 0.92f); GUI.DrawTexture(r, _px); GUI.color = old;
                GUI.Label(r, "<size=24><b>" + _insert.Replace("\n", "</b>\n<size=16><color=#c8c8c8>") + (_insert.Contains("\n") ? "</color></size>" : "</b>") + "</size>", _style);
            }
            if (_line != null)
            {
                string text = "<size=20><b><color=#ffd166>" + (_speaker ?? "").ToUpperInvariant() + "</color></b>  " +
                              (_direction != null ? "<i><color=#bdbdbd>(" + _direction + ")</color></i> " : "") + _line + "</size>";
                if (_expression != null) text += "\n<size=12><i><color=#8f8f8f>[" + _expression + "]</color></i></size>";
                GUI.Label(new Rect(w * 0.1f, h - bar - 96, w * 0.8f, 92), text, _style);
            }
            var small = new GUIStyle(_style) { alignment = TextAnchor.UpperLeft };
            if (_music != null && Time.time - _musicShownAt < 3f && _music != "silence")
                GUI.Label(new Rect(14, bar + 6, 400, 22), "<size=12><color=#9ad1d4>♪ " + _music + "</color></size>", small);
            GUI.Label(new Rect(w - 420, bar + 6, 410, 22), "<size=11><color=#777777>" + Current.Id + " · " + (CurrentShot?.Id ?? "") + "</color></size>",
                      new GUIStyle(small) { alignment = TextAnchor.UpperRight });
            if (Current.Skippable)
                GUI.Label(new Rect(w - 330, h - 24, 320, 22), "<size=12><color=#9a9a9a>Esc: skip scene   E: next line</color></size>",
                          new GUIStyle(small) { alignment = TextAnchor.UpperRight });
        }

        // ------------------------------------------------------------------ camera

        private void PoseCamera(Camera cam, CinematicShot shot, Origin o, float u, out Vector3 pos, out Quaternion rot)
        {
            var c = shot.Camera;
            float e = Smooth(u);
            Vector3 from = o.World(c.From[0], c.From[1], c.From[2]);
            pos = c.To != null ? Vector3.Lerp(from, o.World(c.To[0], c.To[1], c.To[2]), e) : from;
            Vector3 look;
            if (c.LookAtActor != null && _actors.TryGetValue(c.LookAtActor, out var a)) look = a.Head;
            else
            {
                look = o.World(c.LookAt[0], c.LookAt[1], c.LookAt[2]);
                if (c.LookAtEnd != null) look = Vector3.Lerp(look, o.World(c.LookAtEnd[0], c.LookAtEnd[1], c.LookAtEnd[2]), e);
            }
            if (c.Handheld)
            {
                float tt = Time.time * 0.7f;
                pos += new Vector3(Mathf.PerlinNoise(tt, 0.1f) - 0.5f, Mathf.PerlinNoise(0.3f, tt) - 0.5f, 0) * 0.08f;
            }
            float fov = c.FovEnd > 0 ? Mathf.Lerp(c.Fov, c.FovEnd, e) : c.Fov;
            pos = KeepCameraClear(pos, look, c.LookAtActor, fov);
            var dir = look - pos;
            rot = dir.sqrMagnitude > 0.0001f ? Quaternion.LookRotation(dir) : cam.transform.rotation;
            cam.fieldOfView = fov;
        }

        /// <summary>
        /// Keeps the lens out of people and walls. A camera inside a stand-in is pushed out sideways to its surface; a
        /// wall or prop between the subject and the camera pulls the camera in front of it (the usual game-camera rule).
        /// The scene data stays as authored; this only corrects where the graybox world and the blocking disagree.
        /// </summary>
        private Vector3 KeepCameraClear(Vector3 pos, Vector3 look, string subjectId, float fov)
        {
            // The subject: the actor the camera tracks, or else whoever's head the shot looks at.
            Actor subject = null;
            if (subjectId != null) _actors.TryGetValue(subjectId, out subject);
            if (subject == null)
            {
                float best = 0.7f * 0.7f;
                foreach (var a in _actors.Values)
                {
                    if (!a.Person || a.Root == null || !a.Root.activeSelf) continue;
                    float d2 = (a.Head - look).sqrMagnitude;
                    if (d2 < best) { best = d2; subject = a; }
                }
            }
            if (subject != null && subject.Person && subject.Root != null && subject.Root.activeSelf)
            {
                var feet = subject.Root.transform.position;
                // Far enough that about a metre of the subject fits the frame height (head and chest) at this lens.
                float lens = 0.5f / Mathf.Tan(Mathf.Clamp(fov, 10f, 120f) * 0.5f * Mathf.Deg2Rad);
                float min = Mathf.Max(SubjectMinDistance, lens) * (subject.Def.Kind == "child" ? 0.8f : 1f);
                var d = new Vector2(pos.x - feet.x, pos.z - feet.z);
                if (d.sqrMagnitude < min * min)
                {
                    if (d.sqrMagnitude < 0.0001f) d = new Vector2(pos.x - look.x, pos.z - look.z);
                    if (d.sqrMagnitude < 0.0001f) d = Vector2.up;
                    d = d.normalized * min;
                    pos = new Vector3(feet.x + d.x, pos.y, feet.z + d.y);
                }
            }
            foreach (var a in _actors.Values)
            {
                if (!a.Person || a.Root == null || !a.Root.activeSelf || a.Lying) continue;
                var feet = a.Root.transform.position;
                if (pos.y < feet.y - 0.1f || pos.y > feet.y + a.Height + 0.15f) continue;
                float r = CameraKeepOut * (a.Def.Kind == "child" ? 0.68f : 1f);
                var d = new Vector2(pos.x - feet.x, pos.z - feet.z);
                if (d.sqrMagnitude >= r * r) continue;
                if (d.sqrMagnitude < 0.0001f) d = new Vector2(pos.x - look.x, pos.z - look.z);
                if (d.sqrMagnitude < 0.0001f) d = Vector2.up;
                d = d.normalized * r;
                pos = new Vector3(feet.x + d.x, pos.y, feet.z + d.y);
            }
            // Over the shoulder: nobody in front of the camera may stand right on the line to the subject. Slide the
            // camera sideways (the side it is already on) until the line clears them, so they frame the shot from the edge.
            if (subject != null)
            {
                var target = new Vector2(look.x, look.z);
                for (int pass = 0; pass < 2; pass++)
                    foreach (var a in _actors.Values)
                    {
                        if (a == subject || !a.Person || a.Root == null || !a.Root.activeSelf || a.Lying) continue;
                        var f3 = a.Root.transform.position;
                        var f = new Vector2(f3.x, f3.z);
                        var c2 = new Vector2(pos.x, pos.z);
                        var seg = target - c2;
                        float len2 = seg.sqrMagnitude;
                        if (len2 < 0.01f) continue;
                        float tt = Vector2.Dot(f - c2, seg) / len2;
                        if (tt <= 0.02f || tt >= 0.95f) continue;           // not between camera and subject
                        if (pos.y > f3.y + a.Height + 0.1f) continue;      // camera looks over them
                        var closest = c2 + seg * tt;
                        var off = f - closest;
                        float clear = 0.45f * (a.Def.Kind == "child" ? 0.68f : 1f);
                        if (off.sqrMagnitude >= clear * clear) continue;
                        var side = new Vector2(-seg.y, seg.x).normalized;   // perpendicular to the line of sight
                        float sign = Vector2.Dot(-off, side) >= 0 ? 1f : -1f; // move away from them
                        float need = (clear - off.magnitude) / Mathf.Max(0.05f, 1f - tt); // shifting the camera moves the line less at their distance
                        need = Mathf.Min(need, 1.2f);
                        pos += new Vector3(side.x, 0, side.y) * (sign * need);
                    }
            }
            var toCam = pos - look;
            float dist = toCam.magnitude;
            if (dist < 0.6f) return pos;
            toCam /= dist;
            float nearest = dist;
            foreach (var hit in Physics.RaycastAll(look, toCam, dist, ~0, QueryTriggerInteraction.Ignore))
            {
                var col = hit.collider;
                if (col is CharacterController || col.GetComponentInParent<NpcPresence>() != null) continue;
                if (_actorRoot != null && col.transform.IsChildOf(_actorRoot.transform)) continue;
                if (hit.distance < 0.5f) continue;               // the subject is touching it (a chair, a car door)
                if (hit.distance < nearest) nearest = hit.distance;
            }
            return nearest < dist ? look + toCam * (nearest - 0.2f) : pos;
        }

        // While a scene plays, the world's floating labels (place names, "Lou · work") are hidden: they sat in every shot.
        private readonly List<Renderer> _hiddenLabels = new List<Renderer>();

        private void HideWorldLabels(bool hide)
        {
            if (hide)
            {
                _hiddenLabels.Clear();
                foreach (var tm in Object.FindObjectsByType<TextMesh>(FindObjectsSortMode.None))
                {
                    var r = tm.GetComponent<Renderer>();
                    if (r != null && r.enabled) { r.enabled = false; _hiddenLabels.Add(r); }
                }
            }
            else
            {
                foreach (var r in _hiddenLabels) if (r != null) r.enabled = true;
                _hiddenLabels.Clear();
            }
        }

        private static float Smooth(float u) { u = Mathf.Clamp01(u); return u * u * (3 - 2 * u); }

        // ------------------------------------------------------------------ actors

        private sealed class Actor
        {
            public CinematicActor Def;
            public string Name;
            public GameObject Root;            // feet, yaw
            public Transform Body;             // posed and gestured
            public Transform ArmR, ArmL;       // shoulder pivots (people only)
            public GameObject PhoneProp;
            public bool Person, Placed;
            public bool Sitting, Lying, Crouching;
            public Actor CarriedBy;
            // motion
            public bool Moving; public Vector3 MoveFrom, MoveTo; public float MoveStart, MoveTime; public Actor KeepFacing; public Vector3? KeepFacingPoint;
            // gesture
            public string Gesture; public float GestureStart, GestureTime;
            public float Height => Def.Kind == "child" ? 1.3f : Def.Kind == "person" ? 1.85f : (Def.Size != null ? Def.Size[1] : 1f);
            public Vector3 Head => Root.transform.position + Vector3.up * (Person ? (Lying ? 0.35f : Sitting ? Height * 0.62f : Crouching ? Height * 0.6f : Height * 0.87f) : Height * 0.6f);
        }

        private sealed class RunningAction { public CinematicAction Def; public bool Started; }

        private void BuildActors(CoreGameManager gm, CinematicDefinition c)
        {
            DestroyActors();
            _actorRoot = new GameObject("Cinematic " + c.Id);
            var root = _actorRoot.transform;
            root.SetParent(transform, false);
            foreach (var d in c.Actors)
            {
                var a = new Actor { Def = d, Name = NameOf(gm, d) , Person = d.Kind == "person" || d.Kind == "child" };
                a.Root = new GameObject("Actor " + d.Id);
                a.Root.transform.SetParent(root, false);
                string color = ColorOf(gm, d);
                if (a.Person)
                {
                    float scale = d.Kind == "child" ? 0.68f : 1f;
                    var body = Graybox.Capsule("Body", a.Root.transform, Vector3.zero, color);
                    Object.Destroy(body.GetComponent<Collider>());
                    body.transform.localScale = BodyScale(scale, scale);
                    a.Body = body.transform;
                    var nose = Graybox.Box("Facing", a.Body, Vector3.zero, new Vector3(0.28f, 0.12f, 0.22f), "#202020", collider: false);
                    nose.transform.localPosition = new Vector3(0, 0.5f, 0.5f); nose.transform.localScale = new Vector3(0.45f, 0.12f, 0.3f);
                    a.ArmR = Arm(a.Body, "ArmR", 0.5f, color); a.ArmL = Arm(a.Body, "ArmL", -0.5f, color);
                    // No floating name over the head: the subtitle names the speaker, and the labels covered the shots.
                }
                else
                {
                    var size = d.Size != null && d.Size.Length == 3 ? new Vector3(d.Size[0], d.Size[1], d.Size[2]) : new Vector3(0.6f, 0.5f, 0.4f);
                    // Cars are authored long along x; turn the box so its length runs along the actor's facing (+z).
                    var box = Graybox.Box("Body", a.Root.transform, Vector3.zero, d.Kind == "car" ? new Vector3(size.z, size.y, size.x) : size, color, collider: false);
                    box.transform.localPosition = new Vector3(0, size.y / 2f, 0);
                    a.Body = box.transform;
                    if (d.Kind == "car")
                    {
                        // A pale window band round the cabin, so a dark car reads as a car and not a black wall (shots 1.3a/b).
                        var glass = Graybox.Box("Windows", box.transform, Vector3.zero, Vector3.one, "#9fb4c8", collider: false);
                        glass.transform.localPosition = new Vector3(0, 0.27f, -0.04f); glass.transform.localScale = new Vector3(1.02f, 0.36f, 0.58f);
                    }
                }
                ResetPose(a);
                a.Root.SetActive(d.Character == CinematicVocabulary.PlayerOrigin);
                if (d.Character == CinematicVocabulary.PlayerOrigin)
                {
                    a.Placed = true;
                    a.Root.transform.SetPositionAndRotation(gm.Player.position - Vector3.up, Quaternion.Euler(0, gm.Player.eulerAngles.y, 0));
                }
                else if (d.Character != null) HideBody(d.Character);
                _actors[d.Id] = a;
            }
        }

        private static Transform Arm(Transform body, string name, float x, string color)
        {
            var pivot = new GameObject(name).transform;
            pivot.SetParent(body, false);
            pivot.localPosition = new Vector3(x, 0.45f, 0);
            var box = Graybox.Box("Arm", pivot, Vector3.zero, Vector3.one, color, collider: false);
            box.transform.localPosition = new Vector3(0, -0.3f, 0); box.transform.localScale = new Vector3(0.14f, 0.6f, 0.14f);
            pivot.gameObject.SetActive(false);
            return pivot;
        }

        private GameObject _actorRoot;

        private void DestroyActors()
        {
            if (_actorRoot != null) Destroy(_actorRoot);
            _actorRoot = null;
            _actors.Clear();
            foreach (var b in _hiddenBodies) if (b != null) b.SetActive(true);
            _hiddenBodies.Clear();
        }

        private Actor FindPlayerActor()
        {
            foreach (var a in _actors.Values) if (a.Def.Character == CinematicVocabulary.PlayerOrigin) return a;
            return null;
        }

        private static string NameOf(CoreGameManager gm, CinematicActor d)
        {
            if (d.Name != null) return d.Name;
            return NameOf(gm, d.Character) ?? d.Id;
        }

        private static string NameOf(CoreGameManager gm, string npcId)
        {
            if (npcId == null) return null;
            var p = gm.Session.LivingWorld?.Profile(npcId);
            if (p != null) return p.DisplayName;
            foreach (var n in gm.Layout.Npcs) if (n.NpcId == npcId) return n.DisplayName;
            return npcId;
        }

        private static string ColorOf(CoreGameManager gm, CinematicActor d)
        {
            if (d.Character == CinematicVocabulary.PlayerOrigin)
            {
                var r = gm.Player.GetComponent<Renderer>();
                return r != null ? "#" + ColorUtility.ToHtmlStringRGB(r.sharedMaterial.color) : "#e0e0e0";
            }
            if (d.Character != null)
            {
                var p = gm.Session.LivingWorld?.Profile(d.Character);
                if (p != null) return p.Color;
                foreach (var n in gm.Layout.Npcs) if (n.NpcId == d.Character) return n.Color;
            }
            return d.Color;
        }

        /// <summary>The NPC's world body steps out while their stand-in plays the scene.</summary>
        private void HideBody(string npcId)
        {
            foreach (var a in Object.FindObjectsByType<NpcAgent>(FindObjectsSortMode.None))
                if (a.NpcId == npcId && a.gameObject.activeSelf) { a.gameObject.SetActive(false); _hiddenBodies.Add(a.gameObject); }
            foreach (var n in Object.FindObjectsByType<NpcPresence>(FindObjectsSortMode.None))
                if (n.Placement != null && n.Placement.NpcId == npcId && n.gameObject.activeSelf) { n.gameObject.SetActive(false); _hiddenBodies.Add(n.gameObject); }
        }

        private static void SnapAgent(string npcId)
        {
            foreach (var a in Object.FindObjectsByType<NpcAgent>(FindObjectsSortMode.None)) if (a.NpcId == npcId) a.Snap();
        }

        private void HidePlayer(CoreGameManager gm, bool hide)
        {
            var cc = gm.Player.GetComponent<CharacterController>();
            if (hide)
            {
                _hiddenPlayerRenderers.Clear();
                foreach (var r in gm.Player.GetComponentsInChildren<Renderer>()) if (r.enabled) { r.enabled = false; _hiddenPlayerRenderers.Add(r); }
                if (cc != null) cc.enabled = false;
            }
            else
            {
                foreach (var r in _hiddenPlayerRenderers) if (r != null) r.enabled = true;
                _hiddenPlayerRenderers.Clear();
                if (cc != null) cc.enabled = true;
            }
        }

        private static void TeleportPlayer(CoreGameManager gm, Vector3 feet, Quaternion rot)
        {
            var cc = gm.Player.GetComponent<CharacterController>();
            bool was = cc != null && cc.enabled;
            if (cc != null) cc.enabled = false;
            feet.y = GroundAt(feet);
            gm.Player.SetPositionAndRotation(feet + Vector3.up * 1.02f, Quaternion.Euler(0, rot.eulerAngles.y, 0));
            if (cc != null) cc.enabled = was;
        }

        /// <summary>Height of the walkable surface (ground, porch, floor) under a point; people's bodies are ignored.</summary>
        private static float GroundAt(Vector3 p)
        {
            float best = float.NegativeInfinity;
            foreach (var hit in Physics.RaycastAll(new Vector3(p.x, p.y + 3f, p.z), Vector3.down, 8f, ~0, QueryTriggerInteraction.Ignore))
            {
                if (hit.collider.GetComponentInParent<NpcPresence>() != null || hit.collider is CharacterController) continue;
                if (hit.point.y > best) best = hit.point.y;
            }
            return float.IsNegativeInfinity(best) ? 0f : best;
        }

        // ------------------------------------------------------------------ actions

        private void StepActions(List<RunningAction> actions, Origin o, float t)
        {
            foreach (var r in actions)
            {
                if (r.Started || t < r.Def.At) continue;
                r.Started = true;
                Begin(r.Def, o, t);
            }
        }

        private Vector3 Point(Origin o, float[] xz) => o.World(xz[0], 0, xz[1]);

        private void Begin(CinematicAction d, Origin o, float t)
        {
            if (!_actors.TryGetValue(d.Actor, out var a)) return;
            switch (d.Do)
            {
                case "place":
                    a.Placed = true; a.Moving = false; a.Root.SetActive(true);
                    a.Root.transform.position = Ground(Point(o, d.To));
                    ApplyFacing(a, d, o);
                    break;
                case "walk": case "run":
                {
                    var to = Ground(Point(o, d.To));
                    float dist = Vector3.Distance(a.Root.transform.position, to);
                    a.MoveFrom = a.Root.transform.position; a.MoveTo = to; a.MoveStart = t; a.Moving = true;
                    a.MoveTime = d.Time > 0 ? d.Time : Mathf.Max(0.2f, dist / (d.Do == "run" ? RunSpeed : WalkSpeed));
                    a.KeepFacing = d.FaceActor != null && _actors.TryGetValue(d.FaceActor, out var f) ? f : null;
                    a.KeepFacingPoint = d.Face != null ? Point(o, d.Face) : (Vector3?)null;
                    a.Sitting = false; a.Crouching = false;
                    break;
                }
                case "face": ApplyFacing(a, d, o); break;
                case "sit": a.Sitting = true; break;
                case "stand": a.Sitting = false; a.Crouching = false; a.Lying = false; break;
                case "hide": a.Root.SetActive(false); break;
                case "show": a.Root.SetActive(true); break;
                case "carry":
                    if (_actors.TryGetValue(d.FaceActor, out var prop)) { prop.CarriedBy = a; prop.Root.SetActive(true); }
                    break;
                case "drop":
                    foreach (var other in _actors.Values) if (other.CarriedBy == a) other.CarriedBy = null;
                    break;
                case "gesture":
                    a.Gesture = d.Gesture; a.GestureStart = t; a.GestureTime = d.Time > 0 ? d.Time : GestureLength(d.Gesture);
                    ApplyLastingPose(a, d.Gesture);
                    break;
            }
        }

        /// <summary>Gestures that leave the body in a new pose (on the ground, crouched) until another gesture undoes it.</summary>
        private static void ApplyLastingPose(Actor a, string g)
        {
            if (g == "fall" || g == "lie") a.Lying = true;
            if (g == "get_up") a.Lying = false;
            if (g == "crouch") a.Crouching = true;
            if (g == "stand_stiff") { a.Crouching = false; a.Sitting = false; }
        }

        private void ApplyFacing(Actor a, CinematicAction d, Origin o)
        {
            Vector3? target = null;
            if (d.FaceActor != null && _actors.TryGetValue(d.FaceActor, out var f) && f != a) target = f.Root.transform.position;
            else if (d.Face != null) target = Point(o, d.Face);
            if (target == null) return;
            var dir = target.Value - a.Root.transform.position; dir.y = 0;
            if (dir.sqrMagnitude > 0.0001f) a.Root.transform.rotation = Quaternion.LookRotation(dir);
        }

        private static Vector3 Ground(Vector3 p) { p.y = GroundAt(p); return p; }

        /// <summary>Applies the end state of every action in a shot (at the cut, or when the scene is skipped).</summary>
        private void FinishShot(CinematicShot shot, Origin o)
        {
            var ordered = new List<CinematicAction>(shot.Actions);
            for (int i = 1; i < ordered.Count; i++) // stable insertion sort by start time: end states land in story order
            {
                var x = ordered[i]; int j = i - 1;
                while (j >= 0 && ordered[j].At > x.At) { ordered[j + 1] = ordered[j]; j--; }
                ordered[j + 1] = x;
            }
            foreach (var d in ordered)
            {
                if (!_actors.TryGetValue(d.Actor, out var a)) continue;
                switch (d.Do)
                {
                    case "walk": case "run":
                        a.Moving = false;
                        var to = Ground(Point(o, d.To));
                        var dir = to - a.Root.transform.position; dir.y = 0;
                        a.Root.transform.position = to;
                        if (d.FaceActor != null || d.Face != null) ApplyFacing(a, d, o);
                        else if (dir.sqrMagnitude > 0.0001f) a.Root.transform.rotation = Quaternion.LookRotation(dir);
                        break;
                    case "gesture": ApplyLastingPose(a, d.Gesture); break;
                    default: Begin(d, o, 0); break;
                }
            }
            foreach (var a in _actors.Values) { a.Gesture = null; ResetPose(a); FollowCarrier(a); }
        }

        private void StepActors(float t)
        {
            foreach (var kv in _actors)
            {
                var a = kv.Value;
                if (a.Moving)
                {
                    float u = Mathf.Clamp01((t - a.MoveStart) / a.MoveTime);
                    var p = Vector3.Lerp(a.MoveFrom, a.MoveTo, u < 1 ? u : 1);
                    p.y = GroundAt(p);
                    var step = p - a.Root.transform.position; step.y = 0;
                    a.Root.transform.position = p;
                    Vector3 face = a.KeepFacing != null ? a.KeepFacing.Root.transform.position - p : a.KeepFacingPoint.HasValue ? a.KeepFacingPoint.Value - p : step;
                    face.y = 0;
                    if (face.sqrMagnitude > 0.00001f) a.Root.transform.rotation = Quaternion.Slerp(a.Root.transform.rotation, Quaternion.LookRotation(face), 0.35f);
                    if (u >= 1) a.Moving = false;
                }
                ResetPose(a);
                if (a.Gesture != null) AnimateGesture(a, t);
                FollowCarrier(a);
            }
        }

        private static void FollowCarrier(Actor a)
        {
            if (a.CarriedBy == null) return;
            var c = a.CarriedBy.Root.transform;
            a.Root.transform.SetPositionAndRotation(c.position + c.forward * 0.45f + Vector3.up * 0.55f, c.rotation);
        }

        // ------------------------------------------------------------------ poses and gestures

        private static void ResetPose(Actor a)
        {
            if (a.Body == null) return;
            if (!a.Person) { a.Body.localRotation = Quaternion.identity; return; }
            float s = a.Def.Kind == "child" ? 0.68f : 1f;
            a.Body.localScale = BodyScale(s, s);
            a.Body.localRotation = Quaternion.identity;
            a.Body.localPosition = Vector3.up * s;
            if (a.Sitting) { a.Body.localPosition = Vector3.up * s * 0.6f; a.Body.localScale = BodyScale(s, s * 0.78f); }
            if (a.Crouching) { a.Body.localPosition = Vector3.up * s * 0.62f; a.Body.localScale = BodyScale(s, s * 0.72f); }
            if (a.Lying) { a.Body.localPosition = Vector3.up * 0.35f; a.Body.localRotation = Quaternion.Euler(-88f, 0, 0); }
            SetArm(a.ArmR, null); SetArm(a.ArmL, null);
            if (a.PhoneProp != null) a.PhoneProp.SetActive(false);
        }

        private static void SetArm(Transform arm, Vector3? euler)
        {
            if (arm == null) return;
            arm.gameObject.SetActive(euler.HasValue);
            if (euler.HasValue) arm.localRotation = Quaternion.Euler(euler.Value);
        }

        private static float GestureLength(string g)
        {
            switch (g)
            {
                case "nod": case "freeze": case "dap": case "shove": case "point": case "salute": case "pass": case "catch": return 0.9f;
                case "fall": case "get_up": case "stagger": case "lift": case "set_down": case "hand_over": case "hand_out": case "take_ball": return 1.2f;
                case "lie": case "crouch": return 0.3f;
                case "cut_hair": case "polish": case "sweep": case "snap_beans": case "fan": case "dribble": return 6f;
                case "phone": case "phone_up": case "cross_arms": return 5f;
                default: return 1.8f;
            }
        }

        private void AnimateGesture(Actor a, float shotTime)
        {
            float t = shotTime - a.GestureStart;
            if (t > a.GestureTime) { a.Gesture = null; ResetPose(a); return; }
            if (!a.Person) return;
            float u = t / a.GestureTime, env = Mathf.Sin(Mathf.Clamp01(u) * Mathf.PI), osc = Mathf.Sin(t * 9f);
            var b = a.Body;
            switch (a.Gesture)
            {
                case "nod": b.localRotation = Quaternion.Euler(14f * Mathf.Sin(u * Mathf.PI * 2f), 0, 0); break;
                case "shake_head": case "look_around": case "look_away": b.localRotation = Quaternion.Euler(0, 22f * Mathf.Sin(u * Mathf.PI * 3f) * env, 0); break;
                case "laugh": case "jump": b.localPosition += Vector3.up * Mathf.Abs(Mathf.Sin(u * Mathf.PI * (a.Gesture == "jump" ? 2f : 4f))) * (a.Gesture == "jump" ? 0.45f : 0.07f); break;
                case "shrug": case "freeze": b.localScale = Vector3.Scale(b.localScale, new Vector3(1, 1 + 0.06f * env, 1)); break;
                case "lean": case "whisper": b.localRotation = Quaternion.Euler(12f * env, 0, a.Gesture == "whisper" ? -10f * env : 0); break;
                case "stagger": b.localPosition += new Vector3(0, 0, -0.5f * env); b.localRotation = Quaternion.Euler(-10f * env, 0, 0); break;
                case "shove": b.localPosition += new Vector3(0, 0, 0.35f * env); SetArm(a.ArmR, new Vector3(-90, 0, 0)); SetArm(a.ArmL, new Vector3(-90, 0, 0)); break;
                case "hug": case "hug_lift":
                    b.localRotation = Quaternion.Euler(10f * env, 0, 0); SetArm(a.ArmR, new Vector3(-80, -25, 0)); SetArm(a.ArmL, new Vector3(-80, 25, 0));
                    if (a.Gesture == "hug_lift") b.localPosition += Vector3.up * 0.18f * env;
                    break;
                case "dap": case "hand_out": case "hand_over": case "take_ball": case "catch": case "pass": case "point":
                    SetArm(a.ArmR, new Vector3(-80f - 10f * env, a.Gesture == "point" ? -10f : 0, 0)); break;
                case "salute": SetArm(a.ArmR, new Vector3(-150, -40, 0)); break;
                case "wave": SetArm(a.ArmR, new Vector3(-160, 0, 25f * osc)); break;
                case "wave_arms": SetArm(a.ArmR, new Vector3(-165, 0, 30f * osc)); SetArm(a.ArmL, new Vector3(-165, 0, -30f * osc)); break;
                case "hands_up": case "stretch": SetArm(a.ArmR, new Vector3(-170, 0, -15)); SetArm(a.ArmL, new Vector3(-170, 0, 15)); break;
                case "palms_out": SetArm(a.ArmR, new Vector3(-70, -30, 0)); SetArm(a.ArmL, new Vector3(-70, 30, 0)); break;
                case "cross_arms": SetArm(a.ArmR, new Vector3(-90, 50, 0)); SetArm(a.ArmL, new Vector3(-90, -50, 0)); break;
                case "phone": case "phone_up": case "decline_call":
                    SetArm(a.ArmR, a.Gesture == "phone_up" ? new Vector3(-150, 0, 0) : new Vector3(-130, 30, 0));
                    ShowPhone(a, a.Gesture == "phone_up");
                    if (a.Gesture == "decline_call" && u > 0.6f) SetArm(a.ArmR, new Vector3(-40, 0, 0));
                    break;
                case "cut_hair": case "polish": case "sweep": case "snap_beans": case "dribble": case "fan":
                    SetArm(a.ArmR, new Vector3(-60f + 18f * osc, 0, 0)); if (a.Gesture != "fan") SetArm(a.ArmL, new Vector3(-50f - 10f * osc, 0, 0)); break;
                case "shoot": case "spin_ball": SetArm(a.ArmR, new Vector3(-170f * env, 0, 0)); SetArm(a.ArmL, new Vector3(-150f * env, 0, 0)); break;
                case "lift": case "set_down": case "towel": case "shoulder_bag":
                    b.localRotation = Quaternion.Euler(14f * env, 0, 0); SetArm(a.ArmR, new Vector3(-50, 0, 0)); SetArm(a.ArmL, new Vector3(-50, 0, 0)); break;
                case "fall": b.localRotation = Quaternion.Euler(-88f * Mathf.Clamp01(u * 1.6f), 0, 0); b.localPosition = Vector3.up * Mathf.Lerp(1f, 0.35f, Mathf.Clamp01(u * 1.6f)); break;
                case "get_up": b.localRotation = Quaternion.Euler(-88f * (1 - u), 0, 0); b.localPosition = Vector3.up * Mathf.Lerp(0.35f, 1f, u); break;
                case "stand_stiff": b.localScale = Vector3.Scale(b.localScale, new Vector3(1, Mathf.Lerp(0.75f, 1f, u), 1)); break;
            }
        }

        private static void ShowPhone(Actor a, bool high)
        {
            if (a.PhoneProp == null)
            {
                a.PhoneProp = Graybox.Box("Phone", a.Body, Vector3.zero, Vector3.one, "#9ad1d4", collider: false);
                a.PhoneProp.transform.localScale = new Vector3(0.09f, 0.16f, 0.02f);
            }
            a.PhoneProp.SetActive(true);
            a.PhoneProp.transform.localPosition = high ? new Vector3(0.3f, 1.05f, 0.35f) : new Vector3(0.2f, 0.62f, 0.38f);
        }

        // ------------------------------------------------------------------ hand prop on the real player

        private void SetHandProp(CoreGameManager gm, string what)
        {
            if (_handProp != null) { Destroy(_handProp); _handProp = null; }
            if (string.IsNullOrEmpty(what)) return;
            _handProp = Graybox.Box("Holding " + what, gm.Player, Vector3.zero, Vector3.one, "#2a6fdb", collider: false);
            _handProp.transform.localPosition = new Vector3(0, -0.2f, 0.5f);
            _handProp.transform.localRotation = Quaternion.identity;
            _handProp.transform.localScale = new Vector3(0.7f, 0.5f, 0.45f);
        }

    }
}
