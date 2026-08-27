<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="CartTable.ascx.cs" Inherits="Ecommerce.Web.Controls.CartTable" %>
<asp:Panel ID="pnlEmpty" runat="server" Visible="false">
    <p>Your cart is empty.</p>
</asp:Panel>
<asp:Panel ID="pnlItems" runat="server">
    <table class="table">
        <thead>
            <tr><th>Product</th><th>Price</th><th>Qty</th><th>Line total</th><th></th></tr>
        </thead>
        <tbody>
            <asp:Repeater ID="rptItems" runat="server" OnItemCommand="rptItems_ItemCommand">
                <ItemTemplate>
                    <tr data-product-id='<%# Eval("ProductId") %>'>
                        <td><%# Eval("Name") %></td>
                        <td><%# ((decimal)Eval("Price")).ToString("C") %></td>
                        <td>
                            <asp:TextBox ID="txtQty" runat="server" TextMode="Number" min="0"
                                CssClass="form-control cart-qty" style="width:80px" Text='<%# Eval("Quantity") %>' />
                        </td>
                        <td><%# ((decimal)Eval("LineTotal")).ToString("C") %></td>
                        <td>
                            <asp:LinkButton runat="server" CommandName="Update" CommandArgument='<%# Eval("ProductId") %>'
                                CssClass="btn btn-default btn-sm" CausesValidation="false">Update</asp:LinkButton>
                            <asp:LinkButton runat="server" CommandName="Remove" CommandArgument='<%# Eval("ProductId") %>'
                                CssClass="btn btn-danger btn-sm cart-remove" CausesValidation="false">Remove</asp:LinkButton>
                        </td>
                    </tr>
                </ItemTemplate>
            </asp:Repeater>
        </tbody>
        <tfoot>
            <tr>
                <th colspan="3" class="text-right">Total</th>
                <th><asp:Literal ID="litTotal" runat="server" /></th>
                <th></th>
            </tr>
        </tfoot>
    </table>
</asp:Panel>
