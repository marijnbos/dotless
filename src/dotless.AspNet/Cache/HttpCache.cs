using System.Collections.Generic;
using System.Linq;
using System.Web.Caching;
using dotless.Core.Abstractions;
using dotless.Core.Input;

namespace dotless.Core.Cache
{
    public class HttpCache : ICache
    {
        private readonly IHttp _http;
        private readonly IFileReader _reader;

        public HttpCache(IHttp http, IPathResolver pathResolver, IFileReader reader)
        {
            _http = http;
            PathResolver = pathResolver;
            _reader = reader;
        }

        public IPathResolver PathResolver { get; set; }

        public void Insert(string cacheKey, IEnumerable<string> fileDependancies, string css)
        {
            var cache = GetCache();

            if (_reader.UseCacheDependencies)
            {
                var fullPaths = fileDependancies.Select(f => PathResolver.GetFullPath(f)).ToArray();

                _http.Context.Response.AddFileDependencies(fullPaths);

                cache.Insert(cacheKey, css, new CacheDependency(fullPaths));
            }
            else
            {
                cache.Insert(cacheKey, css);
            }
        }

        public bool Exists(string filename)
        {
            return Retrieve(filename) != null;
        }

        public string Retrieve(string filename)
        {
            return (string)GetCache()[filename];
        }

        private System.Web.Caching.Cache GetCache()
        {
            return _http.Context.Cache;
        }
    }
}
