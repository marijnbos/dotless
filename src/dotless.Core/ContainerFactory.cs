using System;
using System.Collections.Generic;
using dotless.Core.Cache;
using dotless.Core.configuration;
using dotless.Core.Importers;
using dotless.Core.Input;
using dotless.Core.Loggers;
using dotless.Core.Parameters;
using dotless.Core.Plugins;
using dotless.Core.Stylizers;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace dotless.Core
{
    public class ContainerFactory
    {
        protected IServiceCollection Container { get; set; }

        public IServiceProvider GetContainer(DotlessConfiguration configuration, bool useHost = false)
        {
            if (useHost)
            {
                var host = Host.CreateDefaultBuilder()
                    .ConfigureServices(services =>
                    {
                        RegisterServices(services, configuration);
                    })
                    .Build();

                // Return the host’s service provider
                return host.Services;
            }
            else
            {
                var services = GetServices(configuration);

                // Build manually with validation enabled
                return services.BuildServiceProvider(new ServiceProviderOptions
                {
                    ValidateOnBuild = true,
                    ValidateScopes = true
                });
            }
        }

        public IServiceCollection GetServices(DotlessConfiguration configuration)
        {
            var services = new ServiceCollection();
            RegisterServices(services, configuration);
            return services;
        }

        protected virtual void RegisterServices(IServiceCollection services, DotlessConfiguration configuration)
        {
            if (!configuration.Web)
                RegisterLocalServices(services);

            RegisterCoreServices(services, configuration);
            OverrideServices(services, configuration);
        }

        protected virtual void OverrideServices(IServiceCollection services, DotlessConfiguration configuration)
        {
            if (configuration.Logger != null)
                services.AddSingleton(typeof(ILogger), configuration.Logger);

            if (configuration.LoggerInstance != null)
                services.AddSingleton(typeof(ILogger), configuration.LoggerInstance);
        }

        protected virtual void RegisterLocalServices(IServiceCollection services)
        {
            services.AddSingleton<ICache, InMemoryCache>();
            services.AddSingleton<IParameterSource, ConsoleArgumentParameterSource>();
            services.AddSingleton<ILogger, ConsoleLogger>();
            services.AddSingleton<IPathResolver, RelativePathResolver>();
        }

        protected virtual void RegisterCoreServices(IServiceCollection services, DotlessConfiguration configuration)
        {
            services.AddSingleton(configuration);
            services.AddSingleton<IStylizer, PlainStylizer>();

            services.AddTransient<IImporter, Importer>();
            services.AddTransient<Parser.Parser>();
            services.AddTransient<ILessEngine, LessEngine>();

            if (configuration.CacheEnabled)
                services.Decorate<ILessEngine, CacheDecorator>();

            if (!configuration.DisableParameters)
                services.Decorate<ILessEngine, ParameterDecorator>();

            services.AddSingleton<IEnumerable<IPluginConfigurator>>(configuration.Plugins);
            services.AddSingleton(typeof(IFileReader), configuration.LessSource);
        }
    }
}
