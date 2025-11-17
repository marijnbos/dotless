using System;
using dotless.Core.Exceptions;
using dotless.Core.Parser.Infrastructure;
using dotless.Core.Parser.Infrastructure.Nodes;
using dotless.Core.Plugins;

namespace dotless.Core.Parser.Tree
{
    public class Operation : Node
    {
        public Operation(string op, Node first, Node second)
        {
            First = first;
            Second = second;
            Operator = op.Trim();
        }

        public Node First { get; set; }
        public Node Second { get; set; }
        public string Operator { get; set; }

        protected override Node CloneCore()
        {
            return new Operation(Operator, First.Clone(), Second.Clone());
        }

        public override Node Evaluate(Env env)
        {
            var a = First.Evaluate(env);
            var b = Second.Evaluate(env);

            if (a is Number && b is Color)
            {
                if (Operator == "*" || Operator == "+")
                {
                    var temp = b;
                    b = a;
                    a = temp;
                }
                else
                {
                    throw new ParsingException("Can't substract or divide a color from a number", Location);
                }
            }

            try
            {
                var operable = a as IOperable;
                if (operable != null)
                    return operable.Operate(this, b).ReducedFrom<Node>(this);

                throw new ParsingException(
                    string.Format("Cannot apply operator {0} to the left hand side: {1}", Operator, a.ToCSS(env)),
                    Location);
            }
            catch (DivideByZeroException e)
            {
                throw new ParsingException(e, Location);
            }
            catch (InvalidOperationException e)
            {
                throw new ParsingException(e, Location);
            }
        }

        public static double Operate(string op, double first, double second)
        {
            if (op == "/" && second == 0)
                throw new DivideByZeroException();

            switch (op)
            {
                case "+":
                    return first + second;
                case "-":
                    return first - second;
                case "*":
                    return first * second;
                case "/":
                    return first / second;
                default:
                    throw new InvalidOperationException("Unknown operator");
            }
        }

        public override void Accept(IVisitor visitor)
        {
            First = VisitAndReplace(First, visitor);
            Second = VisitAndReplace(Second, visitor);
        }
    }
}
