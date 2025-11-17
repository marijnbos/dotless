using dotless.Core.Abstractions;
using dotless.Core.Cache;
using dotless.Core.configuration;
using dotless.Core.Input;
using dotless.Core.Loggers;
using dotless.Core.Parameters;
using dotless.Core.Response;
using Microsoft.Extensions.DependencyInjection;

namespace dotless.Core
{
    public class AspNetContainerFactory : ContainerFactory
    {
        protected new void RegisterServices(IServiceCollection services, DotlessConfiguration configuration)
        {
            base.RegisterServices(services, configuration);

            RegisterParameterSource(services, configuration);

            RegisterWebServices(services, configuration);
        }

        protected virtual void RegisterParameterSource(IServiceCollection services, DotlessConfiguration configuration)
        {
            services.AddTransient<IParameterSource, NullParameterSource>();
        }

        private void RegisterWebServices(IServiceCollection services, DotlessConfiguration configuration)
        {
            services.AddTransient<IClock, Clock>();
            services.AddTransient<IHttp, Http>();
            services.AddTransient<HandlerImpl>();

            if (configuration.CacheEnabled)
                services.AddTransient<IResponse, CachedCssResponse>();
            else
                services.AddTransient<IResponse, CssResponse>();


            services.AddTransient<ICache, HttpCache>();
            services.AddTransient<ILogger, AspResponseLogger>();

            if (configuration.MapPathsToWeb)
                services.AddTransient<IPathResolver, AspServerPathResolver>();
            else
                services.AddTransient<IPathResolver, AspRelativePathResolver>();
        }
    }
}
