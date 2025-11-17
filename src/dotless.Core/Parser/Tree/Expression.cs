using System.Collections.Generic;
using System.Linq;
using dotless.Core.Parser.Infrastructure;
using dotless.Core.Parser.Infrastructure.Nodes;
using dotless.Core.Plugins;

namespace dotless.Core.Parser.Tree
{
    public class Expression : Node
    {
        public Expression(IEnumerable<Node> value) : this(value, false)
        {
        }

        public Expression(IEnumerable<Node> value, bool isExpressionList)
        {
            IsExpressionList = isExpressionList;

            if (value is NodeList)
                Value = value as NodeList;
            else
                Value = new NodeList(value);
        }

        public NodeList Value { get; set; }
        private bool IsExpressionList { get; }

        public override Node Evaluate(Env env)
        {
            if (Value.Count > 1)
                return new Expression(new NodeList(Value.Select(e => e.Evaluate(env))), IsExpressionList)
                    .ReducedFrom<Node>(this);

            if (Value.Count == 1)
                return Value[0].Evaluate(env).ReducedFrom<Node>(this);

            return this;
        }

        protected override Node CloneCore()
        {
            return new Expression((NodeList)Value.Clone(), IsExpressionList);
        }

        public override void AppendCSS(Env env)
        {
            env.Output.AppendMany(Value, IsExpressionList ? ", " : " ");
        }

        public override void Accept(IVisitor visitor)
        {
            Value = VisitAndReplace(Value, visitor);
        }
    }
}
