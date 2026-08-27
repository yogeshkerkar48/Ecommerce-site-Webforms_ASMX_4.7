<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Sidebar.ascx.cs" Inherits="Ecommerce.Web.Controls.Sidebar" %>
<h4>Categories</h4>
<ul class="nav nav-pills nav-stacked">
    <li><asp:HyperLink runat="server" NavigateUrl="~/Products.aspx" Text="All" /></li>
    <asp:Repeater ID="rptCategories" runat="server">
        <ItemTemplate>
            <li>
                <asp:HyperLink runat="server"
                    NavigateUrl='<%# "~/Products.aspx?categoryId=" + Eval("Id") %>'
                    Text='<%# Eval("Name") %>' />
                <asp:Repeater runat="server" DataSource='<%# Eval("Children") %>'>
                    <HeaderTemplate><ul></HeaderTemplate>
                    <ItemTemplate>
                        <li>
                            <asp:HyperLink runat="server"
                                NavigateUrl='<%# "~/Products.aspx?categoryId=" + Eval("Id") %>'
                                Text='<%# Eval("Name") %>' />
                        </li>
                    </ItemTemplate>
                    <FooterTemplate></ul></FooterTemplate>
                </asp:Repeater>
            </li>
        </ItemTemplate>
    </asp:Repeater>
</ul>
