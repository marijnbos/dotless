using dotless.Core.Parser.Infrastructure;
using dotless.Core.Test.Plugins;

namespace dotless.Core.Test.Unit
{
    [TestFixture]
    public class EnvFixture
    {
        [Test]
        public void RegisteringSingleFunctionInDifferentEnvironmentsWorks()
        {
            var env = new Env();
            env.AddPlugin(new TestPlugin1());

            Assert.DoesNotThrow(() =>
            {
                var newEnv = new Env();
                newEnv.AddPlugin(new TestPlugin1());
            });
        }
    }
}
