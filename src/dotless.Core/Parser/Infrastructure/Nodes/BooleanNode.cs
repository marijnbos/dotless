namespace dotless.Core.Parser.Infrastructure.Nodes
{
    public class BooleanNode : Node
    {
        public BooleanNode(bool value)
        {
            Value = value;
        }

        public bool Value { get; set; }

        protected override Node CloneCore()
        {
            return new BooleanNode(Value);
        }

        public override string ToString()
        {
            return Value.ToString().ToLowerInvariant();
        }
    }
}
