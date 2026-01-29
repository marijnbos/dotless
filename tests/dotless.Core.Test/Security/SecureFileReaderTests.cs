using System;
using System.IO;
using dotless.Core.Input;
using dotless.Core.Security;
using Moq;
using NUnit.Framework;

namespace dotless.Core.Test.Security
{
    /// <summary>
    /// Tests for SecureFileReader security features.
    /// </summary>
    [TestFixture]
    public class SecureFileReaderTests
    {
        private string _testDirectory = null!;
        private string _testFile = null!;

        [SetUp]
        public void SetUp()
        {
            _testDirectory = Path.Combine(Path.GetTempPath(), $"dotless_test_{Guid.NewGuid():N}");
            Directory.CreateDirectory(_testDirectory);
            
            _testFile = Path.Combine(_testDirectory, "test.less");
            File.WriteAllText(_testFile, "@color: #fff;");
        }

        [TearDown]
        public void TearDown()
        {
            try
            {
                if (Directory.Exists(_testDirectory))
                    Directory.Delete(_testDirectory, true);
            }
            catch
            {
                // Ignore cleanup errors
            }
        }

        [Test]
        public void GetFileContents_ValidPath_ReturnsContent()
        {
            var securityOptions = new SecurityOptions
            {
                EnableStrictPathValidation = false // For this test, disable strict validation
            };
            var innerReader = new FileReader();
            var secureReader = new SecureFileReader(innerReader, securityOptions, null);

            var content = secureReader.GetFileContents(_testFile);

            Assert.That(content, Is.EqualTo("@color: #fff;"));
        }

        [Test]
        public void GetFileContents_PathTraversalAttempt_ThrowsException()
        {
            var securityOptions = SecurityOptions.Default;
            var mockInnerReader = new Mock<IFileReader>();
            var secureReader = new SecureFileReader(mockInnerReader.Object, securityOptions, null);

            Assert.Throws<PathTraversalException>(
                () => secureReader.GetFileContents("%2e%2e/etc/passwd"));
        }

        [Test]
        public void GetFileContents_OversizedContent_ThrowsException()
        {
            // Create a large file
            var largeFile = Path.Combine(_testDirectory, "large.less");
            var largeContent = new string('x', 1024); // 1KB for quick test
            File.WriteAllText(largeFile, largeContent);

            var securityOptions = new SecurityOptions
            {
                MaxInputSizeBytes = 100, // Set very small limit
                EnableStrictPathValidation = false
            };
            var innerReader = new FileReader();
            var secureReader = new SecureFileReader(innerReader, securityOptions, null);

            Assert.Throws<InvalidOperationException>(
                () => secureReader.GetFileContents(largeFile));
        }

        [Test]
        public void DoesFileExist_PathTraversalAttempt_ReturnsFalse()
        {
            var securityOptions = SecurityOptions.Default;
            var mockInnerReader = new Mock<IFileReader>();
            mockInnerReader.Setup(r => r.DoesFileExist(It.IsAny<string>())).Returns(true);
            
            var secureReader = new SecureFileReader(mockInnerReader.Object, securityOptions, null);

            // Should return false due to path validation failure
            var exists = secureReader.DoesFileExist("%2e%2e/sensitive/file.txt");

            Assert.That(exists, Is.False);
            // Verify inner reader was never called
            mockInnerReader.Verify(r => r.DoesFileExist(It.IsAny<string>()), Times.Never);
        }

        [Test]
        public void GetFileContents_WithBaseDirectory_ValidatesContainment()
        {
            // Create a file outside the allowed base
            var outsideDir = Path.Combine(Path.GetTempPath(), $"outside_{Guid.NewGuid():N}");
            Directory.CreateDirectory(outsideDir);
            var outsideFile = Path.Combine(outsideDir, "secret.less");
            File.WriteAllText(outsideFile, "secret data");

            try
            {
                var securityOptions = new SecurityOptions
                {
                    BaseDirectory = _testDirectory,
                    EnableStrictPathValidation = true,
                    AllowAbsolutePaths = true // Allow absolute to test base directory check
                };
                var innerReader = new FileReader();
                var secureReader = new SecureFileReader(innerReader, securityOptions, _testDirectory);

                Assert.Throws<PathTraversalException>(
                    () => secureReader.GetFileContents(outsideFile));
            }
            finally
            {
                Directory.Delete(outsideDir, true);
            }
        }

        [Test]
        public void GetBinaryFileContents_PathTraversalAttempt_ThrowsException()
        {
            var securityOptions = SecurityOptions.Default;
            var mockInnerReader = new Mock<IFileReader>();
            var secureReader = new SecureFileReader(mockInnerReader.Object, securityOptions, null);

            Assert.Throws<PathTraversalException>(() => secureReader.GetBinaryFileContents("..\\..\\windows\\system32\\config\\sam"));
        }

        [Test]
        public void GetFileContents_UncPath_ThrowsException()
        {
            var securityOptions = SecurityOptions.Default;
            var mockInnerReader = new Mock<IFileReader>();
            var secureReader = new SecureFileReader(mockInnerReader.Object, securityOptions, null);

            Assert.Throws<PathTraversalException>(
                () => secureReader.GetFileContents("\\\\server\\share\\file.less"));
        }

        [Test]
        public void Constructor_NullInnerReader_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(
                () => new SecureFileReader(null!));
        }

        [Test]
        public void GetFileContents_DevelopmentOptions_RelaxedValidation()
        {
            var securityOptions = SecurityOptions.Development;
            var innerReader = new FileReader();
            var secureReader = new SecureFileReader(innerReader, securityOptions, null);

            // Should not throw even with absolute path when in development mode
            var content = secureReader.GetFileContents(_testFile);

            Assert.That(content, Is.EqualTo("@color: #fff;"));
        }

        [Test]
        public void UseCacheDependencies_ReturnsInnerReaderValue()
        {
            var mockInnerReader = new Mock<IFileReader>();
            mockInnerReader.Setup(r => r.UseCacheDependencies).Returns(true);
            
            var secureReader = new SecureFileReader(mockInnerReader.Object);

            Assert.That(secureReader.UseCacheDependencies, Is.True);
        }
    }
}
