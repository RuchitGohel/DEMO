<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="cookie1.aspx.cs" Inherits="cookie.cookie1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <center>
    <form id="form1" runat="server">
        <div>
            
            Enter Student Name 
            
            <asp:TextBox ID="name" runat="server" Height="16px" Width="159px" style="margin-right: 0px; margin-top: 28px">   </asp:TextBox>
            <br />
            Enter Enrollment Number
            <asp:TextBox ID="num" runat="server" Height="16px" Width="186px">  </asp:TextBox>
            <br />
            <asp:Button ID="Button1" runat="server" Text="Submit" OnClick="Button1_Click"/>

        </div>
    </form>
    </center>
</body>
</html>
