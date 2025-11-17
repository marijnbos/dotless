using System.Web;

namespace dotless.Core.Abstractions
{
    public class Http : IHttp
    {
        private HttpContextWrapper _context;

        public HttpContextBase Context
        {
            get
            {
                if (_context == null)
                    _context = new HttpContextWrapper(HttpContext.Current);

                return _context;
            }
        }
    }
}
