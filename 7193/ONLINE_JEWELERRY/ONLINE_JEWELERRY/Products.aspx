<%@ Page Title="Products" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Products.aspx.cs" Inherits="ONLINE_JEWELERRY.Products" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container mt-4">
        <h1 class="mb-4">Our Products</h1>
        
        <!-- Search and Filter Section -->
        <div class="row mb-4">
            <div class="col-md-6">
                <div class="input-group">
                    <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="Search products..."></asp:TextBox>
                    <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="btnSearch_Click" />
                </div>
            </div>
            <div class="col-md-3">
                <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlCategory_SelectedIndexChanged">
                    <asp:ListItem Text="All Categories" Value="0" />
                </asp:DropDownList>
            </div>
            <div class="col-md-3">
                <asp:DropDownList ID="ddlSort" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlSort_SelectedIndexChanged">
                    <asp:ListItem Text="Sort by" Value="" />
                    <asp:ListItem Text="Price: Low to High" Value="price_asc" />
                    <asp:ListItem Text="Price: High to Low" Value="price_desc" />
                    <asp:ListItem Text="Name: A to Z" Value="name_asc" />
                    <asp:ListItem Text="Name: Z to A" Value="name_desc" />
                </asp:DropDownList>
            </div>
        </div>

        <!-- Products Grid -->
        <div class="row" id="productsContainer" runat="server">
            <!-- Products will be loaded dynamically -->
        </div>

        <!-- No Products Message -->
        <div class="row" id="noProductsMessage" runat="server" visible="false">
            <div class="col-12 text-center">
                <h3>No products found</h3>
                <p>Try adjusting your search criteria or browse all categories.</p>
                <a href="Products.aspx" class="btn btn-primary">View All Products</a>
            </div>
        </div>
    </div>

    <style>
        .product-card {
            transition: transform 0.3s ease, box-shadow 0.3s ease;
            border: 1px solid #e9ecef;
        }
        
        .product-card:hover {
            transform: translateY(-5px);
            box-shadow: 0 8px 25px rgba(0,0,0,0.15);
        }
        
        .product-image {
            height: 200px;
            background-color: #f8f9fa;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 3rem;
        }
        
        .price {
            font-size: 1.25rem;
            font-weight: bold;
            color: #28a745;
        }
        
        .category-badge {
            font-size: 0.8rem;
        }
    </style>

</asp:Content>
