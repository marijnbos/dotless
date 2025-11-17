namespace dotless.Core.Loggers
{
    public class NullLogger : Logger
    {
        public NullLogger(LogLevel level) : base(level)
        {
        }

        public static NullLogger Instance { get; } = new NullLogger(LogLevel.Warn);

        protected override void Log(string message)
        {
            //Swallow
        }
    }
}
