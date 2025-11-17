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
            Assert.That(color.R, Is.EqualTo(255));
            Assert.That(color.G, Is.EqualTo(0));
            Assert.That(color.B, Is.EqualTo(0));
        }
    }
}
