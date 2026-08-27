using System;
using Ecommerce.Core.ViewModels;
using Ecommerce.Web.Infrastructure;
using Ecommerce.Web.Infrastructure.Asmx;

namespace Ecommerce.Web
{
    // Replaces ProductController.Detail. The product id arrives via query string
    // (~/ProductDetail.aspx?id=5) instead of the MVC route /Product/Detail/5.
    public partial class ProductDetail : BasePage
    {
        private int ProductId
        {
            get { return (int)(ViewState["ProductId"] ?? 0); }
            set { ViewState["ProductId"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                int id;
                if (!int.TryParse(Request.QueryString["id"], out id))
                {
                    ShowNotFound();
                    return;
                }

                var model = LookupDetail(id);
                if (model == null)
                {
                    ShowNotFound();
                    return;
                }

                ProductId = id;
                BindDetail(model);
            }
        }

        private void ShowNotFound()
        {
            pnlDetail.Visible = false;
            pnlNotFound.Visible = true;
        }

        // ASMX migration (Phase 1): detail lookup now goes to
        // ProductsService.asmx/GetDetail on the ASMX_Vue backend (returns
        // {"d":null} for an unknown id, which the client maps to null). If the
        // backend is down we fall through to the same "not found" panel rather
        // than yellow-screening.
        private static ProductDetailViewModel LookupDetail(int id)
        {
            try
            {
                return AsmxApi.GetProductDetail(id);
            }
            catch (AsmxUnavailableException)
            {
                return null;
            }
            catch (AsmxException)
            {
                return null;
            }
        }

        private void BindDetail(ProductDetailViewModel model)
        {
            Page.Title = model.Product.Name;
            litName.Text = Server.HtmlEncode(model.Product.Name);
            litDescription.Text = Server.HtmlEncode(model.Product.Description);
            litPrice.Text = model.Product.Price.ToString("C");

            rptImages.DataSource = model.Images;
            rptImages.DataBind();

            if (model.Variants.Count > 0)
            {
                ddlVariants.DataSource = model.Variants;
                ddlVariants.DataBind();
                if (model.SelectedVariantId > 0)
                {
                    ddlVariants.SelectedValue = model.SelectedVariantId.ToString();
                }
                ddlVariants.Visible = true;
            }
        }

        // Server-side equivalent of the MVC card's client-side Add-to-Cart button.
        // ASMX migration (Phase 2): validates the product and caches display data
        // via the backend (AsmxCart.AddItem).
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            var cart = AsmxCart.AddItem(SessionBase.GetCart(), ProductId, 1);
            SessionBase.SaveCart(cart);
            lblAdded.Visible = true;
        }
    }
}
