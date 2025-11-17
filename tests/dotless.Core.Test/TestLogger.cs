using System.Collections.Generic;
using dotless.Core.Loggers;

namespace dotless.Core.Test
{
    public class TestLogger : Logger
    {
        public TestLogger(LogLevel logLevel) : base(logLevel)
        {
            LogMessages = new List<string>();
        }

        public List<string> LogMessages { get; set; }

        protected override void Log(string message)
        {
            LogMessages.Add(message);
        }
    }
}
