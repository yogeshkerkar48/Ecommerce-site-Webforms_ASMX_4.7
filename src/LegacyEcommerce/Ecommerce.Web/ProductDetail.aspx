<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ProductDetail.aspx.cs" Inherits="Ecommerce.Web.ProductDetail" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <asp:Panel ID="pnlNotFound" runat="server" Visible="false">
        <h2>Product not found</h2>
        <p><a href="Products.aspx">&laquo; Back to list</a></p>
    </asp:Panel>
    <asp:Panel ID="pnlDetail" runat="server">
        <div class="product-detail">
            <h1><asp:Literal ID="litName" runat="server" /></h1>
            <p><asp:Literal ID="litDescription" runat="server" /></p>
            <div class="gallery">
                <asp:Repeater ID="rptImages" runat="server">
                    <ItemTemplate>
                        <a href='<%# ResolveUrl((string)Eval("Url")) %>'>
                            <img src='<%# ResolveUrl((string)Eval("Url")) %>' alt='<%# Eval("Url") %>' style="max-width:150px; margin:5px;" />
                        </a>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
            <div class="variants" style="margin:15px 0;">
                <asp:DropDownList ID="ddlVariants" runat="server" CssClass="form-control" Visible="false"
                    DataTextField="Name" DataValueField="Id" />
            </div>
            <p class="price"><strong><asp:Literal ID="litPrice" runat="server" /></strong></p>
            <asp:UpdatePanel ID="upAdd" runat="server">
                <ContentTemplate>
                    <asp:Button ID="btnAdd" runat="server" CssClass="add-to-cart-btn btn btn-primary"
                        Text="Add to Cart" OnClick="btnAdd_Click" CausesValidation="false" />
                    <asp:Label ID="lblAdded" runat="server" CssClass="text-success" Visible="false">Added to cart.</asp:Label>
                </ContentTemplate>
            </asp:UpdatePanel>
            <p style="margin-top:15px;"><a href="Products.aspx">&laquo; Back to list</a></p>
        </div>
    </asp:Panel>
</asp:Content>
