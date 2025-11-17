using System;
using System.Collections.Generic;

namespace dotless.Core.Plugins
{
    public interface IFunctionPlugin : IPlugin
    {
        Dictionary<string, Type> GetFunctions();
    }
}
