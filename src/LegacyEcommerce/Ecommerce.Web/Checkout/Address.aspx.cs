using System;
using System.Web;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Ecommerce.Core.ViewModels;
using Ecommerce.Web.Infrastructure;
using Ecommerce.Web.Models;

namespace Ecommerce.Web.Checkout
{
    // Replaces CheckoutController.Address (GET + POST). Step 1 of the wizard.
    public partial class Address : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Guard: an empty cart bounces back to the cart page (as in the MVC action).
            if (CartEmpty())
            {
                Response.Redirect("~/Cart.aspx");
                return;
            }

            if (!IsPostBack)
            {
                Prefill();
            }
        }

        private bool CartEmpty()
        {
            return SessionBase.GetCart().Items.Count == 0;
        }

        private void Prefill()
        {
            var info = SessionBase.GetCheckoutInfo();
            if (info.Address != null)
            {
                var a = info.Address;
                txtFullName.Text = a.FullName;
                txtEmail.Text = a.Email;
                txtAddressLine.Text = a.AddressLine;
                txtCity.Text = a.City;
                txtPostalCode.Text = a.PostalCode;
                txtCountry.Text = a.Country;
                return;
            }

            // First visit: prefill from the signed-in account so the order links by email.
            if (User.Identity.IsAuthenticated)
            {
                txtEmail.Text = User.Identity.Name;
                var mgr = Context.GetOwinContext().GetUserManager<ApplicationUserManager>();
                var user = mgr.FindById(User.Identity.GetUserId());
                if (user != null)
                {
                    txtFullName.Text = user.FullName;
                }
            }
        }

        protected void btnContinue_Click(object sender, EventArgs e)
        {
            if (!IsValid) return;

            var info = SessionBase.GetCheckoutInfo();
            info.Address = new AddressViewModel
            {
                FullName = txtFullName.Text,
                Email = txtEmail.Text,
                AddressLine = txtAddressLine.Text,
                City = txtCity.Text,
                PostalCode = txtPostalCode.Text,
                Country = txtCountry.Text
            };
            SessionBase.SaveCheckoutInfo(info);
            Response.Redirect("~/Checkout/Shipping.aspx");
        }
    }
}
