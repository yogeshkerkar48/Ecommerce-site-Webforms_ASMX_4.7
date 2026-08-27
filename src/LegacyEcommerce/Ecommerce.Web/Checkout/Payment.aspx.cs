using System;
using System.Web;
using Ecommerce.Core.Models;
using Ecommerce.Core.ViewModels;
using Ecommerce.Web.Infrastructure;
using Ecommerce.Web.Infrastructure.Asmx;

namespace Ecommerce.Web.Checkout
{
    // Replaces CheckoutController.Payment (GET + POST). Step 3 of the wizard: shows totals,
    // takes payment details, completes the order, clears cart + wizard state.
    //
    // ASMX migration (Phase 3): the order is placed via
    // CheckoutService.asmx/PlaceOrder with the session-held JWT. The backend
    // re-prices the cart, re-validates the card/address/shipping, and returns
    // the authoritative { OrderId, Total }. Totals shown here are also
    // backend-priced (AsmxCart). A missing/expired token (401) bounces to
    // Login with a ReturnUrl back to this step.
    public partial class Payment : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Guards mirror the MVC action: cart non-empty, steps 1 and 2 complete.
            if (SessionBase.GetCart().Items.Count == 0)
            {
                Response.Redirect("~/Cart.aspx");
                return;
            }
            var info = SessionBase.GetCheckoutInfo();
            if (info.Address == null)
            {
                Response.Redirect("~/Checkout/Address.aspx");
                return;
            }
            if (string.IsNullOrEmpty(info.ShippingMethod))
            {
                Response.Redirect("~/Checkout/Shipping.aspx");
                return;
            }

            ShowTotals(info);
        }

        private void ShowTotals(CheckoutInfo info)
        {
            var cart = AsmxApi.PriceCart(SessionBase.GetCart());
            litCartTotal.Text = cart.TotalPrice.ToString("C");
            litShipping.Text = info.ShippingCost.ToString("C");
            litGrandTotal.Text = (cart.TotalPrice + info.ShippingCost).ToString("C");
        }

        protected void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            if (!IsValid) return;

            var token = AsmxTokenStore.GetToken(SessionBase);
            if (string.IsNullOrEmpty(token))
            {
                RedirectToLogin();
                return;
            }

            var cart = SessionBase.GetCart();
            var info = SessionBase.GetCheckoutInfo();
            var payment = new PaymentViewModel
            {
                CardName = txtCardName.Text,
                CardNumber = txtCardNumber.Text,
                Expiry = txtExpiry.Text,
                Cvv = txtCvv.Text
            };

            ConfirmationViewModel confirmation;
            try
            {
                confirmation = AsmxApi.PlaceOrder(token, info, cart, payment);
            }
            catch (AsmxException ex)
            {
                if (ex.StatusCode == 401)
                {
                    AsmxTokenStore.Clear(SessionBase); // expired -> re-login, come back
                    RedirectToLogin();
                    return;
                }
                ShowFailure(ex.Message);
                return;
            }
            catch (AsmxUnavailableException ex)
            {
                ShowFailure(ex.Message);
                return;
            }

            SessionBase.SaveCart(new Cart());   // clear cart
            SessionBase.ClearCheckout();        // clear wizard state

            // Carry the backend-authoritative total to the confirmation page once
            // (TempData equivalent).
            Session["ConfirmTotal"] = confirmation.Total;
            Response.Redirect("~/Checkout/Confirmation.aspx?orderId=" + confirmation.OrderId);
        }

        private void RedirectToLogin()
        {
            Response.Redirect("~/Account/Login.aspx?ReturnUrl=" +
                HttpUtility.UrlEncode("~/Checkout/Payment.aspx"), false);
        }

        private void ShowFailure(string message)
        {
            lblFailure.Text = "We could not place your order: " + Server.HtmlEncode(message);
            lblFailure.Visible = true;
        }
    }
}
