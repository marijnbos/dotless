using System.Linq;
using dotless.Core.Parser.Infrastructure.Nodes;
using dotless.Core.Parser.Tree;

namespace dotless.Core.Parser.Functions
{
    public class GreyscaleFunction : ColorFunctionBase
    {
        protected override Node Eval(Color color)
        {
            var grey = (color.RGB.Max() + color.RGB.Min()) / 2;

            return new Color(grey, grey, grey);
        }
    }

    public class GrayscaleFunction : GreyscaleFunction
    {
        protected override Node Eval(Color color)
        {
            WarnNotSupportedByLessJS("grayscale(color)", "greyscale(color)");
            return base.Eval(color);
        }
    }
}
