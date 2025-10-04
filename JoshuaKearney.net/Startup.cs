using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(JoshuaKearney.Website.Startup))]

namespace JoshuaKearney.Website {

    public partial class Startup {

        public void Configuration(IAppBuilder app) {
        }
    }
}