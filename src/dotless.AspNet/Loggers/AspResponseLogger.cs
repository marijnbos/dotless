using System.Web;
using dotless.Core.configuration;
using dotless.Core.Response;

namespace dotless.Core.Loggers
{
    public class AspResponseLogger : Logger
    {
        public AspResponseLogger(DotlessConfiguration config, IResponse response)
            : this(config.LogLevel, response)
        {
        }

        public AspResponseLogger(LogLevel level, IResponse response) : base(level)
        {
            Response = response;
        }

        public IResponse Response { get; set; }

        protected override void Log(string message)
        {
            if (HttpContext.Current.Request.IsLocal) Response.WriteCss(message);
        }
    }
}
