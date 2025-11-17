using System.Collections.Generic;

namespace dotless.Core.Cache
{
    public interface ICache
    {
        void Insert(string cacheKey, IEnumerable<string> fileDependancies, string css);
        bool Exists(string cacheKey);
        string Retrieve(string cacheKey);
    }
}
