using System;
using System.Linq;
using dotless.Core.Parser.Infrastructure;
using dotless.Core.Parser.Infrastructure.Nodes;
using dotless.Core.Plugins;

namespace dotless.Core.Parser.Tree
{
    public class Call : Node
    {
        public Call(string name, NodeList<Node> arguments)
        {
            Name = name;
            Arguments = arguments;
        }

        protected Call()
        {
        }

        public string Name { get; set; }
        public NodeList<Node> Arguments { get; set; }

        protected override Node CloneCore()
        {
            return new Call(Name, (NodeList<Node>)Arguments.Clone());
        }

        public override Node Evaluate(Env env)
        {
            if (env == null) throw new ArgumentNullException("env");

            var args = Arguments.Select(a => a.Evaluate(env));

            var function = env.GetFunction(Name);

            if (function != null)
            {
                function.Name = Name;
                function.Location = Location;
                return function.Call(env, args).ReducedFrom<Node>(this);
            }

            env.Output.Push();

            env.Output
                .Append(Name)
                .Append("(")
                .AppendMany(args, env.Compress ? "," : ", ")
                .Append(")");

            var css = env.Output.Pop();

            return new TextNode(css.ToString()).ReducedFrom<Node>(this);
        }

        public override void Accept(IVisitor visitor)
        {
            Arguments = VisitAndReplace(Arguments, visitor);
        }
    }
}
