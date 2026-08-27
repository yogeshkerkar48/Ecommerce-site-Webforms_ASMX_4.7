<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ProductList.ascx.cs" Inherits="Ecommerce.Web.Controls.ProductList" %>
<div class="row">
    <asp:Repeater ID="rptProducts" runat="server" OnItemCommand="rptProducts_ItemCommand">
        <ItemTemplate>
            <div class="col-md-4">
                <div class="product-card" data-product-id='<%# Eval("Id") %>'>
                    <asp:HyperLink runat="server" NavigateUrl='<%# "~/ProductDetail.aspx?id=" + Eval("Id") %>'>
                        <img src='<%# ResolveUrl((string)Eval("ThumbnailUrl")) %>' alt='<%# Eval("Name") %>' />
                        <h4><%# Eval("Name") %></h4>
                    </asp:HyperLink>
                    <span class="price"><%# ((decimal)Eval("Price")).ToString("C") %></span>
                    <asp:LinkButton runat="server" CssClass="add-to-cart-btn btn btn-primary"
                        CommandName="Add" CommandArgument='<%# Eval("Id") %>'
                        CausesValidation="false">Add to Cart</asp:LinkButton>
                </div>
            </div>
        </ItemTemplate>
    </asp:Repeater>
</div>
<asp:Panel ID="pnlEmpty" runat="server" Visible="false">
    <p>No products match your filter.</p>
</asp:Panel>
