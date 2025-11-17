using System;
using System.Collections.Generic;
using System.Linq;
using dotless.Core.Parser.Infrastructure;
using dotless.Core.Parser.Infrastructure.Nodes;
using dotless.Core.Plugins;

namespace dotless.Core.Parser.Tree
{
    public class Selector : Node
    {
        [ThreadStatic] private static Parser parser;

        [ThreadStatic] private static Parsers parsers;

        public Selector(IEnumerable<Element> elements)
        {
            if (elements is NodeList<Element>)
                Elements = elements as NodeList<Element>;
            else
                Elements = new NodeList<Element>(elements);
        }

        public NodeList<Element> Elements { get; set; }


        private Parser Parser
        {
            get
            {
                if (parser == null) parser = new Parser();

                return parser;
            }
        }


        private Parsers Parsers
        {
            get
            {
                if (parsers == null) parsers = new Parsers(Parser.NodeProvider);

                return parsers;
            }
        }

        public bool Match(Selector other)
        {
            return
                other.Elements.Count <= Elements.Count &&
                Elements[0].Value == other.Elements[0].Value;
        }

        public override Node Evaluate(Env env)
        {
            var evaldElements = new NodeList<Element>();
            foreach (var element in Elements)
                if (element.NodeValue is Extend)
                {
                    if (env.MediaPath.Any())
                        env.MediaPath.Peek().AddExtension(this, (Extend)((Extend)element.NodeValue).Evaluate(env), env);
                    else //Global extend
                        env.AddExtension(this, (Extend)((Extend)element.NodeValue).Evaluate(env), env);
                }
                else
                {
                    evaldElements.Add(element.Evaluate(env) as Element);
                }

            var evaluatedSelector = new Selector(evaldElements).ReducedFrom<Selector>(this);
            if (evaluatedSelector.Elements.All(e => e.NodeValue == null)) return evaluatedSelector;

            Parser.Tokenizer.SetupInput(evaluatedSelector.ToCSS(env), "");

            var result = new NodeList<Selector>();
            Selector selector;
            while (selector = Parsers.Selector(Parser))
            {
                selector.IsReference = IsReference;
                result.Add(selector.Evaluate(env) as Selector);

                if (!Parser.Tokenizer.Match(',')) break;
            }

            return result;
        }

        protected override Node CloneCore()
        {
            return new Selector(Elements.Select(e => e.Clone()));
        }

        public override void AppendCSS(Env env)
        {
            env.Output.Push();

            if (Elements[0].Combinator.Value == "")
                env.Output.Append(' ');

            env.Output.Append(Elements);
            env.Output.Append(env.Output.Pop().ToString());
        }

        public override void Accept(IVisitor visitor)
        {
            Elements = VisitAndReplace(Elements, visitor);
        }

        public override string ToString()
        {
            return ToCSS(new Env(null));
        }
    }
}
