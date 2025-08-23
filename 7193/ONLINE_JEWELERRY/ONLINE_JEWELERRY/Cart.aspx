<%@ Page Title="Shopping Cart" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Cart.aspx.cs" Inherits="ONLINE_JEWELERRY.Cart" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container mt-4">
        <h1 class="mb-4">Shopping Cart</h1>
        
        <!-- Success/Error Messages -->
        <asp:Panel ID="messagePanel" runat="server" Visible="false" CssClass="alert alert-info">
            <asp:Literal ID="messageLiteral" runat="server"></asp:Literal>
        </asp:Panel>
        
        <!-- Cart Items -->
        <div class="row" id="cartItemsContainer" runat="server">
            <!-- Cart items will be loaded dynamically -->
        </div>
        
        <!-- Empty Cart Message -->
        <div class="row" id="emptyCartMessage" runat="server" visible="false">
            <div class="col-12 text-center">
                <h3>Your cart is empty</h3>
                <p>Start shopping to add items to your cart.</p>
                <a href="Products.aspx" class="btn btn-primary">Continue Shopping</a>
            </div>
        </div>
        
        <!-- Cart Summary -->
        <div class="row" id="cartSummary" runat="server" visible="false">
            <div class="col-md-6 offset-md-6">
                <div class="card">
                    <div class="card-body">
                        <h5 class="card-title">Cart Summary</h5>
                        <div class="d-flex justify-content-between mb-2">
                            <span>Subtotal:</span>
                            <span id="subtotalLiteral" runat="server"></span>
                        </div>
                        <div class="d-flex justify-content-between mb-2">
                            <span>Tax (8.5%):</span>
                            <span id="taxLiteral" runat="server"></span>
                        </div>
                        <hr>
                        <div class="d-flex justify-content-between mb-3">
                            <strong>Total:</strong>
                            <strong id="totalLiteral" runat="server"></strong>
                        </div>
                        <a href="Checkout.aspx" class="btn btn-success btn-lg w-100">Proceed to Checkout</a>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <style>
        .cart-item {
            border: 1px solid #e9ecef;
            border-radius: 8px;
            padding: 20px;
            margin-bottom: 20px;
        }
        
        .cart-item-image {
            width: 100px;
            height: 100px;
            background-color: #f8f9fa;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 2rem;
            border-radius: 8px;
        }
        
        .quantity-controls {
            display: flex;
            align-items: center;
            gap: 10px;
        }
        
        .quantity-input {
            width: 60px;
            text-align: center;
        }
        
        .remove-btn {
            color: #dc3545;
            border: none;
            background: none;
            font-size: 1.2rem;
        }
        
        .remove-btn:hover {
            color: #c82333;
        }
    </style>

</asp:Content>
