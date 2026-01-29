using System;
using System.IO;
using dotless.Core.Security;

namespace dotless.Core.Input
{
    /// <summary>
    /// A secure file reader that validates paths before reading to prevent path traversal attacks.
    /// </summary>
    public class SecureFileReader : IFileReader
    {
        private readonly IFileReader _innerReader;
        private readonly SecurityOptions _securityOptions;
        private readonly string? _baseDirectory;

        /// <summary>
        /// Initializes a new instance of the <see cref="SecureFileReader"/> class.
        /// </summary>
        public SecureFileReader()
            : this(new FileReader(), SecurityOptions.Default, null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SecureFileReader"/> class with a custom inner reader.
        /// </summary>
        /// <param name="innerReader">The inner file reader to wrap.</param>
        public SecureFileReader(IFileReader innerReader)
            : this(innerReader, SecurityOptions.Default, null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SecureFileReader"/> class with custom security options.
        /// </summary>
        /// <param name="innerReader">The inner file reader to wrap.</param>
        /// <param name="securityOptions">The security options to use.</param>
        /// <param name="baseDirectory">The base directory for path validation.</param>
        public SecureFileReader(IFileReader innerReader, SecurityOptions securityOptions, string? baseDirectory)
        {
            _innerReader = innerReader ?? throw new ArgumentNullException(nameof(innerReader));
            _securityOptions = securityOptions ?? SecurityOptions.Default;
            _baseDirectory = baseDirectory ?? securityOptions.BaseDirectory;
        }

        /// <summary>
        /// Gets or sets the path resolver.
        /// </summary>
        public IPathResolver PathResolver
        {
            get => (_innerReader as FileReader)?.PathResolver ?? new RelativePathResolver();
            set
            {
                if (_innerReader is FileReader fileReader)
                    fileReader.PathResolver = value;
            }
        }

        /// <inheritdoc />
        public bool UseCacheDependencies => _innerReader.UseCacheDependencies;

        /// <inheritdoc />
        public byte[] GetBinaryFileContents(string fileName)
        {
            ValidatePath(fileName);
            var contents = _innerReader.GetBinaryFileContents(fileName);
            ValidateContentSize(contents?.Length ?? 0);
            return contents;
        }

        /// <inheritdoc />
        public string GetFileContents(string fileName)
        {
            ValidatePath(fileName);
            var contents = _innerReader.GetFileContents(fileName);
            ValidateContentSize(contents?.Length ?? 0);
            return contents;
        }

        /// <inheritdoc />
        public bool DoesFileExist(string fileName)
        {
            try
            {
                ValidatePath(fileName);
                return _innerReader.DoesFileExist(fileName);
            }
            catch (PathTraversalException)
            {
                // If path validation fails, the file effectively doesn't exist for security purposes
                return false;
            }
        }

        private void ValidatePath(string path)
        {
            if (!_securityOptions.EnableStrictPathValidation)
                return;

            // Validate basic path safety
            PathSecurityValidator.ValidatePathOrThrow(path, _securityOptions.AllowAbsolutePaths);

            // If we have a base directory, validate containment
            if (!string.IsNullOrWhiteSpace(_baseDirectory))
            {
                string resolvedPath;
                try
                {
                    resolvedPath = Path.GetFullPath(path);
                }
                catch (Exception ex)
                {
                    throw new PathTraversalException($"Failed to resolve path '{path}'.", ex);
                }

                PathSecurityValidator.ValidatePathWithinBaseOrThrow(resolvedPath, _baseDirectory);
            }
        }

        private void ValidateContentSize(long size)
        {
            if (size > _securityOptions.MaxInputSizeBytes)
            {
                throw new InvalidOperationException(
                    $"File size ({size} bytes) exceeds maximum allowed size ({_securityOptions.MaxInputSizeBytes} bytes).");
            }
        }
    }
}
