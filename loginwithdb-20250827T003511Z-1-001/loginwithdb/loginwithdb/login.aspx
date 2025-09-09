<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="login.aspx.cs" Inherits="loginwithdb.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <center>
    <form id="form1" runat="server">
        <div>

            Enter Email ID:&nbsp;&nbsp;&nbsp;
            <br />
            <asp:TextBox ID="tb1" runat="server" Height="23px" Width="144px"></asp:TextBox>
            <br />
            <br />
            Enter Password:<br />
            <asp:TextBox ID="tb2" runat="server" Height="27px" Width="136px" EnableViewState="False" OnTextChanged="tb2_TextChanged" TextMode="Password"></asp:TextBox>
            <br />
            <br />
            Enter Name:<br />
            <asp:TextBox ID="tb3" runat="server" Height="23px" style="margin-left: 0px" Width="131px"></asp:TextBox>
            <br />
            <br />
            <asp:Button ID="btn" runat="server" OnClick="btn_Click" Text="Sign In" />
       
            <asp:Label ID="lbl" runat="server"></asp:Label>

        </div>
    </form>
        </center>
</body>
</html>
