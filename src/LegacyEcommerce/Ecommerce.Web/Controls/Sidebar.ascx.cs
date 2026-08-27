using System;
using System.Collections.Generic;
using Ecommerce.Core.ViewModels;
using Ecommerce.Web.Infrastructure;
using Ecommerce.Web.Infrastructure.Asmx;

namespace Ecommerce.Web.Controls
{
    // Category navigation. In MVC this was the [ChildActionOnly] Product/Sidebar action
    // rendering _Sidebar with ICategoryService.GetTree(). Bound once (ViewState persists it
    // across postbacks) since the category tree is effectively static per session.
    //
    // ASMX migration (Phase 1): the tree now comes from CategoriesService.asmx/GetTree
    // on the ASMX_Vue backend. If the backend is down we bind an empty list so the
    // page still renders instead of throwing during master-page layout.
    public partial class Sidebar : BaseControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                List<CategoryNode> tree;
                try
                {
                    tree = AsmxApi.GetCategoryTree();
                }
                catch (AsmxUnavailableException)
                {
                    tree = new List<CategoryNode>();
                }
                catch (AsmxException)
                {
                    tree = new List<CategoryNode>();
                }
                rptCategories.DataSource = tree;
                rptCategories.DataBind();
            }
        }
    }
}
