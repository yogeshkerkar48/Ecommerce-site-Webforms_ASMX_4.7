<%@ Page Title="Checkout - Payment" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Payment.aspx.cs" Inherits="Ecommerce.Web.Checkout.Payment" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <h2>Checkout &mdash; Step 3 of 3: Payment</h2>

    <div class="well">
        Cart: <strong><asp:Literal ID="litCartTotal" runat="server" /></strong> +
        Shipping: <strong><asp:Literal ID="litShipping" runat="server" /></strong> =
        Total: <strong><asp:Literal ID="litGrandTotal" runat="server" /></strong>
    </div>

    <asp:ValidationSummary ID="vs" runat="server" CssClass="text-danger" ValidationGroup="Checkout" ShowMessageBox="false" />

    <div class="form-group">
        <asp:Label runat="server" AssociatedControlID="txtCardName">Name on card</asp:Label>
        <asp:TextBox ID="txtCardName" runat="server" CssClass="form-control" />
        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtCardName" ValidationGroup="Checkout"
            CssClass="text-danger" Display="Dynamic" ErrorMessage="The Name on card field is required." />
    </div>
    <div class="form-group">
        <asp:Label runat="server" AssociatedControlID="txtCardNumber">Card number</asp:Label>
        <asp:TextBox ID="txtCardNumber" runat="server" CssClass="form-control" autocomplete="off" />
        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtCardNumber" ValidationGroup="Checkout"
            CssClass="text-danger" Display="Dynamic" ErrorMessage="The Card number field is required." />
        <asp:RegularExpressionValidator runat="server" ControlToValidate="txtCardNumber" ValidationGroup="Checkout"
            CssClass="text-danger" Display="Dynamic" ErrorMessage="Enter a valid card number."
            ValidationExpression="^\d{13,19}$" />
    </div>
    <div class="form-group">
        <asp:Label runat="server" AssociatedControlID="txtExpiry">Expiry</asp:Label>
        <asp:TextBox ID="txtExpiry" runat="server" CssClass="form-control" placeholder="MM/YY" />
        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtExpiry" ValidationGroup="Checkout"
            CssClass="text-danger" Display="Dynamic" ErrorMessage="The Expiry field is required." />
        <asp:RegularExpressionValidator runat="server" ControlToValidate="txtExpiry" ValidationGroup="Checkout"
            CssClass="text-danger" Display="Dynamic" ErrorMessage="Use MM/YY"
            ValidationExpression="^(0[1-9]|1[0-2])/\d{2}$" />
    </div>
    <div class="form-group">
        <asp:Label runat="server" AssociatedControlID="txtCvv">CVV</asp:Label>
        <asp:TextBox ID="txtCvv" runat="server" CssClass="form-control" autocomplete="off" />
        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtCvv" ValidationGroup="Checkout"
            CssClass="text-danger" Display="Dynamic" ErrorMessage="The CVV field is required." />
        <asp:RegularExpressionValidator runat="server" ControlToValidate="txtCvv" ValidationGroup="Checkout"
            CssClass="text-danger" Display="Dynamic" ErrorMessage="3-4 digits"
            ValidationExpression="^\d{3,4}$" />
    </div>
    <asp:Button ID="btnPlaceOrder" runat="server" Text="Place Order" CssClass="btn btn-success"
        OnClick="btnPlaceOrder_Click" ValidationGroup="Checkout" />
    <asp:Label ID="lblFailure" runat="server" CssClass="text-danger" Visible="false" />
    <asp:HyperLink runat="server" NavigateUrl="~/Checkout/Shipping.aspx">&laquo; Back to shipping</asp:HyperLink>
</asp:Content>
