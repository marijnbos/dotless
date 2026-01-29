using System;
using dotless.Core.Security;
using NUnit.Framework;

namespace dotless.Core.Test.Security
{
    /// <summary>
    /// Tests for SecurityOptions configuration.
    /// </summary>
    [TestFixture]
    public class SecurityOptionsTests
    {
        [Test]
        public void Default_HasSecureSettings()
        {
            var options = SecurityOptions.Default;

            Assert.Multiple(() =>
            {
                Assert.That(options.EnableStrictPathValidation, Is.True);
                Assert.That(options.AllowAbsolutePaths, Is.False);
                Assert.That(options.AllowUncPaths, Is.False);
                Assert.That(options.MaxInputSizeBytes, Is.EqualTo(10 * 1024 * 1024));
                Assert.That(options.MaxImportDepth, Is.EqualTo(100));
                Assert.That(options.MaxPathLength, Is.EqualTo(4096));
            });
        }

        [Test]
        public void Development_HasRelaxedSettings()
        {
            var options = SecurityOptions.Development;

            Assert.Multiple(() =>
            {
                Assert.That(options.EnableStrictPathValidation, Is.False);
                Assert.That(options.AllowAbsolutePaths, Is.True);
            });
        }

        [Test]
        public void Constructor_CanCustomizeAllSettings()
        {
            var options = new SecurityOptions
            {
                MaxInputSizeBytes = 5 * 1024 * 1024,
                MaxImportDepth = 50,
                MaxPathLength = 2048,
                AllowAbsolutePaths = true,
                AllowUncPaths = true,
                EnableStrictPathValidation = false,
                BaseDirectory = @"C:\WebApp\Content"
            };

            Assert.Multiple(() =>
            {
                Assert.That(options.MaxInputSizeBytes, Is.EqualTo(5 * 1024 * 1024));
                Assert.That(options.MaxImportDepth, Is.EqualTo(50));
                Assert.That(options.MaxPathLength, Is.EqualTo(2048));
                Assert.That(options.AllowAbsolutePaths, Is.True);
                Assert.That(options.AllowUncPaths, Is.True);
                Assert.That(options.EnableStrictPathValidation, Is.False);
                Assert.That(options.BaseDirectory, Is.EqualTo(@"C:\WebApp\Content"));
            });
        }
    }
}
