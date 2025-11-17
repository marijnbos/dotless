namespace dotless.Core.Test.Specs
{
    public class OptimizationsFixture : SpecFixtureBase
    {
        [Test]
        public void DontStripComments()
        {
            var input = @"
/*
 *
 * Multiline Comment
 *
 */
";

            Optimisation = 0;
            AssertLessUnchanged(input);

            Optimisation = 1;
            AssertLessUnchanged(input);

            Optimisation = 2;
            AssertLessUnchanged(input);
        }

        [Test]
        public void Optimization0LeavesBlankLinesInComments()
        {
            var input = @"
/*

 * Multiline Comment

        
            

 */
";

            Optimisation = 0;
            AssertLessUnchanged(input);
        }

        [Test]
        public void Optimization1DoesNotRemoveWhitespaceLinesFromComments()
        {
            var input = @"
/*

 * Multiline Comment

        
            

 */
";

            Optimisation = 1;
            AssertLessUnchanged(input);
        }

        [Test]
        public void ErrorAfterCommentIsReportedOnCorrectLine()
        {
            var input =
                @"
/*
 * Comment
 */

.error { .mixin }
";

            Optimisation = 0;
            AssertError(".mixin is undefined", ".error { .mixin }", 5, 9, input);

            Optimisation = 1;
            AssertError(".mixin is undefined", ".error { .mixin }", 5, 9, input);

            Optimisation = 2;
            AssertError(".mixin is undefined", ".error { .mixin }", 5, 9, input);
        }
    }
}
