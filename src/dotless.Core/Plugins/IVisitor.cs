using dotless.Core.Parser.Infrastructure.Nodes;

namespace dotless.Core.Plugins
{
    public interface IVisitor
    {
        Node Visit(Node node);
    }
}
