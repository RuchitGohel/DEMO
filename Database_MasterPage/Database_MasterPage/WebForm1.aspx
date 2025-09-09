<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="Database_MasterPage.WebForm1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">    
    <div>
        Enter name: &nbsp;&nbsp;<asp:TextBox ID="Txtnm" runat="server" OnTextChanged="Txtnm_TextChanged" style="height: 25px"></asp:TextBox><br/><br/>
        Enter city: &nbsp;&nbsp;<asp:TextBox ID="TxtCity" runat="server" OnTextChanged="TxtCity_TextChanged"></asp:TextBox><br/><br/>
        <asp:Button ID="Insert" runat="server" Text="Button" OnClick="Insert_Click" />&nbsp;&nbsp;<asp:Label ID="MsgLbl" runat="server" Text="Label"></asp:Label>
    </div>
</asp:Content>
