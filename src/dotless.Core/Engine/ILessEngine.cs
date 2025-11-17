using System.Collections.Generic;

namespace dotless.Core
{
    public interface ILessEngine
    {
        bool LastTransformationSuccessful { get; }

        string CurrentDirectory { get; set; }
        string TransformToCss(string source, string fileName);
        void ResetImports();
        IEnumerable<string> GetImports();
    }
}
