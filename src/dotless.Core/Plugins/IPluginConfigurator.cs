using System;
using System.Collections.Generic;

namespace dotless.Core.Plugins
{
    public interface IPluginConfigurator
    {
        string Name { get; }

        string Description { get; }

        Type Configurates { get; }
        IPlugin CreatePlugin();

        IEnumerable<IPluginParameter> GetParameters();

        void SetParameterValues(IEnumerable<IPluginParameter> parameters);
    }
}
