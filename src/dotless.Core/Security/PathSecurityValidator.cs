using System;
using System.IO;
using System.Text.RegularExpressions;

namespace dotless.Core.Security
{
    /// <summary>
    /// Provides security validation for file paths to prevent path traversal attacks.
    /// </summary>
    public static class PathSecurityValidator
    {
        /// <summary>
        /// Maximum allowed path length to prevent buffer overflow attacks.
        /// </summary>
        public const int MaxPathLength = 4096;

        /// <summary>
        /// Maximum allowed depth of path segments to prevent deeply nested path attacks.
        /// </summary>
        public const int MaxPathDepth = 50;

        /// <summary>
        /// Regex pattern for detecting URL-encoded traversal sequences.
        /// </summary>
        private static readonly Regex UrlEncodedTraversalPattern = new Regex(
            @"(%2e%2e|%2e%2e%2f|%2e%2e%5c|%252e%252e|\.%2e|%2e\.|\.\.%2f|\.\.%5c)",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        /// <summary>
        /// Regex pattern for detecting UNC paths.
        /// </summary>
        private static readonly Regex UncPathPattern = new Regex(
            @"^(\\\\|//)",
            RegexOptions.Compiled);

        /// <summary>
        /// Regex pattern for detecting Windows drive letters.
        /// </summary>
        private static readonly Regex DriveLetterPattern = new Regex(
            @"^[a-zA-Z]:",
            RegexOptions.Compiled);

        /// <summary>
        /// Regex pattern for detecting null bytes.
        /// </summary>
        private static readonly Regex NullBytePattern = new Regex(
            @"(%00|\x00)",
            RegexOptions.Compiled);

        /// <summary>
        /// Validates that a path is safe and does not contain traversal attacks.
        /// </summary>
        /// <param name="path">The path to validate.</param>
        /// <param name="allowAbsolutePaths">Whether to allow absolute paths.</param>
        /// <returns>True if the path is safe; otherwise, false.</returns>
        public static bool IsPathSafe(string path, bool allowAbsolutePaths = false)
        {
            if (string.IsNullOrWhiteSpace(path))
                return false;

            // Check for maximum path length
            if (path.Length > MaxPathLength)
                return false;

            // Check for null bytes (path truncation attacks)
            if (NullBytePattern.IsMatch(path))
                return false;

            // Check for URL-encoded traversal sequences
            if (UrlEncodedTraversalPattern.IsMatch(path))
                return false;

            // Normalize the path separators for consistent checking
            var normalizedPath = path.Replace('\\', '/');

            // Check for UNC paths (network paths)
            if (UncPathPattern.IsMatch(path))
                return false;

            // Check for absolute paths (drive letters on Windows)
            if (!allowAbsolutePaths && DriveLetterPattern.IsMatch(path))
                return false;

            // Check for path depth
            var segments = normalizedPath.Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries);
            if (segments.Length > MaxPathDepth)
                return false;

            return true;
        }

        /// <summary>
        /// Validates that a resolved path is within the allowed base directory.
        /// </summary>
        /// <param name="resolvedPath">The fully resolved path.</param>
        /// <param name="baseDirectory">The base directory that the path must be within.</param>
        /// <returns>True if the path is within the base directory; otherwise, false.</returns>
        public static bool IsPathWithinBase(string resolvedPath, string baseDirectory)
        {
            if (string.IsNullOrWhiteSpace(resolvedPath) || string.IsNullOrWhiteSpace(baseDirectory))
                return false;

            try
            {
                // Canonicalize both paths
                var canonicalResolved = Path.GetFullPath(resolvedPath).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                var canonicalBase = Path.GetFullPath(baseDirectory).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

                // Check if the resolved path starts with the base directory
                return canonicalResolved.StartsWith(canonicalBase + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)
                    || canonicalResolved.Equals(canonicalBase, StringComparison.OrdinalIgnoreCase);
            }
            catch (Exception)
            {
                // If path operations fail, consider the path unsafe
                return false;
            }
        }

        /// <summary>
        /// Sanitizes a path by removing dangerous sequences while preserving legitimate path structure.
        /// </summary>
        /// <param name="path">The path to sanitize.</param>
        /// <returns>The sanitized path.</returns>
        public static string SanitizePath(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                return string.Empty;

            // Remove null bytes
            path = NullBytePattern.Replace(path, string.Empty);

            // Decode URL-encoded sequences and normalize
            try
            {
                path = Uri.UnescapeDataString(path);
            }
            catch
            {
                // If decoding fails, continue with original path
            }

            // Normalize path separators
            path = path.Replace('\\', '/');

            // Limit path length
            if (path.Length > MaxPathLength)
                path = path.Substring(0, MaxPathLength);

            return path;
        }

        /// <summary>
        /// Validates a path and throws a SecurityException if it's unsafe.
        /// </summary>
        /// <param name="path">The path to validate.</param>
        /// <param name="allowAbsolutePaths">Whether to allow absolute paths.</param>
        /// <exception cref="PathTraversalException">Thrown when the path contains traversal attacks.</exception>
        public static void ValidatePathOrThrow(string path, bool allowAbsolutePaths = false)
        {
            if (!IsPathSafe(path, allowAbsolutePaths))
            {
                throw new PathTraversalException($"The path '{path}' contains potentially dangerous sequences.");
            }
        }

        /// <summary>
        /// Validates that a resolved path is within the base directory and throws if not.
        /// </summary>
        /// <param name="resolvedPath">The fully resolved path.</param>
        /// <param name="baseDirectory">The base directory that the path must be within.</param>
        /// <exception cref="PathTraversalException">Thrown when the path escapes the base directory.</exception>
        public static void ValidatePathWithinBaseOrThrow(string resolvedPath, string baseDirectory)
        {
            if (!IsPathWithinBase(resolvedPath, baseDirectory))
            {
                throw new PathTraversalException($"The resolved path '{resolvedPath}' escapes the allowed base directory '{baseDirectory}'.");
            }
        }
    }
}
