using System;
using System.Linq;
using dotless.Core.Parser.Infrastructure;
using dotless.Core.Parser.Infrastructure.Nodes;
using dotless.Core.Parser.Tree;
using dotless.Core.Utils;

namespace dotless.Core.Parser.Functions
{
    public class PowFunction : Function
    {
        protected override Node Evaluate(Env env)
        {
            Guard.ExpectMinArguments(2, Arguments.Count, this, Location);
            Guard.ExpectMaxArguments(2, Arguments.Count, this, Location);
            Guard.ExpectAllNodes<Number>(Arguments, this, Location);

            WarnNotSupportedByLessJS("pow(number, number)");

            var first = Arguments.Cast<Number>().First();
            var second = Arguments.Cast<Number>().ElementAt(1);
            var value = Math.Pow(first.Value, second.Value);

            return new Number(value);
        }
    }
}
