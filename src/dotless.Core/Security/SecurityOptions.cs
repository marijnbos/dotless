namespace dotless.Core.Security
{
    /// <summary>
    /// Configuration options for security-related settings.
    /// </summary>
    public class SecurityOptions
    {
        /// <summary>
        /// Gets or sets the maximum allowed input size in bytes. Default is 10 MB.
        /// </summary>
        public long MaxInputSizeBytes { get; set; } = 10 * 1024 * 1024;

        /// <summary>
        /// Gets or sets the maximum depth of nested imports. Default is 100.
        /// </summary>
        public int MaxImportDepth { get; set; } = 100;

        /// <summary>
        /// Gets or sets the maximum path length. Default is 4096.
        /// </summary>
        public int MaxPathLength { get; set; } = 4096;

        /// <summary>
        /// Gets or sets whether to allow absolute paths in imports. Default is false.
        /// </summary>
        public bool AllowAbsolutePaths { get; set; } = false;

        /// <summary>
        /// Gets or sets whether to allow UNC paths. Default is false.
        /// </summary>
        public bool AllowUncPaths { get; set; } = false;

        /// <summary>
        /// Gets or sets the base directory for path validation. 
        /// When set, all resolved paths must be within this directory.
        /// </summary>
        public string? BaseDirectory { get; set; }

        /// <summary>
        /// Gets or sets whether to enable strict path validation. Default is true.
        /// </summary>
        public bool EnableStrictPathValidation { get; set; } = true;

        /// <summary>
        /// Gets the default security options.
        /// </summary>
        public static SecurityOptions Default => new SecurityOptions();

        /// <summary>
        /// Gets relaxed security options for development environments.
        /// </summary>
        public static SecurityOptions Development => new SecurityOptions
        {
            AllowAbsolutePaths = true,
            EnableStrictPathValidation = false
        };
    }
}
