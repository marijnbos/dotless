using dotless.Core.Parser;

namespace dotless.Core.Stylizers
{
    public interface IStylizer
    {
        string Stylize(Zone zone);
    }
}
