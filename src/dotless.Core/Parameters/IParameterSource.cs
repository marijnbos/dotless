using System.Collections.Generic;

namespace dotless.Core.Parameters
{
    public interface IParameterSource
    {
        IDictionary<string, string> GetParameters();
    }
}
