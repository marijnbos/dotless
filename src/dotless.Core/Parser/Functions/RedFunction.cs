using dotless.Core.Parser.Infrastructure.Nodes;
using dotless.Core.Parser.Tree;

namespace dotless.Core.Parser.Functions
{
    public class RedFunction : ColorFunctionBase
    {
        protected override Node Eval(Color color)
        {
            return new Number(color.RGB[0]);
        }

        protected override Node EditColor(Color color, Number number)
        {
            WarnNotSupportedByLessJS("red(color, number)");

            var value = number.Value;

            if (number.Unit == "%")
                value = value * 255 / 100d;

            return new Color(color.R + value, color.G, color.B);
        }
    }
}
