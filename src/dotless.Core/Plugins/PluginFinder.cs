using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;

namespace dotless.Core.Plugins
{
    public static class PluginFinder
    {
        /// <summary>
        ///     Gets a plugins name
        /// </summary>
        public static string GetName(this IPlugin plugin)
        {
            return GetName(plugin.GetType());
        }

        /// <summary>
        ///     Gets a plugins description
        /// </summary>
        public static string GetDescription(this IPlugin plugin)
        {
            return GetName(plugin.GetType());
        }

        /// <summary>
        ///     Gets a plugins description from its type
        /// </summary>
        public static string GetDescription(Type pluginType)
        {
            var description = pluginType
                .GetCustomAttributes(typeof(DescriptionAttribute), true)
                .FirstOrDefault() as DescriptionAttribute;

            if (description != null)
                return description.Description;
            return "No Description";
        }

        /// <summary>
        ///     Gets a plugins name from its type
        /// </summary>
        public static string GetName(Type pluginType)
        {
            var name = pluginType
                .GetCustomAttributes(typeof(DisplayNameAttribute), true)
                .FirstOrDefault() as DisplayNameAttribute;

            if (name != null)
                return name.DisplayName;
            return pluginType.Name;
        }

        /// <summary>
        ///     Gets plugin configurators for all plugins, optionally scanning referenced assemblies and
        ///     a plugins folder underneath the executing assembly
        /// </summary>
        /// <param name="scanPluginsFolder">Look for a plugins folder and if exists, load plugins from it</param>
        /// <returns></returns>
        public static IEnumerable<IPluginConfigurator> GetConfigurators(bool scanPluginsFolder)
        {
            var pluginConfigurators = new List<IEnumerable<IPluginConfigurator>>();

            pluginConfigurators.Add(GetConfigurators(Assembly.GetAssembly(typeof(PluginFinder))));

            if (scanPluginsFolder)
            {
                var assemblyLocation = Assembly.GetEntryAssembly().Location;
                var pluginsFolder = Path.Combine(Path.GetDirectoryName(assemblyLocation), "plugins");

                if (Directory.Exists(pluginsFolder))
                {
                    var pluginsFolderDirectoryInfo = new DirectoryInfo(pluginsFolder);
                    foreach (var pluginAssembly in pluginsFolderDirectoryInfo.GetFiles("*.dll"))
                        pluginConfigurators.Add(GetConfigurators(Assembly.LoadFile(pluginAssembly.FullName)));
                }
            }

            return pluginConfigurators.Aggregate((group1, group2) => group1.Union(group2));
        }

        /// <summary>
        ///     Gets plugin configurators for every plugin in an assembly
        /// </summary>
        /// <param name="assembly"></param>
        /// <returns></returns>
        public static IEnumerable<IPluginConfigurator> GetConfigurators(Assembly assembly)
        {
            var types = assembly.GetTypes().Where(type => !type.IsAbstract && !type.IsGenericType && !type.IsInterface);

            var pluginConfigurators = types
                .Where(type => typeof(IPluginConfigurator).IsAssignableFrom(type))
                .Select(type => (IPluginConfigurator)type.GetConstructor(new Type[] { }).Invoke(new object[] { }));

            var pluginsConfigurated = pluginConfigurators.Select(pluginConfigurator => pluginConfigurator.Configurates);

            var genericPluginConfiguratorType = typeof(GenericPluginConfigurator<>);

            var plugins = types
                .Where(type => typeof(IPlugin).IsAssignableFrom(type))
                .Where(type => !pluginsConfigurated.Contains(type))
                .Select(type =>
                    (IPluginConfigurator)Activator.CreateInstance(genericPluginConfiguratorType.MakeGenericType(type)));

            return plugins.Union(pluginConfigurators);
        }
    }
}
