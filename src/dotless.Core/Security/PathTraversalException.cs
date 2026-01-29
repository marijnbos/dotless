using System;

namespace dotless.Core.Security
{
    /// <summary>
    /// Exception thrown when a path traversal attack is detected.
    /// </summary>
    [Serializable]
    public class PathTraversalException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PathTraversalException"/> class.
        /// </summary>
        public PathTraversalException()
            : base("A path traversal attack was detected.")
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PathTraversalException"/> class with a specified error message.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        public PathTraversalException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PathTraversalException"/> class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        /// <param name="innerException">The exception that is the cause of the current exception.</param>
        public PathTraversalException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
