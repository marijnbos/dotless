namespace dotless.Core.Test.Specs.Functions
{
    public class DefaultFixture : SpecFixtureBase
    {
        [Test]
        public void DefaultFunctionInRuleResultsInText()
        {
            AssertLessUnchanged("rule: default();");
        }
    }
}
