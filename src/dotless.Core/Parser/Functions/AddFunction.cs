using System.Linq;
using dotless.Core.Parser.Infrastructure;
using dotless.Core.Parser.Infrastructure.Nodes;
using dotless.Core.Parser.Tree;
using dotless.Core.Utils;

namespace dotless.Core.Parser.Functions
{
    public class AddFunction : Function
    {
        protected override Node Evaluate(Env env)
        {
            Guard.ExpectAllNodes<Number>(Arguments, this, Location);

            var value = Arguments.Cast<Number>().Select(d => d.Value).Aggregate(0d, (a, b) => a + b);

            return new Number(value);
        }
    }
}
