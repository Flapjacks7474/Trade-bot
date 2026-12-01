using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace FFTS.EditorTools
{
    /// <summary>
    /// Review helpers that write into the project's Logs folder, so the editor's state can be checked from outside Unity:
    /// - every warning, error and exception from the Console goes to Logs/ffts_console.log (cleared each editor start);
    /// - FFTS > Capture Main Camera renders the main camera at 1600x900 into Logs/ffts_view.png (edit or play mode);
    /// - FFTS > Autoplay Chapter 1 starts Play mode and runs <see cref="FFTS.Runtime.ChapterAutopilot"/> (report: Logs/ffts_autoplay.txt).
    /// </summary>
    [InitializeOnLoad]
    public static class EditorDiagnostics
    {
        private static readonly string ConsoleLog = Path.Combine(Directory.GetCurrentDirectory(), "Logs", "ffts_console.log");

        static EditorDiagnostics()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(ConsoleLog));
            if (!SessionState.GetBool("ffts.console.cleared", false))
            {
                File.WriteAllText(ConsoleLog, $"editor started {System.DateTime.Now:yyyy-MM-dd HH:mm:ss}\n");
                SessionState.SetBool("ffts.console.cleared", true);
            }
            Application.logMessageReceivedThreaded -= OnLog;
            Application.logMessageReceivedThreaded += OnLog;
            FFTS.Runtime.ChapterAutopilot.Capture = CaptureTo;
            EditorApplication.playModeStateChanged -= OnPlayMode;
            EditorApplication.playModeStateChanged += OnPlayMode;
        }

        private const string AutoplayFlag = "ffts.autoplay.pending";

        [MenuItem("FFTS/Autoplay Chapter 1", priority = 41)]
        public static void AutoplayChapterOne()
        {
            SessionState.SetBool(AutoplayFlag, true);
            if (EditorApplication.isPlaying) { EditorApplication.ExitPlaymode(); return; } // restarts from a new game below
            StartPlay();
        }

        private static void StartPlay()
        {
            var active = UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene();
            if (active.path != SliceSceneBuilder.ScenePath)
            {
                if (!UnityEditor.SceneManagement.EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) { SessionState.SetBool(AutoplayFlag, false); return; }
                if (!File.Exists(SliceSceneBuilder.ScenePath)) SliceSceneBuilder.BuildScene();
                UnityEditor.SceneManagement.EditorSceneManager.OpenScene(SliceSceneBuilder.ScenePath);
            }
            EditorApplication.EnterPlaymode();
        }

        private static void OnPlayMode(PlayModeStateChange change)
        {
            if (!SessionState.GetBool(AutoplayFlag, false)) return;
            if (change == PlayModeStateChange.EnteredEditMode) StartPlay();
            else if (change == PlayModeStateChange.EnteredPlayMode)
            {
                SessionState.SetBool(AutoplayFlag, false);
                new GameObject("FFTS Autopilot").AddComponent<FFTS.Runtime.ChapterAutopilot>();
                Debug.Log("[FFTS] Autoplay started. Report: Logs/ffts_autoplay.txt");
            }
        }

        private static readonly object Gate = new object();

        private static void OnLog(string message, string stackTrace, LogType type)
        {
            if (type == LogType.Log && !message.StartsWith("[FFTS]")) return;
            lock (Gate)
            {
                try
                {
                    File.AppendAllText(ConsoleLog, $"{System.DateTime.Now:HH:mm:ss} {type}: {message}\n" +
                        (type == LogType.Log ? "" : stackTrace.Trim() + "\n") + "\n");
                }
                catch (IOException) { /* log file busy; drop the line rather than throw inside the logger */ }
            }
        }

        [MenuItem("FFTS/Capture Main Camera", priority = 40)]
        public static void CaptureMainCamera()
        {
            CaptureTo(Path.Combine(Directory.GetCurrentDirectory(), "Logs", "ffts_view.png"));
        }

        /// <summary>Renders the main camera (or the first camera found) at 1600x900 into a PNG file.</summary>
        public static void CaptureTo(string path)
        {
            var cam = Camera.main;
            if (cam == null)
            {
                foreach (var c in Object.FindObjectsByType<Camera>(FindObjectsSortMode.None)) { cam = c; break; }
            }
            if (cam == null) { Debug.LogWarning("[FFTS] Capture: no camera in the open scene."); return; }

            const int w = 1600, h = 900;
            var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32);
            var request = new UniversalRenderPipeline.SingleCameraRequest { destination = rt };
            if (RenderPipeline.SupportsRenderRequest(cam, request)) RenderPipeline.SubmitRenderRequest(cam, request);
            else
            {
                var previous = cam.targetTexture;
                cam.targetTexture = rt;
                cam.Render();
                cam.targetTexture = previous;
            }

            var active = RenderTexture.active;
            RenderTexture.active = rt;
            var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            tex.Apply();
            RenderTexture.active = active;

            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            rt.Release();
            Object.DestroyImmediate(rt);
            Debug.Log($"[FFTS] Captured {cam.name} to {Path.GetFileName(path)}");
        }
    }
}
