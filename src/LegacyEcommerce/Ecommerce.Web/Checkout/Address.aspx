<%@ Page Title="Checkout - Address" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Address.aspx.cs" Inherits="Ecommerce.Web.Checkout.Address" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <h2>Checkout &mdash; Step 1 of 3: Address</h2>
    <asp:ValidationSummary ID="vs" runat="server" CssClass="text-danger" ValidationGroup="Checkout" ShowMessageBox="false" />

    <div class="form-group">
        <asp:Label runat="server" AssociatedControlID="txtFullName">Full name</asp:Label>
        <asp:TextBox ID="txtFullName" runat="server" CssClass="form-control" />
        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtFullName" ValidationGroup="Checkout"
            CssClass="text-danger" Display="Dynamic" ErrorMessage="The Full name field is required." />
    </div>
    <div class="form-group">
        <asp:Label runat="server" AssociatedControlID="txtEmail">Email</asp:Label>
        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" />
        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEmail" ValidationGroup="Checkout"
            CssClass="text-danger" Display="Dynamic" ErrorMessage="The Email field is required." />
        <asp:RegularExpressionValidator runat="server" ControlToValidate="txtEmail" ValidationGroup="Checkout"
            CssClass="text-danger" Display="Dynamic" ErrorMessage="Enter a valid email address."
            ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$" />
    </div>
    <div class="form-group">
        <asp:Label runat="server" AssociatedControlID="txtAddressLine">Address</asp:Label>
        <asp:TextBox ID="txtAddressLine" runat="server" CssClass="form-control" />
        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtAddressLine" ValidationGroup="Checkout"
            CssClass="text-danger" Display="Dynamic" ErrorMessage="The Address field is required." />
    </div>
    <div class="form-group">
        <asp:Label runat="server" AssociatedControlID="txtCity">City</asp:Label>
        <asp:TextBox ID="txtCity" runat="server" CssClass="form-control" />
        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtCity" ValidationGroup="Checkout"
            CssClass="text-danger" Display="Dynamic" ErrorMessage="The City field is required." />
    </div>
    <div class="form-group">
        <asp:Label runat="server" AssociatedControlID="txtPostalCode">Postal code</asp:Label>
        <asp:TextBox ID="txtPostalCode" runat="server" CssClass="form-control" />
        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPostalCode" ValidationGroup="Checkout"
            CssClass="text-danger" Display="Dynamic" ErrorMessage="The Postal code field is required." />
    </div>
    <div class="form-group">
        <asp:Label runat="server" AssociatedControlID="txtCountry">Country</asp:Label>
        <asp:TextBox ID="txtCountry" runat="server" CssClass="form-control" />
        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtCountry" ValidationGroup="Checkout"
            CssClass="text-danger" Display="Dynamic" ErrorMessage="The Country field is required." />
    </div>
    <asp:Button ID="btnContinue" runat="server" Text="Continue to Shipping" CssClass="btn btn-primary"
        OnClick="btnContinue_Click" ValidationGroup="Checkout" />
    <asp:HyperLink runat="server" NavigateUrl="~/Cart.aspx">&laquo; Back to cart</asp:HyperLink>
</asp:Content>
