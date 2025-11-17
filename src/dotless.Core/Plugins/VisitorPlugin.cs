using dotless.Core.Parser.Infrastructure;
using dotless.Core.Parser.Infrastructure.Nodes;
using dotless.Core.Parser.Tree;

namespace dotless.Core.Plugins
{
    public abstract class VisitorPlugin : IVisitorPlugin, IVisitor
    {
        public Node Visit(Node node)
        {
            bool visitDeeper;
            node = Execute(node, out visitDeeper);
            if (visitDeeper && node != null)
                node.Accept(this);

            return node;
        }

        public Root Apply(Root tree)
        {
            Visit(tree);

            return tree;
        }

        public abstract VisitorPluginType AppliesTo { get; }

        public virtual void OnPreVisiting(Env env)
        {
        }

        public virtual void OnPostVisiting(Env env)
        {
        }

        public abstract Node Execute(Node node, out bool visitDeeper);
    }
}
