using dotless.Core.Parser.Infrastructure.Nodes;
using dotless.Core.Parser.Tree;
using dotless.Core.Utils;

namespace dotless.Core.Parser.Functions
{
    public class ComplementFunction : HslColorFunctionBase
    {
        protected override Node EvalHsl(HslColor color)
        {
            WarnNotSupportedByLessJS("complement(color)");

            color.Hue += 0.5;
            return color.ToRgbColor();
        }

        protected override Node EditHsl(HslColor color, Number number)
        {
            return null;
        }
    }
}
