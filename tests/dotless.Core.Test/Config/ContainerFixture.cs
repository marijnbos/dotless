using System.Linq;
using dotless.Core.configuration;
using dotless.Core.Importers;
using Microsoft.Extensions.DependencyInjection;

namespace dotless.Core.Test.Config
{
    public class ContainerFixture
    {
        /// <summary>
        ///     To ensure https://github.com/dotless/dotless/issues/555 is fixed
        /// </summary>
        [Test]
        public void Components_Are_Correct_Registerd_To_Suppress_Import_Error()
        {
            var factory = new ContainerFactory();
            var services = factory.GetServices(DotlessConfiguration.GetDefault());

            var lessEngineDescriptor = services.FirstOrDefault(s => s.ServiceType == typeof(ILessEngine));
            var importerDescriptor = services.FirstOrDefault(s => s.ServiceType == typeof(IImporter));
            var parserDescriptor = services.FirstOrDefault(s => s.ServiceType == typeof(Parser.Parser));

            Assert.That(lessEngineDescriptor, Is.Not.Null);
            Assert.That(importerDescriptor, Is.Not.Null);
            Assert.That(parserDescriptor, Is.Not.Null);

            Assert.That(ServiceLifetime.Transient, Is.EqualTo(lessEngineDescriptor.Lifetime));
            Assert.That(lessEngineDescriptor.Lifetime, Is.EqualTo(importerDescriptor.Lifetime));
            Assert.That(lessEngineDescriptor.Lifetime, Is.EqualTo(importerDescriptor.Lifetime));
        }
    }
}
