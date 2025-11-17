using System;
using dotless.Core.Parser.Infrastructure;
using dotless.Core.Parser.Infrastructure.Nodes;

namespace dotless.Core.Parser.Tree
{
    public class Keyword : Node, IComparable
    {
        public Keyword(string value)
        {
            Value = value;
        }

        public string Value { get; set; }

        public int CompareTo(object obj)
        {
            if (obj == null) return -1;
            return obj.ToString().CompareTo(ToString());
        }

        public override Node Evaluate(Env env)
        {
            return ((Node)Color.GetColorFromKeyword(Value) ?? this).ReducedFrom<Node>(this);
        }

        protected override Node CloneCore()
        {
            return new Keyword(Value);
        }

        public override void AppendCSS(Env env)
        {
            env.Output.Append(Value);
        }

        public override string ToString()
        {
            return Value;
        }
    }
}
