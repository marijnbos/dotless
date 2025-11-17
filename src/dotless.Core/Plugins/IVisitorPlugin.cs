using dotless.Core.Parser.Infrastructure;
using dotless.Core.Parser.Tree;

namespace dotless.Core.Plugins
{
    public interface IVisitorPlugin : IPlugin
    {
        VisitorPluginType AppliesTo { get; }
        Root Apply(Root tree);

        void OnPreVisiting(Env env);
        void OnPostVisiting(Env env);
    }

    public enum VisitorPluginType
    {
        BeforeEvaluation,
        AfterEvaluation
    }
}
