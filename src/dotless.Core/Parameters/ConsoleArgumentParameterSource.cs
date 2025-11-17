using System.Collections.Generic;

namespace dotless.Core.Parameters
{
    public class ConsoleArgumentParameterSource : IParameterSource
    {
        public static IDictionary<string, string> ConsoleArguments = new Dictionary<string, string>();

        public IDictionary<string, string> GetParameters()
        {
            return ConsoleArguments;
        }
    }
}
