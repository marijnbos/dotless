using dotless.Core.Parser.Infrastructure;
using dotless.Core.Parser.Infrastructure.Nodes;
using dotless.Core.Plugins;

namespace dotless.Core.Parser.Tree
{
    public class Paren : Node
    {
        public Paren(Node value)
        {
            Value = value;
        }

        public Node Value { get; set; }

        protected override Node CloneCore()
        {
            return new Paren(Value.Clone());
        }

        public override void AppendCSS(Env env)
        {
            env.Output
                .Append('(')
                .Append(Value)
                .Append(')');
        }

        public override Node Evaluate(Env env)
        {
            return new Paren(Value.Evaluate(env));
        }

        public override void Accept(IVisitor visitor)
        {
            Value = VisitAndReplace(Value, visitor);
        }
    }
}
