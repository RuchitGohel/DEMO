<%@ Page Title="Home Page" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="ONLINE_JEWELERRY._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <!-- Hero Section -->
    <div class="hero-section text-center py-5 mb-5" style="background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); color: white;">
        <div class="container">
            <h1 class="display-4 mb-4">💎 Welcome to Our Jewelry Store</h1>
            <p class="lead mb-4">Discover exquisite jewelry pieces that tell your unique story</p>
            <a href="Products.aspx" class="btn btn-light btn-lg">Shop Now</a>
        </div>
    </div>

    <!-- Featured Categories -->
    <div class="container mb-5">
        <h2 class="text-center mb-4">Shop by Category</h2>
        <div class="row">
            <div class="col-md-2 col-sm-4 col-6 mb-3">
                <div class="card text-center category-card">
                    <div class="card-body">
                        <h3>💍</h3>
                        <h5>Rings</h5>
                        <a href="Products.aspx?category=1" class="btn btn-outline-primary btn-sm">View</a>
                    </div>
                </div>
            </div>
            <div class="col-md-2 col-sm-4 col-6 mb-3">
                <div class="card text-center category-card">
                    <div class="card-body">
                        <h3>📿</h3>
                        <h5>Necklaces</h5>
                        <a href="Products.aspx?category=2" class="btn btn-outline-primary btn-sm">View</a>
                    </div>
                </div>
            </div>
            <div class="col-md-2 col-sm-4 col-6 mb-3">
                <div class="card text-center category-card">
                    <div class="card-body">
                        <h3>💫</h3>
                        <h5>Bracelets</h5>
                        <a href="Products.aspx?category=3" class="btn btn-outline-primary btn-sm">View</a>
                    </div>
                </div>
            </div>
            <div class="col-md-2 col-sm-4 col-6 mb-3">
                <div class="card text-center category-card">
                    <div class="card-body">
                        <h3>👂</h3>
                        <h5>Earrings</h5>
                        <a href="Products.aspx?category=4" class="btn btn-outline-primary btn-sm">View</a>
                    </div>
                </div>
            </div>
            <div class="col-md-2 col-sm-4 col-6 mb-3">
                <div class="card text-center category-card">
                    <div class="card-body">
                        <h3>⌚</h3>
                        <h5>Watches</h5>
                        <a href="Products.aspx?category=5" class="btn btn-outline-primary btn-sm">View</a>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <!-- Featured Products -->
    <div class="container mb-5">
        <h2 class="text-center mb-4">Featured Products</h2>
        <div class="row" id="featuredProducts" runat="server">
            <!-- Products will be loaded dynamically -->
        </div>
    </div>

    <!-- Why Choose Us -->
    <div class="container mb-5">
        <h2 class="text-center mb-4">Why Choose Us</h2>
        <div class="row">
            <div class="col-md-4 text-center mb-4">
                <div class="feature-icon mb-3">
                    <h1>🛡️</h1>
                </div>
                <h4>Quality Guarantee</h4>
                <p>All our jewelry pieces are crafted with the finest materials and come with a quality guarantee.</p>
            </div>
            <div class="col-md-4 text-center mb-4">
                <div class="feature-icon mb-3">
                    <h1>🚚</h1>
                </div>
                <h4>Free Shipping</h4>
                <p>Enjoy free shipping on all orders over $100. Fast and secure delivery to your doorstep.</p>
            </div>
            <div class="col-md-4 text-center mb-4">
                <div class="feature-icon mb-3">
                    <h1>💎</h1>
                </div>
                <h4>Certified Diamonds</h4>
                <p>All our diamonds are certified and ethically sourced from trusted suppliers worldwide.</p>
            </div>
        </div>
    </div>

    <style>
        .hero-section {
            min-height: 400px;
            display: flex;
            align-items: center;
        }
        
        .category-card {
            transition: transform 0.3s ease;
            border: 1px solid #e9ecef;
        }
        
        .category-card:hover {
            transform: translateY(-5px);
            box-shadow: 0 4px 15px rgba(0,0,0,0.1);
        }
        
        .feature-icon h1 {
            font-size: 3rem;
        }
    </style>

</asp:Content>
