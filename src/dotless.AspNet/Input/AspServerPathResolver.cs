using System.Web;

namespace dotless.Core.Input
{
    public class AspServerPathResolver : IPathResolver
    {
        public string GetFullPath(string path)
        {
            return HttpContext.Current.Server.MapPath(path);
        }
    }
}
