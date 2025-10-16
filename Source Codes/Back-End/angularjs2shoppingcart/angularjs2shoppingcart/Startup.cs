using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(angularjs2shoppingcart.Startup))]
namespace angularjs2shoppingcart
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
