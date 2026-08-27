<%@ Page Title="Your Cart" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Cart.aspx.cs" Inherits="Ecommerce.Web.CartPage" %>
<%@ Register Src="~/Controls/CartTable.ascx" TagPrefix="uc" TagName="CartTable" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <h2>Your Cart</h2>
    <asp:UpdatePanel ID="upCart" runat="server">
        <ContentTemplate>
            <div id="cart-table">
                <uc:CartTable ID="cartTable" runat="server" />
            </div>
            <p>
                <asp:HyperLink ID="lnkCheckout" runat="server" NavigateUrl="~/Checkout/Address.aspx" CssClass="btn btn-success">Proceed to Checkout</asp:HyperLink>
                <asp:HyperLink runat="server" NavigateUrl="~/Products.aspx">&laquo; Continue shopping</asp:HyperLink>
            </p>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
