using System;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Ecommerce.Web.Infrastructure;
using Ecommerce.Web.Infrastructure.Asmx;

namespace Ecommerce.Web.Account
{
    // Replaces AccountController.Login (GET + POST). The MVC async action becomes an
    // async PageAsyncTask (page is marked Async="true").
    //
    // ASMX migration (Phase 3): after the cookie sign-in succeeds we also fetch a
    // JWT from AuthService.asmx/Login (same credentials, shared Identity DB) and
    // keep it in session via AsmxTokenStore for the bearer-protected endpoints
    // (PlaceOrder, GetHistory). Best-effort: if the backend is down the cookie
    // login still succeeds; bearer calls will 401 later and bounce back here.
    public partial class Login : BasePage
    {
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            if (!IsValid) return;
            RegisterAsyncTask(new PageAsyncTask(SignInAsync));
        }

        private async Task SignInAsync()
        {
            var signInManager = Context.GetOwinContext().Get<ApplicationSignInManager>();
            var result = await signInManager.PasswordSignInAsync(
                txtEmail.Text, txtPassword.Text, chkRemember.Checked, shouldLockout: false);

            if (result == SignInStatus.Success)
            {
                StoreAsmxToken(txtEmail.Text, txtPassword.Text, chkRemember.Checked);
                RedirectToLocal(Request.QueryString["ReturnUrl"]);
                return;
            }

            lblError.Text = "Invalid login attempt.";
            lblError.Visible = true;
        }

        private void StoreAsmxToken(string email, string password, bool rememberMe)
        {
            try
            {
                var token = AsmxApi.Login(email, password, rememberMe);
                if (token != null && !string.IsNullOrEmpty(token.AccessToken))
                {
                    AsmxTokenStore.SetToken(SessionBase, token.AccessToken);
                }
            }
            catch (AsmxUnavailableException)
            {
                // Cookie login already succeeded; leave any old token alone.
            }
            catch (AsmxException)
            {
                AsmxTokenStore.Clear(SessionBase);
            }
        }

        private void RedirectToLocal(string returnUrl)
        {
            if (IsLocalUrl(returnUrl))
            {
                Response.Redirect(returnUrl);
            }
            else
            {
                Response.Redirect("~/Products.aspx");
            }
        }

        // Web Forms has no MVC Url.IsLocalUrl; this is the standard equivalent guard
        // against open-redirect attacks via a crafted ReturnUrl.
        private static bool IsLocalUrl(string url)
        {
            if (string.IsNullOrEmpty(url)) return false;
            return (url[0] == '/' && (url.Length == 1 || (url[1] != '/' && url[1] != '\\')))
                || (url.Length > 1 && url[0] == '~' && url[1] == '/');
        }
    }
}
