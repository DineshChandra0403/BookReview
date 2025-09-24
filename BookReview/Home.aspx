<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Home.aspx.cs" Inherits="BookReview.Home" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            Book List</div>
        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns ="False">
            <Columns>
                <asp:BoundField DataField="Title" HeaderText="Book Title" />
                <asp:BoundField DataField="Author" HeaderText="Book Author" />
                <asp:TemplateField HeaderText ="Suggestions">
                    <ItemTemplate>
                        <asp:Hyperlink
                            Id="lnkView"
                            runat="server"
                            Text="Suggestion"
                            NavigateUrl='<%# Eval("Id","Suggest.aspx?id={0}") %>' />
                    </ItemTemplate>
                </asp:TemplateField> 
            </Columns>
        </asp:GridView>
    </form>
</body>
</html>
