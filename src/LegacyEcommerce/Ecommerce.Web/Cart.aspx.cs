using System;
using Ecommerce.Web.Infrastructure;

namespace Ecommerce.Web
{
    // Replaces CartController.Index. Class is named CartPage to avoid clashing with
    // Ecommerce.Core.Models.Cart. The CartTable child control owns update/remove;
    // this page only shows the checkout link when the cart is non-empty (the
    // @if (Model.Items.Any()) check from the MVC view).
    public partial class CartPage : BasePage
    {
        protected void Page_PreRender(object sender, EventArgs e)
        {
            // Runs after the CartTable's command handlers, so it reflects the latest cart.
            lnkCheckout.Visible = SessionBase.GetCart().Items.Count > 0;
        }
    }
}
