<%@ Page Title="Checkout - Shipping" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Shipping.aspx.cs" Inherits="Ecommerce.Web.Checkout.Shipping" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <h2>Checkout &mdash; Step 2 of 3: Shipping</h2>
    <asp:ValidationSummary ID="vs" runat="server" CssClass="text-danger" ValidationGroup="Checkout" ShowMessageBox="false" />

    <asp:RadioButtonList ID="rblShipping" runat="server" RepeatLayout="Flow" CssClass="radio" />
    <asp:RequiredFieldValidator runat="server" ControlToValidate="rblShipping" ValidationGroup="Checkout"
        CssClass="text-danger" Display="Dynamic" ErrorMessage="Please choose a shipping method." />

    <div style="margin-top:15px;">
        <asp:Button ID="btnContinue" runat="server" Text="Continue to Payment" CssClass="btn btn-primary"
            OnClick="btnContinue_Click" ValidationGroup="Checkout" />
        <asp:HyperLink runat="server" NavigateUrl="~/Checkout/Address.aspx">&laquo; Back to address</asp:HyperLink>
    </div>
</asp:Content>
