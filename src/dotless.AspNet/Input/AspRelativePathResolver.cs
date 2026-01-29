using System;
using System.IO;
using System.Web;
using dotless.Core.Security;

namespace dotless.Core.Input
{
    /// <summary>
    /// Resolves relative paths using ASP.NET request context with security validation.
    /// </summary>
    public class AspRelativePathResolver : IPathResolver
    {
        private readonly SecurityOptions _securityOptions;

        /// <summary>
        /// Initializes a new instance of the <see cref="AspRelativePathResolver"/> class.
        /// </summary>
        public AspRelativePathResolver() : this(SecurityOptions.Default)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AspRelativePathResolver"/> class with custom security options.
        /// </summary>
        /// <param name="securityOptions">The security options to use.</param>
        public AspRelativePathResolver(SecurityOptions securityOptions)
        {
            _securityOptions = securityOptions ?? SecurityOptions.Default;
        }

        /// <summary>
        /// Gets the base directory for path validation.
        /// </summary>
        protected virtual string GetBaseDirectory()
        {
            var context = HttpContext.Current;
            if (context != null)
            {
                return context.Server.MapPath("~/");
            }
            return AppDomain.CurrentDomain.BaseDirectory;
        }

        /// <summary>
        /// Gets the full path for the specified relative path, with security validation.
        /// </summary>
        /// <param name="path">The relative path.</param>
        /// <returns>The full physical path.</returns>
        /// <exception cref="PathTraversalException">Thrown when a path traversal attack is detected.</exception>
        public string GetFullPath(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new ArgumentException("Path cannot be null or empty.", nameof(path));

            // Validate the input path for dangerous patterns
            if (_securityOptions.EnableStrictPathValidation)
            {
                PathSecurityValidator.ValidatePathOrThrow(path, allowAbsolutePaths: false);
            }

            // Normalize path separators
            path = path.Replace('/', Path.DirectorySeparatorChar);

            var context = HttpContext.Current;
            if (context == null)
                throw new InvalidOperationException("HttpContext.Current is not available.");

            var resolvedPath = Path.Combine(context.Request.PhysicalPath, path);

            // Canonicalize the path to resolve any remaining traversal sequences
            resolvedPath = Path.GetFullPath(resolvedPath);

            // Validate that the resolved path is within the application directory
            if (_securityOptions.EnableStrictPathValidation)
            {
                var baseDirectory = GetBaseDirectory();
                PathSecurityValidator.ValidatePathWithinBaseOrThrow(resolvedPath, baseDirectory);
            }

            return resolvedPath;
        }
    }
}
