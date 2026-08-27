<%@ Page Title="Log in" Language="C#" Async="true" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="Ecommerce.Web.Account.Login" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <h2>Log in</h2>
    <asp:Label ID="lblError" runat="server" CssClass="text-danger" Visible="false" />
    <asp:ValidationSummary ID="vsLogin" runat="server" CssClass="text-danger" ValidationGroup="Login" ShowMessageBox="false" />

    <div class="form-group">
        <asp:Label runat="server" AssociatedControlID="txtEmail">Email</asp:Label>
        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" />
        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEmail" ValidationGroup="Login"
            CssClass="text-danger" Display="Dynamic" ErrorMessage="The Email field is required." />
    </div>
    <div class="form-group">
        <asp:Label runat="server" AssociatedControlID="txtPassword">Password</asp:Label>
        <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" />
        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPassword" ValidationGroup="Login"
            CssClass="text-danger" Display="Dynamic" ErrorMessage="The Password field is required." />
    </div>
    <div class="checkbox">
        <label><asp:CheckBox ID="chkRemember" runat="server" /> Remember me?</label>
    </div>
    <asp:Button ID="btnLogin" runat="server" Text="Log in" CssClass="btn btn-primary" OnClick="btnLogin_Click" ValidationGroup="Login" />
    <asp:HyperLink runat="server" NavigateUrl="~/Account/Register.aspx">Register</asp:HyperLink>
</asp:Content>
