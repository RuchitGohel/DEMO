<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ajax.aspx.cs" Inherits="ajax.ajax" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            enter email&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:TextBox ID="txt1" runat="server"></asp:TextBox>
            <br />
            <br />
            enter password&nbsp;&nbsp;
            <asp:TextBox ID="txt2" runat="server" TextMode="Password"></asp:TextBox>
            <br />
            <br />
            enter name
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:TextBox ID="txt3" runat="server"></asp:TextBox>
            <br />
            <asp:ScriptManager ID="ScriptManager1" runat="server">
            </asp:ScriptManager>
            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
            <br />

           <asp:Button ID="btn" runat="server" Height="26px" OnClick="btn_Click" Text="Save" Width="98px" />
                <br />
                <br />
            <asp:Label ID="lbl" runat="server"></asp:Label>
                </ContentTemplate>
                </asp:UpdatePanel>
        </div>
    </form>
</body>
</html>
