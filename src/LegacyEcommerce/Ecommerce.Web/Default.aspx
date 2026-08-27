<%@ Page Title="Home" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="Ecommerce.Web.Default" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div class="jumbotron">
        <h1>&#128722; Legacy Store</h1>
        <p class="lead">.NET Framework 4.7 &middot; ASP.NET Web Forms &middot; Master Pages &middot; UpdatePanel &middot; SQL Server Express</p>
        <p>
            <asp:HyperLink runat="server" NavigateUrl="~/Products.aspx" CssClass="btn btn-primary btn-lg">Shop the catalog &raquo;</asp:HyperLink>
        </p>
    </div>
</asp:Content>
