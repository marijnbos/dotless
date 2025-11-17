using dotless.Core.Parser.Infrastructure;
using dotless.Core.Parser.Infrastructure.Nodes;
using dotless.Core.Plugins;

namespace dotless.Core.Parser.Tree
{
    public class Shorthand : Node
    {
        public Shorthand(Node first, Node second)
        {
            First = first;
            Second = second;
        }

        public Node First { get; set; }
        public Node Second { get; set; }

        public override Node Evaluate(Env env)
        {
            return new Shorthand(First.Evaluate(env), Second.Evaluate(env));
        }

        protected override Node CloneCore()
        {
            return new Shorthand(First.Clone(), Second.Clone());
        }

        public override void AppendCSS(Env env)
        {
            env.Output
                .Append(First)
                .Append("/")
                .Append(Second);
        }

        public override void Accept(IVisitor visitor)
        {
            First = VisitAndReplace(First, visitor);
            Second = VisitAndReplace(Second, visitor);
        }
    }
}
