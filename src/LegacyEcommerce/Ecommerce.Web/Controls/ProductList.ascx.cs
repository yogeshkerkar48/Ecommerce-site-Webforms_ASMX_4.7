using System;
using System.Web.UI.WebControls;
using Ecommerce.Core.ViewModels;
using Ecommerce.Web.Infrastructure;
using Ecommerce.Web.Infrastructure.Asmx;

namespace Ecommerce.Web.Controls
{
    // Replaces MVC's _ProductList partial (and the _ProductCard partial it rendered).
    // Exposes Bind() so the hosting page (Products.aspx) can (re)populate it after a filter,
    // mirroring the old Product/Filter action returning the _ProductList fragment.
    public partial class ProductList : BaseControl
    {
        public void Bind(ProductListViewModel model)
        {
            rptProducts.DataSource = model.Products;
            rptProducts.DataBind();
            pnlEmpty.Visible = model.Products.Count == 0;
        }

        // "Add to Cart" from a product card. The mini-cart in the master refreshes
        // automatically because its UpdatePanel uses UpdateMode="Always".
        // ASMX migration (Phase 2): validates + adds via the backend (AsmxCart.AddItem).
        protected void rptProducts_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Add")
            {
                int productId = Convert.ToInt32(e.CommandArgument);
                var cart = AsmxCart.AddItem(SessionBase.GetCart(), productId, 1);
                SessionBase.SaveCart(cart);
            }
        }
    }
}
