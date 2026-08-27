using System;
using System.Web;
using System.Web.UI;
using Microsoft.AspNet.Identity;
using Ecommerce.Web.Infrastructure.Asmx;

namespace Ecommerce.Web
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Equivalent of the layout's @if (User.Identity.IsAuthenticated) block.
            // User/Request/Server are Page members; from a MasterPage go through Context.
            bool authed = Context.Request.IsAuthenticated;
            pnlAuthenticated.Visible = authed;
            pnlAnonymous.Visible = !authed;
            if (authed)
            {
                litUser.Text = Context.Server.HtmlEncode(Context.User.Identity.Name);
            }
        }

        // Replaces the MVC Account/LogOff POST action + BeginForm in the layout.
        protected void LogOff_Click(object sender, EventArgs e)
        {
            var authManager = Context.GetOwinContext().Authentication;
            authManager.SignOut(DefaultAuthenticationTypes.ApplicationCookie);
            AsmxTokenStore.Clear(new HttpSessionStateWrapper(Context.Session)); // drop the server-held JWT too
            Response.Redirect("~/Products.aspx");
        }
    }
}
