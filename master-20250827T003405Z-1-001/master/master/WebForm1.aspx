<%@ Page Title="" Language="C#" MasterPageFile="Site1.Master" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="master.WebForm1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
     Main Page! 
    <form id="form1" runat="server">
     Enter Enrollment Number&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:TextBox ID="num" runat="server">
        </asp:TextBox>
       <br>
    Enter Name&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;
        <asp:TextBox ID="name" runat="server"></asp:TextBox>
    <br>
     <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Submit" />
    
    </form>
    
</asp:Content>
