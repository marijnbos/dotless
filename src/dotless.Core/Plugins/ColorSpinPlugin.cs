using System.ComponentModel;
using dotless.Core.Parser.Infrastructure.Nodes;
using dotless.Core.Parser.Tree;
using dotless.Core.Utils;

namespace dotless.Core.Plugins
{
    [Description("Automatically spins all colors in a less file")]
    [DisplayName("ColorSpin")]
    public class ColorSpinPlugin : VisitorPlugin
    {
        public ColorSpinPlugin(double spin)
        {
            Spin = spin;
        }

        public double Spin { get; set; }

        public override VisitorPluginType AppliesTo
        {
            get => VisitorPluginType.AfterEvaluation;
        }

        public override Node Execute(Node node, out bool visitDeeper)
        {
            visitDeeper = true;

            var color = node as Color;
            if (color == null) return node;

            var hslColor = HslColor.FromRgbColor(color);
            hslColor.Hue += Spin / 360.0d;
            var newColor = hslColor.ToRgbColor();

            return newColor.ReducedFrom<Color>(color);
        }
    }
}
