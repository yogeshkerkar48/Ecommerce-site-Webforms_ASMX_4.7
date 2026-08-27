using System;
using Ecommerce.Web.Infrastructure;

namespace Ecommerce.Web.Checkout
{
    // Replaces CheckoutController.Confirmation. Step 4: reads the order id from the query
    // string and the total carried once via Session (the MVC TempData equivalent).
    public partial class Confirmation : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            int orderId;
            int.TryParse(Request.QueryString["orderId"], out orderId);
            litOrderId.Text = orderId.ToString();

            decimal total = 0m;
            if (Session["ConfirmTotal"] != null)
            {
                total = (decimal)Session["ConfirmTotal"];
                Session.Remove("ConfirmTotal"); // consume once, like TempData
            }
            litTotal.Text = total.ToString("C");
        }
    }
}
