using System;
using System.Text.RegularExpressions;
using System.Web;
using dotless.Core.Abstractions;
using dotless.Core.Input;
using dotless.Core.Response;
using dotless.Core.Security;

namespace dotless.Core
{
    /// <summary>
    /// Handles HTTP requests for LESS file compilation with security validation.
    /// </summary>
    public class HandlerImpl
    {
        /// <summary>
        /// Maximum allowed request path length.
        /// </summary>
        private const int MaxRequestPathLength = 2048;

        /// <summary>
        /// Pattern for detecting potentially dangerous path sequences in URLs.
        /// </summary>
        private static readonly Regex DangerousPathPattern = new Regex(
            @"(\.\.|%2e%2e|%252e|\.%2e|%2e\.)",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        /// <summary>
        /// Pattern for valid LESS file paths.
        /// </summary>
        private static readonly Regex ValidLessPathPattern = new Regex(
            @"^[/\\]?[\w\-./\\]+\.less$",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        public readonly ILessEngine Engine;
        public readonly IFileReader FileReader;
        public readonly IHttp Http;
        public readonly IResponse Response;

        public HandlerImpl(IHttp http, IResponse response, ILessEngine engine, IFileReader fileReader)
        {
            Http = http ?? throw new ArgumentNullException(nameof(http));
            Response = response ?? throw new ArgumentNullException(nameof(response));
            Engine = engine ?? throw new ArgumentNullException(nameof(engine));
            FileReader = fileReader ?? throw new ArgumentNullException(nameof(fileReader));
        }

        /// <summary>
        /// Executes the handler to compile and return the LESS file.
        /// </summary>
        /// <exception cref="HttpException">Thrown when the request path is invalid or contains dangerous sequences.</exception>
        public void Execute()
        {
            var requestUrl = Http.Context.Request.Url;
            var localPath = requestUrl?.LocalPath;

            // Validate the request path
            ValidateRequestPath(localPath);

            var source = FileReader.GetFileContents(localPath);

            // Validate source content size
            ValidateSourceSize(source);

            Response.WriteHeaders();
            Response.WriteCss(Engine.TransformToCss(source, localPath));
        }

        /// <summary>
        /// Validates the request path for security issues.
        /// </summary>
        /// <param name="localPath">The local path from the request URL.</param>
        /// <exception cref="HttpException">Thrown when the path is invalid or contains dangerous sequences.</exception>
        private void ValidateRequestPath(string localPath)
        {
            // Check for null or empty path
            if (string.IsNullOrWhiteSpace(localPath))
            {
                throw new HttpException(400, "Invalid request: empty path.");
            }

            // Check path length
            if (localPath.Length > MaxRequestPathLength)
            {
                throw new HttpException(414, "Request path too long.");
            }

            // Check for dangerous path sequences (path traversal attempts)
            if (DangerousPathPattern.IsMatch(localPath))
            {
                throw new HttpException(400, "Invalid request: path contains dangerous sequences.");
            }

            // Validate path ends with .less extension
            if (!localPath.EndsWith(".less", StringComparison.OrdinalIgnoreCase))
            {
                throw new HttpException(400, "Invalid request: only .less files are allowed.");
            }

            // Additional validation using PathSecurityValidator
            if (!PathSecurityValidator.IsPathSafe(localPath, allowAbsolutePaths: false))
            {
                throw new HttpException(400, "Invalid request: path failed security validation.");
            }
        }

        /// <summary>
        /// Validates the source content size to prevent DoS attacks.
        /// </summary>
        /// <param name="source">The source content.</param>
        private void ValidateSourceSize(string source)
        {
            if (source == null)
                return;

            // Default max size of 10MB for LESS source
            const long maxSourceSize = 10 * 1024 * 1024;
            if (source.Length > maxSourceSize)
            {
                throw new HttpException(413, "Request entity too large: LESS source exceeds maximum allowed size.");
            }
        }
    }
}
