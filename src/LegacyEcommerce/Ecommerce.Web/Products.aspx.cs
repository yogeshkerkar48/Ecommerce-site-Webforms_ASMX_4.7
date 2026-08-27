using System;
using Ecommerce.Core.ViewModels;
using Ecommerce.Web.Infrastructure;
using Ecommerce.Web.Infrastructure.Asmx;

namespace Ecommerce.Web
{
    // Replaces ProductController.Index (full page) and Product/Filter (AJAX fragment).
    // The filter form + product grid live in one UpdatePanel, so "Apply" is an async
    // postback that re-renders the list - the Web Forms equivalent of the jQuery AJAX filter.
    //
    // ASMX migration (Phase 1): the product list now comes from
    // ProductsService.asmx/GetList on the ASMX_Vue backend instead of the local
    // Unity-resolved IProductService. The response is the same
    // ProductListViewModel, so binding is unchanged. If the backend is down we
    // bind an empty list (page renders with the "no products" panel) instead of
    // an unhandled exception / yellow screen inside the UpdatePanel.
    public partial class Products : BasePage
    {
        // CategoryId comes from the query string on first load and is preserved across
        // postbacks via ViewState (the hidden field the MVC filter form used).
        private int? CategoryId
        {
            get { return ViewState["CategoryId"] as int?; }
            set { ViewState["CategoryId"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                int cid;
                if (int.TryParse(Request.QueryString["categoryId"], out cid))
                {
                    CategoryId = cid;
                }
                LoadProducts();
            }
        }

        protected void btnApply_Click(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void LoadProducts()
        {
            var filter = new ProductFilterViewModel
            {
                CategoryId = CategoryId,
                MinPrice = ParseDecimal(txtMinPrice.Text),
                MaxPrice = ParseDecimal(txtMaxPrice.Text),
                SortBy = ddlSortBy.SelectedValue
            };

            ProductListViewModel model;
            try
            {
                model = AsmxApi.GetProducts(filter);
            }
            catch (AsmxUnavailableException)
            {
                model = new ProductListViewModel();
            }
            catch (AsmxException)
            {
                model = new ProductListViewModel();
            }
            productList.Bind(model);
        }

        private static decimal? ParseDecimal(string text)
        {
            decimal value;
            return decimal.TryParse(text, out value) ? value : (decimal?)null;
        }
    }
}
