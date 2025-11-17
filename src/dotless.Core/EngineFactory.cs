using dotless.Core.configuration;
using Microsoft.Extensions.DependencyInjection;

namespace dotless.Core
{
    public class EngineFactory
    {
        public EngineFactory(DotlessConfiguration configuration)
        {
            Configuration = configuration;
        }

        public EngineFactory() : this(DotlessConfiguration.GetDefault())
        {
        }

        public DotlessConfiguration Configuration { get; set; }

        public ILessEngine GetEngine()
        {
            return GetEngine(new ContainerFactory());
        }

        public ILessEngine GetEngine(ContainerFactory containerFactory)
        {
            var container = containerFactory.GetContainer(Configuration);
            return container.GetRequiredService<ILessEngine>();
        }
    }
}
