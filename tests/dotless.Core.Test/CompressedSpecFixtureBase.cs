using dotless.Core.Parser.Infrastructure;

namespace dotless.Core.Test.Specs.Compression
{
    public class CompressedSpecFixtureBase : SpecFixtureBase
    {
        [SetUp]
        public void Setup()
        {
            DefaultEnv = () => new Env(DefaultParser()) { Compress = true };
        }
    }
}
