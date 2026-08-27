<%@ Page Title="Register" Language="C#" Async="true" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="Ecommerce.Web.Account.Register" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <h2>Create an account</h2>
    <asp:Label ID="lblError" runat="server" CssClass="text-danger" Visible="false" />

    <div class="form-group">
        <asp:Label runat="server" AssociatedControlID="txtEmail">Email</asp:Label>
        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" />
        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEmail" ValidationGroup="Register"
            CssClass="text-danger" Display="Dynamic" ErrorMessage="The Email field is required." />
        <asp:RegularExpressionValidator runat="server" ControlToValidate="txtEmail" ValidationGroup="Register"
            CssClass="text-danger" Display="Dynamic" ErrorMessage="Enter a valid email address."
            ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$" />
    </div>
    <div class="form-group">
        <asp:Label runat="server" AssociatedControlID="txtFullName">Full name</asp:Label>
        <asp:TextBox ID="txtFullName" runat="server" CssClass="form-control" />
        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtFullName" ValidationGroup="Register"
            CssClass="text-danger" Display="Dynamic" ErrorMessage="The Full name field is required." />
    </div>
    <div class="form-group">
        <asp:Label runat="server" AssociatedControlID="txtPassword">Password</asp:Label>
        <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" />
        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPassword" ValidationGroup="Register"
            CssClass="text-danger" Display="Dynamic" ErrorMessage="The Password field is required." />
        <asp:RegularExpressionValidator runat="server" ControlToValidate="txtPassword" ValidationGroup="Register"
            CssClass="text-danger" Display="Dynamic" ErrorMessage="The Password must be at least 6 characters."
            ValidationExpression=".{6,100}" />
    </div>
    <div class="form-group">
        <asp:Label runat="server" AssociatedControlID="txtConfirmPassword">Confirm password</asp:Label>
        <asp:TextBox ID="txtConfirmPassword" runat="server" CssClass="form-control" TextMode="Password" />
        <asp:CompareValidator runat="server" ControlToValidate="txtConfirmPassword" ControlToCompare="txtPassword"
            ValidationGroup="Register" CssClass="text-danger" Display="Dynamic"
            ErrorMessage="The password and confirmation do not match." />
    </div>
    <asp:Button ID="btnRegister" runat="server" Text="Register" CssClass="btn btn-primary" OnClick="btnRegister_Click" ValidationGroup="Register" />
    <asp:HyperLink runat="server" NavigateUrl="~/Account/Login.aspx">Already have an account? Log in</asp:HyperLink>
</asp:Content>
