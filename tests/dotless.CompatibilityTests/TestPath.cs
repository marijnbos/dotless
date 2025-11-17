using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace dotless.CompatibilityTests
{
    public class TestPath
    {
        private const string LessDir = @"test\less\";
        private const string CssDir = @"test\css\";
        private readonly string _differencesDir;

        private readonly string _projectDir;

        public TestPath(string projectDir, string testPath, string differencesDir)
        {
            _projectDir = projectDir;
            TestName = testPath;
            _differencesDir = differencesDir;
        }

        public string TestName { get; }

        public string FileName
        {
            get => Path.GetFileName(Less);
        }

        public string Directory
        {
            get => Path.GetDirectoryName(Less);
        }

        public string Less
        {
            get => Path.Combine(_projectDir, LessDir, TestName + ".less");
        }

        public string Css
        {
            get => Path.Combine(_projectDir, CssDir, TestName + ".css");
        }

        public string Ignore
        {
            get => TestName + ".less";
        }

        public string DebugLess
        {
            get => Path.Combine(_differencesDir, TestName + ".less");
        }

        public string ActualCss
        {
            get => Path.Combine(_differencesDir, TestName + ".actual.css");
        }

        public string ExpectedCss
        {
            get => Path.Combine(_differencesDir, TestName + ".expected.css");
        }

        public static IEnumerable<TestPath> LoadAll(string projectDir, string differencesDir)
        {
            var fullLessDir = Path.Combine(projectDir, LessDir);
            var fullPaths = System.IO.Directory.EnumerateFiles(fullLessDir, "*.less", SearchOption.AllDirectories);
            var testPaths = fullPaths.Select(p => p.Replace(fullLessDir, "").Replace(".less", ""));

            return testPaths.Select(p => new TestPath(projectDir, p, differencesDir));
        }
    }
}
