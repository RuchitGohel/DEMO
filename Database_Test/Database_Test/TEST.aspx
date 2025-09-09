<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TEST.aspx.cs" Inherits="Database_Test.TEST" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>

            Enter name: &nbsp;&nbsp;<asp:TextBox ID="TextBox1" runat="server" OnTextChanged="TextBox1_TextChanged"></asp:TextBox>
            <br/><br/>
            Enter city: &nbsp;&nbsp;<asp:TextBox ID="TextBox2" runat="server" OnTextChanged="TextBox2_TextChanged"></asp:TextBox>
            <br/><br/>
            <asp:Button ID="Btn" runat="server" Text="Insert" OnClick="Btn_Click" />
        &nbsp;&nbsp;&nbsp;
            <asp:Label ID="MsgLbl" runat="server" Text="Label"></asp:Label>
        </div>
    </form>
</body>
</html>
