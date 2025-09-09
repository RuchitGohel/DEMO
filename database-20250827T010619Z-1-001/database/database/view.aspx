<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="view.aspx.cs" Inherits="database.view" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Database</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" BackColor="#CCCCCC" BorderColor="#999999" BorderStyle="Solid" BorderWidth="3px" CellPadding="4" CellSpacing="2" DataKeyNames="Id" EmptyDataText="There are no data records to display." ForeColor="Black" Height="217px" Width="260px" DataSourceID="SqlDataSource1">
                <Columns>
                    <asp:BoundField DataField="Id" HeaderText="Id" ReadOnly="True" SortExpression="Id" />
                    <asp:BoundField DataField="Name" HeaderText="Name" SortExpression="Name" />
                    <asp:BoundField DataField="City" HeaderText="City" SortExpression="City" />
                </Columns>
                <FooterStyle BackColor="#CCCCCC" />
                <HeaderStyle BackColor="Black" Font-Bold="True" ForeColor="White" />
                <PagerStyle BackColor="#CCCCCC" ForeColor="Black" HorizontalAlign="Left" />
                <RowStyle BackColor="White" />
                <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
                <SortedAscendingCellStyle BackColor="#F1F1F1" />
                <SortedAscendingHeaderStyle BackColor="#808080" />
                <SortedDescendingCellStyle BackColor="#CAC9C9" />
                <SortedDescendingHeaderStyle BackColor="#383838" />
            </asp:GridView>
            <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:studConnectionString1 %>" DeleteCommand="DELETE FROM [info] WHERE [Id] = @Id" InsertCommand="INSERT INTO [info] ([Id], [Name], [City]) VALUES (@Id, @Name, @City)" ProviderName="<%$ ConnectionStrings:studConnectionString1.ProviderName %>" SelectCommand="SELECT [Id], [Name], [City] FROM [info]" UpdateCommand="UPDATE [info] SET [Name] = @Name, [City] = @City WHERE [Id] = @Id">
                <DeleteParameters>
                    <asp:Parameter Name="Id" Type="Int32" />
                </DeleteParameters>
                <InsertParameters>
                    <asp:Parameter Name="Id" Type="Int32" />
                    <asp:Parameter Name="Name" Type="String" />
                    <asp:Parameter Name="City" Type="String" />
                </InsertParameters>
                <UpdateParameters>
                    <asp:Parameter Name="Name" Type="String" />
                    <asp:Parameter Name="City" Type="String" />
                    <asp:Parameter Name="Id" Type="Int32" />
                </UpdateParameters>
            </asp:SqlDataSource>
            <br>
            <h2> EMP Data Table</h2>
            <p> 
                <asp:GridView ID="GridView2" runat="server" AllowSorting="True" AutoGenerateColumns="False" BackColor="#CCCCCC" BorderColor="#999999" BorderStyle="Solid" BorderWidth="3px" CellPadding="4" CellSpacing="2" DataKeyNames="EmpId" DataSourceID="SqlDataSource2" EmptyDataText="There are no data records to display." ForeColor="Black" Height="270px" Width="622px">
                    <Columns>
                        <asp:CommandField ShowEditButton="True" />
                        <asp:BoundField DataField="EmpId" HeaderText="EmpId" ReadOnly="True" SortExpression="EmpId" />
                        <asp:BoundField DataField="EmpName" HeaderText="EmpName" SortExpression="EmpName" />
                        <asp:BoundField DataField="Salary" HeaderText="Salary" SortExpression="Salary" />
                        <asp:BoundField DataField="Department" HeaderText="Department" SortExpression="Department" />
                        <asp:BoundField DataField="Gender" HeaderText="Gender" SortExpression="Gender" />
                    </Columns>
                    <FooterStyle BackColor="#CCCCCC" />
                    <HeaderStyle BackColor="Black" Font-Bold="True" ForeColor="White" />
                    <PagerStyle BackColor="#CCCCCC" ForeColor="Black" HorizontalAlign="Left" />
                    <RowStyle BackColor="White" />
                    <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
                    <SortedAscendingCellStyle BackColor="#F1F1F1" />
                    <SortedAscendingHeaderStyle BackColor="#808080" />
                    <SortedDescendingCellStyle BackColor="#CAC9C9" />
                    <SortedDescendingHeaderStyle BackColor="#383838" />
                </asp:GridView>
                <asp:SqlDataSource ID="SqlDataSource2" runat="server" ConnectionString="<%$ ConnectionStrings:empConnectionString1 %>" DeleteCommand="DELETE FROM [empinfo] WHERE [EmpId] = @EmpId" InsertCommand="INSERT INTO [empinfo] ([EmpId], [EmpName], [Salary], [Department], [Gender]) VALUES (@EmpId, @EmpName, @Salary, @Department, @Gender)" ProviderName="<%$ ConnectionStrings:empConnectionString1.ProviderName %>" SelectCommand="SELECT [EmpId], [EmpName], [Salary], [Department], [Gender] FROM [empinfo]" UpdateCommand="UPDATE [empinfo] SET [EmpName] = @EmpName, [Salary] = @Salary, [Department] = @Department, [Gender] = @Gender WHERE [EmpId] = @EmpId">
                    <DeleteParameters>
                        <asp:Parameter Name="EmpId" Type="Int32" />
                    </DeleteParameters>
                    <InsertParameters>
                        <asp:Parameter Name="EmpId" Type="Int32" />
                        <asp:Parameter Name="EmpName" Type="String" />
                        <asp:Parameter Name="Salary" Type="Int32" />
                        <asp:Parameter Name="Department" Type="String" />
                        <asp:Parameter Name="Gender" Type="String" />
                    </InsertParameters>
                    <UpdateParameters>
                        <asp:Parameter Name="EmpName" Type="String" />
                        <asp:Parameter Name="Salary" Type="Int32" />
                        <asp:Parameter Name="Department" Type="String" />
                        <asp:Parameter Name="Gender" Type="String" />
                        <asp:Parameter Name="EmpId" Type="Int32" />
                    </UpdateParameters>
                </asp:SqlDataSource>
            </p>


        </div>
    </form>
</body>
</html>
