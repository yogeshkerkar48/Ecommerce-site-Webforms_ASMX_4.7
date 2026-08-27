using System;
using System.Web.UI.WebControls;
using System.Linq;
using Ecommerce.Web.Infrastructure;
using Ecommerce.Web.Infrastructure.Asmx;

namespace Ecommerce.Web.Controls
{
    // Replaces MVC's _CartTable partial. The Update/Remove actions that cart.js posted
    // to Cart/UpdateQuantity and Cart/RemoveItem are now server-side Repeater commands.
    //
    // ASMX migration (Phase 2): display prices come from CartService.asmx/Price
    // (server-authoritative) via AsmxApi; Update/Remove are pure session list
    // operations. The backend is a hard dependency.
    public partial class CartTable : BaseControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Bind();
            }
        }

        public void Bind()
        {
            var cart = AsmxApi.PriceCart(SessionBase.GetCart());
            pnlEmpty.Visible = cart.Items.Count == 0;
            pnlItems.Visible = cart.Items.Count > 0;
            rptItems.DataSource = cart.Items;
            rptItems.DataBind();
            litTotal.Text = cart.TotalPrice.ToString("C");
        }

        protected void rptItems_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int productId = Convert.ToInt32(e.CommandArgument);
            var cart = SessionBase.GetCart();
            var line = cart.Items.FirstOrDefault(i => i.ProductId == productId);

            if (e.CommandName == "Remove")
            {
                if (line != null)
                {
                    cart.Items.Remove(line);
                }
            }
            else if (e.CommandName == "Update")
            {
                var txtQty = (TextBox)e.Item.FindControl("txtQty");
                int quantity;
                int.TryParse(txtQty.Text, out quantity);
                if (line != null)
                {
                    if (quantity <= 0)
                    {
                        cart.Items.Remove(line);
                    }
                    else
                    {
                        line.Quantity = quantity;
                    }
                }
            }

            SessionBase.SaveCart(cart);
            Bind();
        }
    }
}
