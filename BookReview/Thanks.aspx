<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Thanks.aspx.cs" Inherits="BookReview.Thanks" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Label ID="lblThanks" runat="server" Text="Label"></asp:Label>
        </div>
        <asp:Label ID="lblMsg" runat="server" Text="Label"></asp:Label>
        <br />
        <asp:Label ID="lblCount" runat="server" Text="Label"></asp:Label>
        <br />
        <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="~/Home.aspx">Back to books</asp:HyperLink>
    </form>
</body>
</html>
