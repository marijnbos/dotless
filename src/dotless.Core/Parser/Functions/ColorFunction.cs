using System;
using dotless.Core.Exceptions;
using dotless.Core.Parser.Infrastructure;
using dotless.Core.Parser.Infrastructure.Nodes;
using dotless.Core.Parser.Tree;
using dotless.Core.Utils;

namespace dotless.Core.Parser.Functions
{
    public class ColorFunction : Function
    {
        protected override Node Evaluate(Env env)
        {
            Guard.ExpectNumArguments(1, Arguments.Count, this, Location);
            var node = Guard.ExpectNode<TextNode>(Arguments[0], this, Location);

            try
            {
                return Color.From(node.Value);
            }
            catch (FormatException ex)
            {
                var message = string.Format("Invalid RGB color string '{0}'", node.Value);
                throw new ParsingException(message, ex, Location, null);
            }
        }
    }
}
