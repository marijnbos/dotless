using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Text;
using dotless.Core.Parser.Infrastructure;
using dotless.Core.Parser.Infrastructure.Nodes;
using dotless.Core.Parser.Tree;

namespace dotless.Core.Plugins
{
    [DisplayName("Rtl")]
    [Description("Reverses some css when in rtl mode")]
    public class RtlPlugin : VisitorPlugin
    {
        public RtlPlugin(bool onlyReversePrefixedRules, bool forceRtlTransform) : this()
        {
            OnlyReversePrefixedRules = onlyReversePrefixedRules;
            ForceRtlTransform = forceRtlTransform;
        }

        public RtlPlugin()
        {
            PropertiesToReverse = new List<string>
            {
                "border-left",
                "border-right",
                "border-top-left-radius",
                "border-top-right-radius",
                "border-bottom-left-radius",
                "border-bottom-right-radius",
                "border-width",
                "margin",
                "padding",
                "float",
                "right",
                "left",
                "text-align"
            };
        }

        public bool OnlyReversePrefixedRules { get; set; }

        public bool ForceRtlTransform { get; set; }

        public IEnumerable<string> PropertiesToReverse { get; set; }

        public override VisitorPluginType AppliesTo
        {
            get => VisitorPluginType.AfterEvaluation;
        }

        private List<Prefix> PrefixesToProcess { get; set; }

        public override void OnPreVisiting(Env env)
        {
            base.OnPreVisiting(env);

            var isRtl = ForceRtlTransform || CultureInfo.CurrentCulture.TextInfo.IsRightToLeft;

            PrefixesToProcess = new List<Prefix>();

            if (!OnlyReversePrefixedRules && isRtl)
                foreach (var property in PropertiesToReverse)
                    PrefixesToProcess.Add(new Prefix
                    {
                        KeepRule = true, PrefixString = property, RemovePrefix = false, Reverse = true
                    });

            PrefixesToProcess.Add(new Prefix
            {
                PrefixString = "-rtl-reverse-", RemovePrefix = true, KeepRule = true, Reverse = isRtl
            });

            PrefixesToProcess.Add(new Prefix
            {
                PrefixString = "-ltr-reverse-", RemovePrefix = true, KeepRule = true, Reverse = !isRtl
            });

            PrefixesToProcess.Add(new Prefix
            {
                PrefixString = "-rtl-ltr-", RemovePrefix = true, KeepRule = true, Reverse = false
            });

            PrefixesToProcess.Add(new Prefix
            {
                PrefixString = "-ltr-rtl-", RemovePrefix = true, KeepRule = true, Reverse = false
            });

            PrefixesToProcess.Add(new Prefix { PrefixString = "-rtl-", RemovePrefix = true, KeepRule = isRtl });

            PrefixesToProcess.Add(new Prefix { PrefixString = "-ltr-", RemovePrefix = true, KeepRule = !isRtl });
        }

        public override Node Execute(Node node, out bool visitDeeper)
        {
            var rule = node as Rule;
            if (rule != null)
            {
                visitDeeper = false;

                var ruleName = (rule.Name ?? "").ToLowerInvariant();

                foreach (var prefix in PrefixesToProcess)
                    if (ruleName.StartsWith(prefix.PrefixString))
                    {
                        if (!prefix.KeepRule) return null;

                        if (prefix.RemovePrefix) rule.Name = rule.Name.Substring(prefix.PrefixString.Length);

                        if (prefix.Reverse)
                        {
                            if (rule.Name.IndexOf("right", StringComparison.InvariantCultureIgnoreCase) >= 0)
                            {
                                rule.Name = Replace(rule.Name, "right", "left",
                                    StringComparison.InvariantCultureIgnoreCase);
                                return rule;
                            }

                            if (rule.Name.IndexOf("left", StringComparison.InvariantCultureIgnoreCase) >= 0)
                            {
                                rule.Name = Replace(rule.Name, "left", "right",
                                    StringComparison.InvariantCultureIgnoreCase);
                                return rule;
                            }

                            if (rule.Name.IndexOf("top", StringComparison.InvariantCultureIgnoreCase) >= 0 ||
                                rule.Name.IndexOf("bottom", StringComparison.InvariantCultureIgnoreCase) >= 0)
                                return rule;

                            var reverser = new ValuesReverserVisitor();
                            return reverser.ReverseRule(rule);
                        }

                        return rule;
                    }
            }

            visitDeeper = true;
            return node;
        }

        private string Replace(string haystack, string needle, string replacement, StringComparison comparisonType)
        {
            var index = haystack.IndexOf(needle, comparisonType);
            if (index < 0) return haystack;
            return haystack.Substring(0, index) + replacement + haystack.Substring(index + needle.Length);
        }

        private class Prefix
        {
            public string PrefixString { get; set; }
            public bool KeepRule { get; set; }
            public bool Reverse { get; set; }
            public bool RemovePrefix { get; set; }
        }

        private class ValuesReverserVisitor : IVisitor
        {
            private readonly List<Node> _nodeContent = new List<Node>();
            private readonly StringBuilder _textContent = new StringBuilder();

            #region IVisitor Members

            public Node Visit(Node node)
            {
                var tn = node as TextNode;

                if (tn != null)
                {
                    _textContent.Append(tn.Value);
                    _nodeContent.Add(tn);
                    return node;
                }

                var number = node as Number;

                if (number != null)
                {
                    _nodeContent.Add(number);
                    return node;
                }

                var keyword = node as Keyword;

                if (keyword != null)
                {
                    _nodeContent.Add(keyword);
                    _textContent.Append(keyword.Value);
                    return node;
                }

                node.Accept(this);

                return node;
            }

            #endregion

            public Rule ReverseRule(Rule rule)
            {
                rule.Accept(this);

                // we have the values.. now we can reverse it
                var content = _textContent.ToString();
                var important = "";

                var value = rule.Value as Value;
                if (value != null) important = value.Important;

                var valueChanged = false;

                if (_nodeContent.Count > 1)
                {
                    if (_nodeContent.Count == 4)
                    {
                        var tmp = _nodeContent[1];
                        _nodeContent[1] = _nodeContent[3];
                        _nodeContent[3] = tmp;

                        return new Rule(rule.Name, new Value(new[] { new Expression(_nodeContent) }, important))
                            .ReducedFrom<Rule>(rule);
                    }
                }
                else
                {
                    if (content == "left")
                    {
                        content = ("right " + important).TrimEnd();
                        valueChanged = true;
                    }
                    else if (content == "right")
                    {
                        content = ("left " + important).TrimEnd();
                        valueChanged = true;
                    }
                    else
                    {
                        var items = content.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                        if (items.Length == 4)
                        {
                            var temp = items[1];
                            items[1] = items[3];
                            items[3] = temp;
                            content = string.Join(" ", items);
                            valueChanged = true;
                        }
                    }

                    if (valueChanged) return new Rule(rule.Name, new TextNode(content)).ReducedFrom<Rule>(rule);
                }

                return rule;
            }
        }
    }
}
