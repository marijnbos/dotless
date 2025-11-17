using System;

namespace dotless.Core.Abstractions
{
    internal class Clock : IClock
    {
        public DateTime GetUtcNow()
        {
            return DateTime.UtcNow;
        }
    }
}
