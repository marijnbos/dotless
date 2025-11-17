using dotless.Core.Parser.Infrastructure.Nodes;
using dotless.Core.Parser.Tree;

namespace dotless.Core.Parser.Infrastructure
{
    public interface IOperable
    {
        Node Operate(Operation op, Node other);
        Color ToColor();
    }
}
