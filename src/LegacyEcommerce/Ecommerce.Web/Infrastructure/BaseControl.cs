using System;
using System.Web;
using System.Web.UI;
using Unity;

namespace Ecommerce.Web.Infrastructure
{
    // Shared base for every .ascx user control (mini-cart, sidebar, product list, etc.).
    // Gives user controls the same service access as BasePage, since the layout renders
    // some controls (sidebar, mini-cart) independently of the hosting page's code-behind.
    public abstract class BaseControl : UserControl
    {
        protected IUnityContainer Container
        {
            get { return UnityConfig.Container; }
        }

        protected T Resolve<T>()
        {
            return Container.Resolve<T>();
        }

        protected HttpSessionStateBase SessionBase
        {
            get { return new HttpSessionStateWrapper(Session); }
        }

        protected override void OnInit(EventArgs e)
        {
            Container?.BuildUp(GetType(), this);
            base.OnInit(e);
        }
    }
}
