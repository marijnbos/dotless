namespace dotless.Core.Parser.Infrastructure.Nodes
{
    public class CharMatchResult : TextNode
    {
        public CharMatchResult(char c) : base(c.ToString())
        {
            Char = c;
        }

        public char Char { get; set; }
    }
}
