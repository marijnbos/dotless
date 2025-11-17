using System.IO;
using System.Web;

namespace dotless.Core.Input
{
    public class AspRelativePathResolver : IPathResolver
    {
        public string GetFullPath(string path)
        {
            path = path.Replace('/', Path.DirectorySeparatorChar);
            return Path.Combine(HttpContext.Current.Request.PhysicalPath, path);
        }
    }
}
