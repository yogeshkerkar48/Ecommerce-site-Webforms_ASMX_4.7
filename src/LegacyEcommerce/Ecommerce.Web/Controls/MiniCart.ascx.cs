using System;
using Ecommerce.Web.Infrastructure;
using Ecommerce.Web.Infrastructure.Asmx;

namespace Ecommerce.Web.Controls
{
    // Header mini-cart. In MVC this was the [ChildActionOnly] Cart/MiniCart action rendered
    // by the layout on every page. Here it reads the session cart and renders the summary.
    // Bound in PreRender so it reflects cart changes made by the hosting page's event handlers
    // (e.g. AddToCart) earlier in the same request.
    //
    // ASMX migration (Phase 2): the summary is re-priced via CartService.asmx/Price
    // (server-authoritative) on every render; the backend is a hard dependency.
    public partial class MiniCart : BaseControl
    {
        protected override void OnPreRender(EventArgs e)
        {
            base.OnPreRender(e);
            var cart = AsmxApi.PriceCart(SessionBase.GetCart());
            lnkCart.Text = string.Format("&#128722; Cart ({0}) - {1:C}", cart.TotalQuantity, cart.TotalPrice);
        }
    }
}
