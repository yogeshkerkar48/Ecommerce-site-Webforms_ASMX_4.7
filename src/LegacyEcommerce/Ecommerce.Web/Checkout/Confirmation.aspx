<%@ Page Title="Order Confirmed" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Confirmation.aspx.cs" Inherits="Ecommerce.Web.Checkout.Confirmation" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div class="jumbotron">
        <h1>&#9989; Thank you!</h1>
        <p class="lead">Your order <strong>#<asp:Literal ID="litOrderId" runat="server" /></strong> has been placed.</p>
        <p>Total charged: <strong><asp:Literal ID="litTotal" runat="server" /></strong></p>
        <asp:HyperLink runat="server" NavigateUrl="~/Products.aspx" CssClass="btn btn-primary">Continue shopping</asp:HyperLink>
    </div>
</asp:Content>
