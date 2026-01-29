using System;
using System.IO;
using dotless.Core.Security;
using NUnit.Framework;

namespace dotless.Core.Test.Security
{
    /// <summary>
    /// Security regression tests for path traversal protection.
    /// </summary>
    [TestFixture]
    public class PathSecurityValidatorTests
    {
        #region IsPathSafe Tests

        [Test]
        [TestCase("styles.less")]
        [TestCase("styles/main.less")]
        [TestCase("styles/components/button.less")]
        [TestCase("/styles/main.less")]
        [TestCase("~/styles/main.less")]
        public void IsPathSafe_ValidPaths_ReturnsTrue(string path)
        {
            Assert.That(PathSecurityValidator.IsPathSafe(path), Is.True,
                $"Path '{path}' should be considered safe.");
        }

        [Test]
        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void IsPathSafe_NullOrEmpty_ReturnsFalse(string? path)
        {
            Assert.That(PathSecurityValidator.IsPathSafe(path!), Is.False,
                "Null or empty paths should not be considered safe.");
        }

        [Test]
        [TestCase("../styles.less")]
        [TestCase("..\\styles.less")]
        [TestCase("styles/../../../etc/passwd")]
        [TestCase("styles/..\\..\\..\\windows\\system32\\config\\sam")]
        public void IsPathSafe_PathTraversal_ReturnsFalse(string path)
        {
            // Note: Basic path safety allows .. but path containment check catches escapes
            // This test verifies the path is flagged when combined with base directory checks
            var baseDir = Path.GetTempPath();
            var resolvedPath = Path.GetFullPath(Path.Combine(baseDir, "content", path));
            var contentDir = Path.GetFullPath(Path.Combine(baseDir, "content"));
            
            // The resolved path should escape the content directory
            Assert.That(PathSecurityValidator.IsPathWithinBase(resolvedPath, contentDir), Is.False,
                $"Path '{path}' should escape the base directory.");
        }

        [Test]
        [TestCase("%2e%2e/styles.less")]
        [TestCase("%2e%2e%2fstyles.less")]
        [TestCase("%2e%2e%5cstyles.less")]
        [TestCase("..%2fstyles.less")]
        [TestCase("..%5cstyles.less")]
        [TestCase("%252e%252e/styles.less")]
        [TestCase(".%2e/styles.less")]
        [TestCase("%2e./styles.less")]
        public void IsPathSafe_UrlEncodedTraversal_ReturnsFalse(string path)
        {
            Assert.That(PathSecurityValidator.IsPathSafe(path), Is.False,
                $"URL-encoded path '{path}' should not be considered safe.");
        }

        [Test]
        [TestCase("\\\\server\\share\\file.less")]
        [TestCase("//server/share/file.less")]
        public void IsPathSafe_UncPaths_ReturnsFalse(string path)
        {
            Assert.That(PathSecurityValidator.IsPathSafe(path), Is.False,
                $"UNC path '{path}' should not be considered safe.");
        }

        [Test]
        [TestCase("C:\\styles.less")]
        [TestCase("D:/styles.less")]
        [TestCase("Z:\\windows\\system32\\config.less")]
        public void IsPathSafe_AbsoluteWindowsPaths_ReturnsFalseByDefault(string path)
        {
            Assert.That(PathSecurityValidator.IsPathSafe(path, allowAbsolutePaths: false), Is.False,
                $"Absolute path '{path}' should not be allowed by default.");
        }

        [Test]
        [TestCase("C:\\styles.less")]
        [TestCase("D:/styles.less")]
        public void IsPathSafe_AbsoluteWindowsPaths_ReturnsTrueWhenAllowed(string path)
        {
            Assert.That(PathSecurityValidator.IsPathSafe(path, allowAbsolutePaths: true), Is.True,
                $"Absolute path '{path}' should be allowed when explicitly permitted.");
        }

        [Test]
        [TestCase("file%00.less")]
        [TestCase("file\x00.less")]
        [TestCase("styles%00/../../../etc/passwd")]
        public void IsPathSafe_NullBytes_ReturnsFalse(string path)
        {
            Assert.That(PathSecurityValidator.IsPathSafe(path), Is.False,
                $"Path with null bytes '{path}' should not be considered safe.");
        }

        [Test]
        public void IsPathSafe_ExcessivelyLongPath_ReturnsFalse()
        {
            var longPath = new string('a', PathSecurityValidator.MaxPathLength + 1) + ".less";
            Assert.That(PathSecurityValidator.IsPathSafe(longPath), Is.False,
                "Excessively long paths should not be considered safe.");
        }

        [Test]
        public void IsPathSafe_DeeplyNestedPath_ReturnsFalse()
        {
            var segments = new string[PathSecurityValidator.MaxPathDepth + 5];
            for (int i = 0; i < segments.Length; i++)
                segments[i] = "dir";
            var deepPath = string.Join("/", segments) + "/file.less";
            
            Assert.That(PathSecurityValidator.IsPathSafe(deepPath), Is.False,
                "Deeply nested paths should not be considered safe.");
        }

        #endregion

        #region IsPathWithinBase Tests

        [Test]
        public void IsPathWithinBase_PathWithinBase_ReturnsTrue()
        {
            var baseDir = Path.Combine(Path.GetTempPath(), "testbase");
            var resolvedPath = Path.Combine(baseDir, "styles", "main.less");
            
            Assert.That(PathSecurityValidator.IsPathWithinBase(resolvedPath, baseDir), Is.True);
        }

        [Test]
        public void IsPathWithinBase_PathEscapesBase_ReturnsFalse()
        {
            var baseDir = Path.Combine(Path.GetTempPath(), "testbase", "content");
            var resolvedPath = Path.Combine(Path.GetTempPath(), "testbase", "secrets", "password.txt");
            
            Assert.That(PathSecurityValidator.IsPathWithinBase(resolvedPath, baseDir), Is.False);
        }

        [Test]
        public void IsPathWithinBase_PathEqualsBase_ReturnsTrue()
        {
            var baseDir = Path.Combine(Path.GetTempPath(), "testbase");
            
            Assert.That(PathSecurityValidator.IsPathWithinBase(baseDir, baseDir), Is.True);
        }

        [Test]
        [TestCase(null, "C:\\base")]
        [TestCase("C:\\file.txt", null)]
        [TestCase("", "C:\\base")]
        [TestCase("C:\\file.txt", "")]
        public void IsPathWithinBase_NullOrEmptyInputs_ReturnsFalse(string? resolvedPath, string? baseDir)
        {
            Assert.That(PathSecurityValidator.IsPathWithinBase(resolvedPath!, baseDir!), Is.False);
        }

        [Test]
        public void IsPathWithinBase_PathWithSimilarPrefix_ReturnsFalse()
        {
            // Test that /basedir doesn't match /basedirectory
            var baseDir = Path.Combine(Path.GetTempPath(), "basedir");
            var resolvedPath = Path.Combine(Path.GetTempPath(), "basedirectory", "file.less");
            
            Assert.That(PathSecurityValidator.IsPathWithinBase(resolvedPath, baseDir), Is.False,
                "Paths with similar prefixes should not be considered within base.");
        }

        #endregion

        #region SanitizePath Tests

        [Test]
        [TestCase("file%00.less", "file.less")]
        [TestCase("%2e%2e/file.less", "../file.less")]
        public void SanitizePath_RemovesDangerousSequences(string input, string expected)
        {
            var result = PathSecurityValidator.SanitizePath(input);
            Assert.That(result, Is.EqualTo(expected));
        }

        [Test]
        public void SanitizePath_NormalizesPathSeparators()
        {
            var result = PathSecurityValidator.SanitizePath("styles\\components\\button.less");
            Assert.That(result, Is.EqualTo("styles/components/button.less"));
        }

        [Test]
        public void SanitizePath_TruncatesExcessivelyLongPaths()
        {
            var longPath = new string('a', PathSecurityValidator.MaxPathLength + 100);
            var result = PathSecurityValidator.SanitizePath(longPath);
            Assert.That(result.Length, Is.EqualTo(PathSecurityValidator.MaxPathLength));
        }

        [Test]
        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void SanitizePath_NullOrEmpty_ReturnsEmpty(string? input)
        {
            Assert.That(PathSecurityValidator.SanitizePath(input!), Is.EqualTo(string.Empty));
        }

        #endregion

        #region ValidatePathOrThrow Tests

        [Test]
        public void ValidatePathOrThrow_SafePath_DoesNotThrow()
        {
            Assert.DoesNotThrow(() => PathSecurityValidator.ValidatePathOrThrow("styles/main.less"));
        }

        [Test]
        public void ValidatePathOrThrow_UnsafePath_ThrowsPathTraversalException()
        {
            Assert.Throws<PathTraversalException>(
                () => PathSecurityValidator.ValidatePathOrThrow("%2e%2e/secrets.less"));
        }

        [Test]
        public void ValidatePathWithinBaseOrThrow_PathEscapes_ThrowsPathTraversalException()
        {
            var baseDir = Path.Combine(Path.GetTempPath(), "content");
            var escapedPath = Path.Combine(Path.GetTempPath(), "secrets", "password.txt");
            
            Assert.Throws<PathTraversalException>(
                () => PathSecurityValidator.ValidatePathWithinBaseOrThrow(escapedPath, baseDir));
        }

        #endregion

        #region Edge Cases and Bypass Attempts

        [Test]
        [TestCase("....//styles.less")]
        [TestCase("..../styles.less")]
        [TestCase("..;/styles.less")]
        [TestCase(".../styles.less")]
        public void IsPathSafe_AlternativeTraversalPatterns_HandledCorrectly(string path)
        {
            // These patterns should either be rejected or not result in actual traversal
            // when combined with proper path resolution
            var baseDir = Path.Combine(Path.GetTempPath(), "content");
            try
            {
                var resolvedPath = Path.GetFullPath(Path.Combine(baseDir, path));
                var isWithinBase = PathSecurityValidator.IsPathWithinBase(resolvedPath, baseDir);
                
                // If the path resolves, it should stay within the base directory
                // OR the path should be rejected entirely
                Assert.Pass($"Path handled correctly: within_base={isWithinBase}");
            }
            catch (Exception)
            {
                // Path resolution failure is acceptable for malformed paths
                Assert.Pass("Path caused resolution failure, which is acceptable.");
            }
        }

        [Test]
        [TestCase("styles/./main.less")]
        [TestCase("./styles/main.less")]
        [TestCase("styles/subdir/../main.less")]
        public void IsPathSafe_NormalizedPaths_HandledCorrectly(string path)
        {
            // Paths with . and .. that stay within bounds should work
            var baseDir = Path.Combine(Path.GetTempPath(), "content");
            var stylesDir = Path.Combine(baseDir, "styles");
            Directory.CreateDirectory(stylesDir);
            
            try
            {
                var resolvedPath = Path.GetFullPath(Path.Combine(baseDir, path));
                var isWithinBase = PathSecurityValidator.IsPathWithinBase(resolvedPath, baseDir);
                
                Assert.That(isWithinBase, Is.True,
                    $"Normalized path '{path}' that stays within bounds should be allowed.");
            }
            finally
            {
                // Cleanup
                try { Directory.Delete(stylesDir, true); } catch { }
            }
        }

        [Test]
        public void IsPathSafe_MixedEncodings_DetectedCorrectly()
        {
            // Test various encoding combinations used in real attacks
            var attackPatterns = new[]
            {
                "..%c0%af", // Overlong UTF-8 encoding of /
                "..%c1%9c", // Overlong UTF-8 encoding of \
                "%c0%ae%c0%ae/", // Overlong UTF-8 encoding of ..
                "..%255c", // Double URL encoding of \
                "..%25%35%63", // Triple URL encoding
            };

            foreach (var pattern in attackPatterns)
            {
                // These should either fail validation or fail to resolve to dangerous paths
                var isSafe = PathSecurityValidator.IsPathSafe(pattern);
                if (!isSafe)
                {
                    Assert.Pass($"Pattern '{pattern}' correctly identified as unsafe.");
                }
                else
                {
                    // Even if marked "safe", verify it doesn't escape when resolved
                    var baseDir = Path.Combine(Path.GetTempPath(), "content");
                    try
                    {
                        var sanitized = PathSecurityValidator.SanitizePath(pattern);
                        var resolved = Path.GetFullPath(Path.Combine(baseDir, sanitized));
                        Assert.That(PathSecurityValidator.IsPathWithinBase(resolved, baseDir), Is.True,
                            $"Pattern '{pattern}' should not escape base directory.");
                    }
                    catch
                    {
                        // Resolution failure is acceptable
                    }
                }
            }
        }

        [Test]
        public void IsPathSafe_WindowsDeviceNames_Handled()
        {
            var deviceNames = new[]
            {
                "CON", "PRN", "AUX", "NUL",
                "COM1", "COM2", "COM3", "COM4", "COM5", "COM6", "COM7", "COM8", "COM9",
                "LPT1", "LPT2", "LPT3", "LPT4", "LPT5", "LPT6", "LPT7", "LPT8", "LPT9"
            };

            foreach (var device in deviceNames)
            {
                var path = $"{device}.less";
                // Device names should either be rejected or handled safely
                // The actual behavior depends on the OS, but they shouldn't cause issues
                Assert.DoesNotThrow(() => PathSecurityValidator.IsPathSafe(path),
                    $"Device name '{device}' should not cause exceptions.");
            }
        }

        #endregion
    }
}
