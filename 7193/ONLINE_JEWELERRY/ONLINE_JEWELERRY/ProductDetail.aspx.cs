using System;
using System.Web.UI;
using ONLINE_JEWELERRY.Models;
using ONLINE_JEWELERRY.Data;

namespace ONLINE_JEWELERRY
{
    public partial class ProductDetail : Page
    {
        private JewelryStoreDB db = new JewelryStoreDB();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadProductDetail();
            }
        }

        private void LoadProductDetail()
        {
            try
            {
                string productIdParam = Request.QueryString["id"];
                if (string.IsNullOrEmpty(productIdParam) || !int.TryParse(productIdParam, out int productId))
                {
                    ShowProductNotFound();
                    return;
                }

                var product = db.GetProductById(productId);
                if (product == null)
                {
                    ShowProductNotFound();
                    return;
                }

                DisplayProductDetail(product);
            }
            catch (Exception ex)
            {
                ShowProductNotFound();
            }
        }

        private void DisplayProductDetail(Product product)
        {
            string stockStatusClass = GetStockStatusClass(product.StockQuantity);
            string stockStatusText = GetStockStatusText(product.StockQuantity);

            var productHtml = $@"
                <div class='col-md-6'>
                    <div class='product-image-large'>
                        💎
                    </div>
                </div>
                <div class='col-md-6'>
                    <div class='product-info'>
                        <h1>{product.ProductName}</h1>
                        <p class='text-muted'>{product.CategoryName}</p>
                        <p class='price-large'>${product.Price:F2}</p>
                        <p class='stock-status {stockStatusClass}'>{stockStatusText}</p>
                        <p class='mt-3'>{product.Description}</p>
                        
                        <div class='mt-4'>
                            <form method='post' action='AddToCart.aspx'>
                                <input type='hidden' name='productId' value='{product.ProductID}' />
                                <div class='row align-items-center'>
                                    <div class='col-auto'>
                                        <label for='quantity' class='form-label'>Quantity:</label>
                                    </div>
                                    <div class='col-auto'>
                                        <input type='number' name='quantity' id='quantity' value='1' min='1' max='{product.StockQuantity}' class='form-control quantity-input' />
                                    </div>
                                    <div class='col-auto'>
                                        <button type='submit' class='btn btn-primary btn-lg' {(product.StockQuantity <= 0 ? "disabled" : "")}>
                                            Add to Cart
                                        </button>
                                    </div>
                                </div>
                            </form>
                        </div>
                        
                        <div class='mt-4'>
                            <a href='Products.aspx' class='btn btn-outline-secondary'>Back to Products</a>
                        </div>
                    </div>
                </div>";

            productDetailContainer.Controls.Add(new LiteralControl(productHtml));
        }

        private string GetStockStatusClass(int stockQuantity)
        {
            if (stockQuantity <= 0)
                return "stock-out";
            else if (stockQuantity <= 5)
                return "stock-low";
            else
                return "stock-available";
        }

        private string GetStockStatusText(int stockQuantity)
        {
            if (stockQuantity <= 0)
                return "Out of Stock";
            else if (stockQuantity <= 5)
                return $"Only {stockQuantity} left in stock!";
            else
                return $"In Stock ({stockQuantity} available)";
        }

        private void ShowProductNotFound()
        {
            productDetailContainer.Visible = false;
            productNotFound.Visible = true;
        }
    }
}
