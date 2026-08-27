using System;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Ecommerce.Web.Infrastructure;
using Ecommerce.Web.Infrastructure.Asmx;
using Ecommerce.Web.Models;

namespace Ecommerce.Web.Account
{
    // Replaces AccountController.Register (GET + POST).
    //
    // ASMX migration (Phase 3): after the local Identity account is created we
    // fetch a JWT via AuthService.asmx/Login — the account already exists in
    // the shared Identity DB, so calling the backend's Register would fail
    // with "email taken". Best-effort: a backend failure does not block the
    // cookie-based session.
    public partial class Register : BasePage
    {
        protected void btnRegister_Click(object sender, EventArgs e)
        {
            if (!IsValid) return;
            RegisterAsyncTask(new PageAsyncTask(CreateUserAsync));
        }

        private async Task CreateUserAsync()
        {
            var userManager = Context.GetOwinContext().GetUserManager<ApplicationUserManager>();
            var signInManager = Context.GetOwinContext().Get<ApplicationSignInManager>();

            var user = new ApplicationUser
            {
                UserName = txtEmail.Text,
                Email = txtEmail.Text,
                FullName = txtFullName.Text
            };

            var result = await userManager.CreateAsync(user, txtPassword.Text);
            if (result.Succeeded)
            {
                await signInManager.SignInAsync(user, isPersistent: false, rememberBrowser: false);
                StoreAsmxToken(txtEmail.Text, txtPassword.Text);
                Response.Redirect("~/Products.aspx");
                return;
            }

            lblError.Text = string.Join("<br/>", result.Errors);
            lblError.Visible = true;
        }

        private void StoreAsmxToken(string email, string password)
        {
            try
            {
                var token = AsmxApi.Login(email, password, false);
                if (token != null && !string.IsNullOrEmpty(token.AccessToken))
                {
                    AsmxTokenStore.SetToken(SessionBase, token.AccessToken);
                }
            }
            catch (AsmxUnavailableException)
            {
            }
            catch (AsmxException)
            {
                AsmxTokenStore.Clear(SessionBase);
            }
        }
    }
}
