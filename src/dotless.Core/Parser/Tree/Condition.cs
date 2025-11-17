using System;
using dotless.Core.Exceptions;
using dotless.Core.Parser.Infrastructure;
using dotless.Core.Parser.Infrastructure.Nodes;
using dotless.Core.Plugins;

namespace dotless.Core.Parser.Tree
{
    public class Condition : Node
    {
        public Condition(Node left, string operation, Node right, bool negate)
        {
            Left = left;
            Right = right;
            Operation = operation.Trim();
            Negate = negate;
        }

        public Node Left { get; set; }
        public Node Right { get; set; }
        public string Operation { get; set; }
        public bool Negate { get; set; }

        public bool IsDefault { get; private set; }

        protected override Node CloneCore()
        {
            return new Condition(Left.Clone(), Operation, Right.Clone(), Negate);
        }

        public override void AppendCSS(Env env)
        {
        }

        public override Node Evaluate(Env env)
        {
            var leftCall = Left as Call;
            if (leftCall != null && leftCall.Name == "default") IsDefault = true;

            var lValue = Left.Evaluate(env);
            var rValue = Right.Evaluate(env);

            var value = Evaluate(lValue, Operation, rValue);

            if (Negate) value = !value;

            return new BooleanNode(value);
        }

        private bool Evaluate(Node lValue, string operation, Node rValue)
        {
            switch (operation)
            {
                case "or":
                    return ToBool(lValue) || ToBool(rValue);
                case "and":
                    return ToBool(lValue) && ToBool(rValue);
                default:
                    int result;
                    var lValueComparable = lValue as IComparable;
                    if (lValueComparable != null)
                    {
                        result = lValueComparable.CompareTo(rValue);
                    }
                    else
                    {
                        var rValueComparable = rValue as IComparable;
                        if (rValueComparable != null)
                        {
                            result = rValueComparable.CompareTo(lValue);

                            // had to compare right to left so reverse
                            if (result < 0)
                                result = 1;
                            else if (result > 0) result = -1;
                        }
                        else
                        {
                            throw new ParsingException("Cannot compare objects in mixin guard condition", Location);
                        }
                    }

                    if (result == 0) return operation == "=" || operation == ">=" || operation == "=<";

                    if (result < 0) return operation == "<" || operation == "=<";

                    if (result > 0) return operation == ">" || operation == ">=";
                    break;
            }

            throw new ParsingException("C# compiler can't work out it is impossible to get here", Location);
        }

        /// <summary>
        ///     Evaluates and returns if the condition passes true
        /// </summary>
        public bool Passes(Env env)
        {
            return ToBool(Evaluate(env));
        }

        /// <summary>
        ///     At the moment should only need to be called on the eval'd result of a Condition
        /// </summary>
        private static bool ToBool(Node node)
        {
            var bNode = node as BooleanNode;

            if (bNode == null)
                return false;

            return bNode.Value;
        }

        public override void Accept(IVisitor visitor)
        {
            Left = VisitAndReplace(Left, visitor);
            Right = VisitAndReplace(Right, visitor);
        }
    }
}
