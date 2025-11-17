using dotless.SampleWeb;
using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(Startup))]

namespace dotless.SampleWeb
{
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
        }
    }
}
