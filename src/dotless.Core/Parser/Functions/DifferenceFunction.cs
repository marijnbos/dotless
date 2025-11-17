using System;

namespace dotless.Core.Parser.Functions
{
    public class DifferenceFunction : ColorMixFunction
    {
        protected override double Operate(double a, double b)
        {
            return Math.Abs(a - b);
        }
    }
}
