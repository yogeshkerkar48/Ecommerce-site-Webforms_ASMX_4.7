using System;
using System.Linq;
using System.Web.UI.WebControls;
using Ecommerce.Web.Infrastructure;
using Ecommerce.Web.Infrastructure.Asmx;

namespace Ecommerce.Web.Checkout
{
    // Replaces CheckoutController.Shipping (GET + POST). Step 2 of the wizard.
    //
    // ASMX migration (Phase 3): shipping options AND costs come from
    // CheckoutService.asmx/GetShippingOptions — no local copy of the price
    // table; the backend is a hard dependency.
    public partial class Shipping : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Guards mirror the MVC action: cart must be non-empty and step 1 complete.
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

            if (!IsPostBack)
            {
                foreach (var opt in AsmxApi.GetShippingOptions())
                {
                    rblShipping.Items.Add(new ListItem(
                        string.Format("{0} - {1:C}", opt.Name, opt.Cost), opt.Name));
                }
                if (!string.IsNullOrEmpty(info.ShippingMethod))
                {
                    var selected = rblShipping.Items.FindByValue(info.ShippingMethod);
                    if (selected != null) selected.Selected = true;
                }
            }
        }

        protected void btnContinue_Click(object sender, EventArgs e)
        {
            if (!IsValid) return;

            var match = AsmxApi.GetShippingOptions()
                .FirstOrDefault(o => o.Name == rblShipping.SelectedValue);
            if (match == null)
            {
                throw new AsmxException(400, "Unknown shipping method: " + rblShipping.SelectedValue, null);
            }

            var info = SessionBase.GetCheckoutInfo();
            info.ShippingMethod = match.Name;
            info.ShippingCost = match.Cost;
            SessionBase.SaveCheckoutInfo(info);
            Response.Redirect("~/Checkout/Payment.aspx");
        }
    }
}
