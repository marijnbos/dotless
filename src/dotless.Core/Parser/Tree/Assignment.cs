using dotless.Core.Parser.Infrastructure;
using dotless.Core.Parser.Infrastructure.Nodes;
using dotless.Core.Plugins;

namespace dotless.Core.Parser.Tree
{
    public class Assignment : Node
    {
        public Assignment(string key, Node value)
        {
            Key = key;
            Value = value;
        }

        public string Key { get; set; }
        public Node Value { get; set; }

        public override Node Evaluate(Env env)
        {
            return new Assignment(Key, Value.Evaluate(env)) { Location = Location };
        }

        protected override Node CloneCore()
        {
            return new Assignment(Key, Value.Clone());
        }

        public override void AppendCSS(Env env)
        {
            env.Output
                .Append(Key)
                .Append("=")
                .Append(Value);
        }

        public override void Accept(IVisitor visitor)
        {
            Value = VisitAndReplace(Value, visitor);
        }
    }
}
