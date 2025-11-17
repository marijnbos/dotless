using System.Collections.Generic;
using System.Linq;
using dotless.Core.Parser.Infrastructure;
using dotless.Core.Parser.Infrastructure.Nodes;
using dotless.Core.Plugins;

namespace dotless.Core.Parser.Tree
{
    public class Value : Node
    {
        public Value(IEnumerable<Node> values, string important)
        {
            Values = new NodeList(values);
            Important = important;
        }

        public NodeList Values { get; set; }
        public NodeList PreImportantComments { get; set; }
        public string Important { get; set; }

        protected override Node CloneCore()
        {
            return new Value((NodeList)Values.Clone(), Important);
        }

        public override void AppendCSS(Env env)
        {
            env.Output.AppendMany(Values, env.Compress ? "," : ", ");

            if (!string.IsNullOrEmpty(Important))
            {
                if (PreImportantComments) env.Output.Append(PreImportantComments);

                env.Output
                    .Append(" ")
                    .Append(Important);
            }
        }

        public override string ToString()
        {
            return ToCSS(new Env(null)); // only used during debugging.
        }

        public override Node Evaluate(Env env)
        {
            Node returnNode = null;
            Value value;

            if (Values.Count == 1 && string.IsNullOrEmpty(Important))
            {
                returnNode = Values[0].Evaluate(env);
            }
            else
            {
                returnNode = value = new Value(Values.Select(n => n.Evaluate(env)), Important);
                value.PreImportantComments = PreImportantComments;
            }

            return returnNode.ReducedFrom<Node>(this);
        }

        public override void Accept(IVisitor visitor)
        {
            Values = VisitAndReplace(Values, visitor);
        }
    }
}
