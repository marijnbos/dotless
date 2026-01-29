using System;
using System.IO;
using System.Web;
using dotless.Core.Security;

namespace dotless.Core.Input
{
    /// <summary>
    /// Resolves paths using ASP.NET Server.MapPath with security validation.
    /// </summary>
    public class AspServerPathResolver : IPathResolver
    {
        private readonly SecurityOptions _securityOptions;
        private string _cachedBaseDirectory;

        /// <summary>
        /// Initializes a new instance of the <see cref="AspServerPathResolver"/> class.
        /// </summary>
        public AspServerPathResolver() : this(SecurityOptions.Default)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AspServerPathResolver"/> class with custom security options.
        /// </summary>
        /// <param name="securityOptions">The security options to use.</param>
        public AspServerPathResolver(SecurityOptions securityOptions)
        {
            _securityOptions = securityOptions ?? SecurityOptions.Default;
        }

        /// <summary>
        /// Gets the base directory for the current request.
        /// </summary>
        protected virtual string GetBaseDirectory()
        {
            if (_cachedBaseDirectory != null)
                return _cachedBaseDirectory;

            var context = HttpContext.Current;
            if (context != null)
            {
                // Use the application's physical path as the base
                _cachedBaseDirectory = context.Server.MapPath("~/");
            }
            else
            {
                _cachedBaseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            }

            return _cachedBaseDirectory;
        }

        /// <summary>
        /// Gets the full path for the specified file, with security validation.
        /// </summary>
        /// <param name="path">The relative or virtual path.</param>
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

            var context = HttpContext.Current;
            if (context == null)
                throw new InvalidOperationException("HttpContext.Current is not available.");

            // Use Server.MapPath to resolve the path
            var resolvedPath = context.Server.MapPath(path);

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
