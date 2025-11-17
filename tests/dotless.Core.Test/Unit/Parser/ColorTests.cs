using dotless.Core.Parser.Tree;

namespace dotless.Core.Test.Unit.Parser
{
    using Color = Color;

    public class ColorTests
    {
        [Test]
        public void Color_ConstructedFromHexString_RgbValuesDoNotThrow()
        {
            var color = new Color("#ff0000");
            Assert.Equals(255, color.R);
            Assert.Equals(0, color.G);
            Assert.Equals(0, color.B);
        }
    }
}
