using dotless.Core.Parser.Infrastructure;
using dotless.Core.Parser.Infrastructure.Nodes;

namespace dotless.Core.Parser.Tree
{
    public class Script : Node
    {
        public Script(string script)
        {
            Expression = script;
        }

        public string Expression { get; set; }

        protected override Node CloneCore()
        {
            return new Script(Expression);
        }

        public override Node Evaluate(Env env)
        {
            return new TextNode("[script unsupported]");
        }
    }
}
