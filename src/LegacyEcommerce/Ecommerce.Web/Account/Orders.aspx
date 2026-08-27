<%@ Page Title="My Orders" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Orders.aspx.cs" Inherits="Ecommerce.Web.Account.Orders" %>
<asp:Content ContentPlaceHolderID="HeadContent" runat="server">
    <link rel="stylesheet" href="<%= ResolveUrl("~/Content/DataTables/css/jquery.dataTables.min.css") %>" />
</asp:Content>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <h2>My Orders</h2>
    <asp:Panel ID="pnlEmpty" runat="server" Visible="false">
        <p>You have no orders yet. <a href="<%= ResolveUrl("~/Products.aspx") %>">Start shopping</a>.</p>
    </asp:Panel>
    <asp:Panel ID="pnlOrders" runat="server">
        <table id="orders-table" class="table table-striped">
            <thead>
                <tr><th>Order #</th><th>Date</th><th>Total</th></tr>
            </thead>
            <tbody>
                <asp:Repeater ID="rptOrders" runat="server">
                    <ItemTemplate>
                        <tr>
                            <td><%# Eval("OrderId") %></td>
                            <td><%# ((System.DateTime)Eval("CreatedUtc")).ToLocalTime().ToString("g") %></td>
                            <td><%# ((decimal)Eval("Total")).ToString("C") %></td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
            </tbody>
        </table>
    </asp:Panel>
</asp:Content>
<asp:Content ContentPlaceHolderID="ScriptsContent" runat="server">
    <script src="<%= ResolveUrl("~/Scripts/DataTables/jquery.dataTables.min.js") %>"></script>
    <script>
        $(function () { $('#orders-table').DataTable(); });
    </script>
</asp:Content>
