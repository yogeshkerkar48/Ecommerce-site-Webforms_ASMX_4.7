using System.Web;

namespace Ecommerce.Web
{
    // Web Forms application. OWIN auth is wired up separately via Startup (OwinStartup attribute).
    public class Global : HttpApplication
    {
        protected void Application_Start()
        {
            // Build the Unity container used by the Web Forms BasePage for service resolution.
            UnityConfig.RegisterComponents();
        }
    }
}
