using System.Text.RegularExpressions;

namespace dotless.Core.Parser.Infrastructure.Nodes
{
    public class RegexMatchResult : TextNode
    {
        public RegexMatchResult(Match match) : base(match.Value)
        {
            Match = match;
        }

        public Match Match { get; set; }

        public string this[int index]
        {
            get
            {
                var value = Match.Groups[index].Value;
                return string.IsNullOrEmpty(value) ? null : value;
            }
        }
    }
}
