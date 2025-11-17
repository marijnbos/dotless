using System.Collections.Generic;
using dotless.Core.Parser.Infrastructure;
using dotless.Core.Parser.Tree;
using dotless.Core.Plugins;

namespace dotless.Core.Test.Plugins
{
    public class ColorSpinPluginFixture : SpecFixtureBase
    {
        protected List<Color> Colors;
        protected Ruleset Tree { get; set; }
        protected ColorSpinPlugin Plugin { get; set; }

        [SetUp]
        public void Setup()
        {
            DefaultEnv = () =>
            {
                var env = new Env(null);
                env.AddPlugin(new ColorSpinPlugin(60));
                return env;
            };
        }

        [Test]
        public void ColorIsRotated60Degrees()
        {
            AssertExpression("#646400", "#640000");
            AssertExpression("#00c8c8", "#00c800");
        }

        [Test]
        public void ExpressionIsRotatedAfterEvaluation()
        {
            AssertExpression("#00c864", "#640000 + #00c800");
        }
    }
}
