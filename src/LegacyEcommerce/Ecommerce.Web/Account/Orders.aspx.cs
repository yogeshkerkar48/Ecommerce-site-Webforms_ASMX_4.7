using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Ecommerce.Core.Models;
using Ecommerce.Web.Infrastructure;
using Ecommerce.Web.Infrastructure.Asmx;

namespace Ecommerce.Web.Account
{
    // Replaces AccountController.Orders. Access is restricted to authenticated users via
    // a <location> authorization rule in Web.config (the config-based equivalent of the
    // controller's [Authorize] attribute).
    //
    // ASMX migration (Phase 3): history comes from OrdersService.asmx/GetHistory
    // with the session-held JWT (cookie guards the page, bearer guards the API).
    // A missing/expired token bounces to Login with a ReturnUrl; a backend
    // outage shows the empty list rather than an error page.
    public partial class Orders : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Bind(LoadOrders());
            }
        }

        private List<OrderSummary> LoadOrders()
        {
            var token = AsmxTokenStore.GetToken(SessionBase);
            if (string.IsNullOrEmpty(token))
            {
                RedirectToLogin();
                return new List<OrderSummary>();
            }

            try
            {
                return AsmxApi.GetOrderHistory(token);
            }
            catch (AsmxException ex)
            {
                if (ex.StatusCode == 401)
                {
                    AsmxTokenStore.Clear(SessionBase); // expired -> re-login, come back
                    RedirectToLogin();
                }
                return new List<OrderSummary>();
            }
            catch (AsmxUnavailableException)
            {
                return new List<OrderSummary>();
            }
        }

        private void Bind(List<OrderSummary> orders)
        {
            pnlEmpty.Visible = orders.Count == 0;
            pnlOrders.Visible = orders.Count > 0;
            rptOrders.DataSource = orders;
            rptOrders.DataBind();
        }

        private void RedirectToLogin()
        {
            Response.Redirect("~/Account/Login.aspx?ReturnUrl=" +
                HttpUtility.UrlEncode("~/Account/Orders.aspx"), false);
        }
    }
}
