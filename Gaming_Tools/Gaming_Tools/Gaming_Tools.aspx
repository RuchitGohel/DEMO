<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Gaming_Tools.aspx.cs" Inherits="Gaming_Tools.Gaming_Tools" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:ListBox ID="ListBox1" runat="server" Height="222px">
                <asp:ListItem>Tool1</asp:ListItem>
                <asp:ListItem>Tool2</asp:ListItem>
                <asp:ListItem>Tool3</asp:ListItem>
                <asp:ListItem>Tool4</asp:ListItem>
                <asp:ListItem>Tool5</asp:ListItem>
            </asp:ListBox>
            <asp:Button ID="Button1" runat="server" Text=">" OnClick="Button1_Click" />
            <asp:Button ID="Button2" runat="server" Text=">>" OnClick="Button2_Click" />
            <asp:Button ID="Button3" runat="server" Text="<<" OnClick="Button3_Click" />
            <asp:Button ID="Button4" runat="server" Text="<" OnClick="Button4_Click" />
            <asp:ListBox ID="ListBox2" runat="server" Height="215px">
            </asp:ListBox>
        </div>
    </form>
</body>
</html>
