using System;
using System.Web;
using System.Web.UI;
using Unity;

namespace Ecommerce.Web.Infrastructure
{
    // Shared base for every .aspx page.
    //
    // Web Forms has no constructor injection (unlike MVC controllers), so this base
    // provides two ways to obtain services from the application's Unity container:
    //   1. Property injection  - decorate a public property with [Dependency] and it is
    //      filled automatically during OnInit (container.BuildUp).
    //   2. Service location     - call Resolve<T>() explicitly in code-behind.
    //
    // It also sets ViewStateUserKey to tie the page's ViewState to the user's session,
    // which is the Web Forms equivalent of MVC's anti-forgery token (CSRF mitigation).
    public abstract class BasePage : Page
    {
        protected IUnityContainer Container
        {
            get { return UnityConfig.Container; }
        }

        protected T Resolve<T>()
        {
            return Container.Resolve<T>();
        }

        // The cart/checkout session helpers were written for MVC's HttpSessionStateBase.
        // Web Forms exposes HttpSessionState, so wrap it to reuse those extensions unchanged.
        protected HttpSessionStateBase SessionBase
        {
            get { return new HttpSessionStateWrapper(Session); }
        }

        protected override void OnInit(EventArgs e)
        {
            // Must be set before ViewState is loaded, so OnInit is the correct place.
            if (!string.IsNullOrEmpty(Session.SessionID))
            {
                ViewStateUserKey = Session.SessionID;
            }

            // Fill any [Dependency] properties declared on the derived page.
            Container?.BuildUp(GetType(), this);

            base.OnInit(e);
        }
    }
}
