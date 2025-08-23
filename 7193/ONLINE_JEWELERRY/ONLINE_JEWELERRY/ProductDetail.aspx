<%@ Page Title="Product Detail" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ProductDetail.aspx.cs" Inherits="ONLINE_JEWELERRY.ProductDetail" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container mt-4">
        <div class="row" id="productDetailContainer" runat="server">
            <!-- Product details will be loaded dynamically -->
        </div>
        
        <!-- Product not found message -->
        <div class="row" id="productNotFound" runat="server" visible="false">
            <div class="col-12 text-center">
                <h2>Product Not Found</h2>
                <p>The product you're looking for doesn't exist or has been removed.</p>
                <a href="Products.aspx" class="btn btn-primary">Back to Products</a>
            </div>
        </div>
    </div>

    <style>
        .product-image-large {
            height: 400px;
            background-color: #f8f9fa;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 8rem;
            border-radius: 8px;
        }
        
        .price-large {
            font-size: 2rem;
            font-weight: bold;
            color: #28a745;
        }
        
        .quantity-input {
            max-width: 100px;
        }
        
        .product-info {
            background-color: #f8f9fa;
            padding: 20px;
            border-radius: 8px;
        }
        
        .stock-status {
            font-weight: bold;
        }
        
        .stock-available {
            color: #28a745;
        }
        
        .stock-low {
            color: #ffc107;
        }
        
        .stock-out {
            color: #dc3545;
        }
    </style>

</asp:Content>
