using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using dotless.Core.Cache;
using dotless.Core.Loggers;

namespace dotless.Core
{
    public class CacheDecorator : ILessEngine
    {
        public readonly ICache Cache;
        public readonly ILessEngine Underlying;

        public CacheDecorator(ILessEngine underlying, ICache cache) : this(underlying, cache, NullLogger.Instance)
        {
        }

        public CacheDecorator(ILessEngine underlying, ICache cache, ILogger logger)
        {
            Underlying = underlying;
            Cache = cache;
            Logger = logger;
        }

        public ILogger Logger { get; set; }

        public string TransformToCss(string source, string fileName)
        {
            //Compute Cache Key
            var hash = ComputeContentHash(source);
            var cacheKey = fileName + hash;
            if (!Cache.Exists(cacheKey))
            {
                Logger.Debug(string.Format("Inserting cache entry for {0}", cacheKey));

                var css = Underlying.TransformToCss(source, fileName);
                var dependancies = new[] { fileName }.Concat(GetImports());

                Cache.Insert(cacheKey, dependancies, css);

                return css;
            }

            Logger.Debug(string.Format("Retrieving cache entry {0}", cacheKey));
            return Cache.Retrieve(cacheKey);
        }

        public IEnumerable<string> GetImports()
        {
            return Underlying.GetImports();
        }

        public void ResetImports()
        {
            Underlying.ResetImports();
        }

        public bool LastTransformationSuccessful
        {
            get => Underlying.LastTransformationSuccessful;
        }

        public string CurrentDirectory
        {
            get => Underlying.CurrentDirectory;
            set => Underlying.CurrentDirectory = value;
        }

        private static string ComputeContentHash(string source)
        {
            // Use SHA256 instead of SHA1 for cryptographic security
            using var sha256 = SHA256.Create();
            var computeHash = sha256.ComputeHash(Encoding.UTF8.GetBytes(source));
            return Convert.ToBase64String(computeHash);
        }
    }
}
