using System.Web;

namespace dotless.Core.Abstractions
{
    public interface IHttp
    {
        HttpContextBase Context { get; }
    }
}
