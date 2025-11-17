using System.Collections.Generic;
using dotless.Core.Parser.Tree;

namespace dotless.Core.Parser.Infrastructure
{
    public class Closure
    {
        public Ruleset Ruleset { get; set; }
        public List<Ruleset> Context { get; set; }
    }
}
