<%@ Page Title="Products" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Products.aspx.cs" Inherits="Ecommerce.Web.Products" %>
<%@ Register Src="~/Controls/ProductList.ascx" TagPrefix="uc" TagName="ProductList" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <h2>Products</h2>
    <asp:UpdatePanel ID="upProducts" runat="server">
        <ContentTemplate>
            <div class="form-inline" style="margin-bottom:15px;">
                <asp:TextBox ID="txtMinPrice" runat="server" TextMode="Number" step="0.01" CssClass="form-control" placeholder="Min price" />
                <asp:TextBox ID="txtMaxPrice" runat="server" TextMode="Number" step="0.01" CssClass="form-control" placeholder="Max price" />
                <asp:DropDownList ID="ddlSortBy" runat="server" CssClass="form-control">
                    <asp:ListItem Value="name" Text="Name" />
                    <asp:ListItem Value="price_asc" Text="Price: Low to High" />
                    <asp:ListItem Value="price_desc" Text="Price: High to Low" />
                </asp:DropDownList>
                <asp:Button ID="btnApply" runat="server" Text="Apply" CssClass="btn btn-default" OnClick="btnApply_Click" />
            </div>
            <div id="product-grid">
                <uc:ProductList ID="productList" runat="server" />
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
