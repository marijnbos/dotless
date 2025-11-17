using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace dotless.Core.Plugins
{
    public class GenericPluginConfigurator<T> : IPluginConfigurator where T : IPlugin
    {
        private Func<IPlugin> _pluginCreator;

        public string Name
        {
            get => PluginFinder.GetName(typeof(T));
        }

        public string Description
        {
            get => PluginFinder.GetDescription(typeof(T));
        }

        public Type Configurates
        {
            get => typeof(T);
        }

        public void SetParameterValues(IEnumerable<IPluginParameter> pluginParameters)
        {
            ConstructorInfo defaultConstructor;
            ConstructorInfo parameterConstructor;
            GetConstructorInfos(out parameterConstructor, out defaultConstructor);

            if (pluginParameters == null || pluginParameters.Count() == 0 ||
                pluginParameters.All(parameter => parameter.Value == null))
            {
                if (defaultConstructor == null)
                    throw new Exception("No parameters provided but no default constructor");
                _pluginCreator = () => (T)defaultConstructor.Invoke(new object[] { });
            }
            else
            {
                var constructorArguments = parameterConstructor.GetParameters()
                    .OrderBy(parameter => parameter.Position)
                    .Select(parameter =>
                    {
                        var p = pluginParameters.FirstOrDefault(pluginParameter =>
                            pluginParameter.Name == parameter.Name);
                        if (p == null)
                        {
                            if (parameter.ParameterType.IsValueType)
                                return Activator.CreateInstance(parameter.ParameterType);
                            return null;
                        }

                        return p.Value;
                    })
                    .ToArray();

                _pluginCreator = () => (T)parameterConstructor.Invoke(constructorArguments);
            }
        }

        public IPlugin CreatePlugin()
        {
            if (_pluginCreator == null) SetParameterValues(null);

            return _pluginCreator();
        }

        public IEnumerable<IPluginParameter> GetParameters()
        {
            ConstructorInfo defaultConstructor;
            ConstructorInfo parameterConstructor;
            GetConstructorInfos(out parameterConstructor, out defaultConstructor);
            if (parameterConstructor == null) return new List<IPluginParameter>();

            return parameterConstructor.GetParameters().Select(parameter => (IPluginParameter)new PluginParameter(
                parameter.Name, parameter.ParameterType, defaultConstructor == null)).ToList();
        }

        private void GetConstructorInfos(out ConstructorInfo parameterConstructor,
            out ConstructorInfo defaultConstructor)
        {
            var constructors = typeof(T).GetConstructors()
                .Where(constructorInfo => constructorInfo.IsPublic && !constructorInfo.IsStatic).ToList();

            if (constructors.Count > 2 || constructors.Count == 0)
                throw new Exception(
                    "Generic plugin configurator doesn't support less than 1 or more than 2 constructors. Add your own IPluginConfigurator to the assembly.");

            if (constructors.Count == 2)
            {
                if (constructors[0].GetParameters().Length == 0)
                {
                    defaultConstructor = constructors[0];
                    parameterConstructor = constructors[1];
                }
                else if (constructors[1].GetParameters().Length == 0)
                {
                    defaultConstructor = constructors[1];
                    parameterConstructor = constructors[0];
                }
                else
                {
                    throw new Exception(
                        "Generic plugin configurator only supports 1 parameterless constructor and 1 with parameters. Add your own IPluginConfigurator to the assembly.");
                }
            }
            else
            {
                if (constructors[0].GetParameters().Length == 0)
                {
                    defaultConstructor = constructors[0];
                    parameterConstructor = null;
                }
                else
                {
                    defaultConstructor = null;
                    parameterConstructor = constructors[0];
                }
            }
        }

        private class ConstructorParameterSet
        {
            public ParameterInfo[] Parameter { get; set; }
            public int Count { get; set; }
        }
    }
}
