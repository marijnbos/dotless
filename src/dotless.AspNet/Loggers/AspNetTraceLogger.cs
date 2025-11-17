using dotless.Core.Abstractions;

namespace dotless.Core.Loggers
{
    public class AspNetTraceLogger : Logger
    {
        private readonly IHttp http;

        public AspNetTraceLogger(LogLevel level, IHttp http) : base(level)
        {
            this.http = http;
        }

        protected override void Log(string message)
        {
            http.Context.Trace.Write(message);
        }
    }
}
