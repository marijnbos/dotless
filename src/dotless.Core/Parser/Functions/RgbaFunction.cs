using System.Linq;
using dotless.Core.Parser.Infrastructure;
using dotless.Core.Parser.Infrastructure.Nodes;
using dotless.Core.Parser.Tree;
using dotless.Core.Utils;

namespace dotless.Core.Parser.Functions
{
    public class RgbaFunction : Function
    {
        protected override Node Evaluate(Env env)
        {
            if (Arguments.Count == 2)
            {
                var color = Guard.ExpectNode<Color>(Arguments[0], this, Location);
                var number = Guard.ExpectNode<Number>(Arguments[1], this, Location);

                return new Color(color.RGB, number.Value);
            }

            Guard.ExpectNumArguments(4, Arguments.Count, this, Location);
            var args = Guard.ExpectAllNodes<Number>(Arguments, this, Location);

            var rgb = args.Take(3).Select(n => n.ToNumber(255.0)).ToArray();
            var alpha = args[3].ToNumber(1.0);

            return new Color(rgb, alpha);
        }
    }
}
