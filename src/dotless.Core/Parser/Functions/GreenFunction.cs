using dotless.Core.Parser.Infrastructure.Nodes;
using dotless.Core.Parser.Tree;

namespace dotless.Core.Parser.Functions
{
    public class GreenFunction : ColorFunctionBase
    {
        protected override Node Eval(Color color)
        {
            return new Number(color.G);
        }

        protected override Node EditColor(Color color, Number number)
        {
            WarnNotSupportedByLessJS("green(color, number)");

            var value = number.Value;

            if (number.Unit == "%")
                value = value * 255 / 100d;

            return new Color(color.R, color.G + value, color.B);
        }
    }
}
