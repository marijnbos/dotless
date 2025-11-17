using dotless.Core.Parser.Infrastructure;
using dotless.Core.Parser.Infrastructure.Nodes;
using dotless.Core.Parser.Tree;
using dotless.Core.Utils;

namespace dotless.Core.Parser.Functions
{
    public class HslFunction : HslaFunction
    {
        protected override Node Evaluate(Env env)
        {
            Guard.ExpectNumArguments(3, Arguments.Count, this, Location);

            Arguments.Add(new Number(1d, ""));

            return base.Evaluate(env);
        }
    }
}
