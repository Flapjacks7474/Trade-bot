using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.TestTools.TestRunner.Api;
using UnityEngine;

namespace FFTS.Tests
{
    /// <summary>
    /// FFTS > Run EditMode Tests: runs every EditMode test and writes a plain-text report to Logs/ffts_tests.txt in the
    /// project folder (passed/failed counts, then each failure with its message and stack trace). Lets a reviewer read
    /// the results without the Test Runner window.
    /// </summary>
    public static class TestReportMenu
    {
        public const string ReportFile = "Logs/ffts_tests.txt";

        [MenuItem("FFTS/Run EditMode Tests")]
        public static void Run()
        {
            var api = ScriptableObject.CreateInstance<TestRunnerApi>();
            api.RegisterCallbacks(new Reporter());
            api.Execute(new ExecutionSettings(new Filter { testMode = TestMode.EditMode }));
        }

        private sealed class Reporter : ICallbacks
        {
            private readonly StringBuilder _failures = new StringBuilder();
            private int _passed, _failed, _skipped;

            public void RunStarted(ITestAdaptor testsToRun)
            {
                _failures.Clear();
                _passed = _failed = _skipped = 0;
                Write("running...\n");
            }

            public void RunFinished(ITestResultAdaptor result)
            {
                Write($"passed {_passed}  failed {_failed}  skipped {_skipped}  total {_passed + _failed + _skipped}\n" +
                      $"finished {System.DateTime.Now:yyyy-MM-dd HH:mm:ss}\n\n" + _failures);
                Debug.Log($"[FFTS] EditMode tests: {_passed} passed, {_failed} failed, {_skipped} skipped. Report: {ReportFile}");
            }

            public void TestStarted(ITestAdaptor test) { }

            public void TestFinished(ITestResultAdaptor r)
            {
                if (r.HasChildren) return;
                switch (r.TestStatus)
                {
                    case TestStatus.Passed: _passed++; break;
                    case TestStatus.Failed:
                        _failed++;
                        _failures.AppendLine($"FAIL {r.Test.FullName}\n  {r.Message}\n{r.StackTrace}\n");
                        break;
                    default:
                        _skipped++;
                        _failures.AppendLine($"SKIP {r.Test.FullName}: {r.Message}");
                        break;
                }
            }

            private static void Write(string text)
            {
                var path = Path.Combine(Directory.GetCurrentDirectory(), ReportFile);
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.WriteAllText(path, text);
            }
        }
    }
}
