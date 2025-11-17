namespace dotless.Core.Test.Specs.Functions
{
    public class ArgbFixture : SpecFixtureBase
    {
        [Test]
        public void TestArgb()
        {
            AssertExpression("#ff123456", "argb(#123456)");
            AssertExpression("#00000000", "argb(transparent)");
            AssertExpression("#80ffffff", "argb(alpha(#ffffff, -50))");
        }
    }
}
