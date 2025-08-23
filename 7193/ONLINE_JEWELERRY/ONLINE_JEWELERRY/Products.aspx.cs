using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using ONLINE_JEWELERRY.Models;
using ONLINE_JEWELERRY.Data;

namespace ONLINE_JEWELERRY
{
    public partial class Products : Page
    {
        private JewelryStoreDB db = new JewelryStoreDB();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCategories();
                LoadProducts();
            }
        }

        private void LoadCategories()
        {
            try
            {
                var categories = db.GetAllCategories();
                foreach (var category in categories)
                {
                    ddlCategory.Items.Add(new ListItem(category.CategoryName, category.CategoryID.ToString()));
                }
            }
            catch (Exception ex)
            {
                // Handle error
            }
        }

        private void LoadProducts()
        {
            try
            {
                var products = db.GetAllProducts();
                var filteredProducts = FilterAndSortProducts(products);
                DisplayProducts(filteredProducts);
            }
            catch (Exception ex)
            {
                noProductsMessage.Visible = true;
                productsContainer.Visible = false;
            }
        }

        private List<Product> FilterAndSortProducts(List<Product> products)
        {
            var filteredProducts = products.AsEnumerable();

            // Apply search filter
            if (!string.IsNullOrEmpty(txtSearch.Text))
            {
                var searchTerm = txtSearch.Text.ToLower();
                filteredProducts = filteredProducts.Where(p => 
                    p.ProductName.ToLower().Contains(searchTerm) || 
                    p.Description.ToLower().Contains(searchTerm) ||
                    p.CategoryName.ToLower().Contains(searchTerm));
            }

            // Apply category filter
            if (ddlCategory.SelectedValue != "0")
            {
                var categoryId = int.Parse(ddlCategory.SelectedValue);
                filteredProducts = filteredProducts.Where(p => p.CategoryID == categoryId);
            }

            // Apply sorting
            switch (ddlSort.SelectedValue)
            {
                case "price_asc":
                    filteredProducts = filteredProducts.OrderBy(p => p.Price);
                    break;
                case "price_desc":
                    filteredProducts = filteredProducts.OrderByDescending(p => p.Price);
                    break;
                case "name_asc":
                    filteredProducts = filteredProducts.OrderBy(p => p.ProductName);
                    break;
                case "name_desc":
                    filteredProducts = filteredProducts.OrderByDescending(p => p.ProductName);
                    break;
                default:
                    filteredProducts = filteredProducts.OrderBy(p => p.ProductName);
                    break;
            }

            return filteredProducts.ToList();
        }

        private void DisplayProducts(List<Product> products)
        {
            productsContainer.Controls.Clear();

            if (products.Count == 0)
            {
                noProductsMessage.Visible = true;
                productsContainer.Visible = false;
                return;
            }

            noProductsMessage.Visible = false;
            productsContainer.Visible = true;

            foreach (var product in products)
            {
                var productHtml = $@"
                    <div class='col-lg-4 col-md-6 mb-4'>
                        <div class='card h-100 product-card'>
                            <div class='product-image'>
                                💎
                            </div>
                            <div class='card-body'>
                                <h5 class='card-title'>{product.ProductName}</h5>
                                <span class='badge bg-secondary category-badge'>{product.CategoryName}</span>
                                <p class='card-text mt-2'>{product.Description.Substring(0, Math.Min(100, product.Description.Length))}...</p>
                                <p class='price'>${product.Price:F2}</p>
                                <div class='d-flex justify-content-between align-items-center'>
                                    <a href='ProductDetail.aspx?id={product.ProductID}' class='btn btn-primary'>View Details</a>
                                    <small class='text-muted'>Stock: {product.StockQuantity}</small>
                                </div>
                            </div>
                        </div>
                    </div>";

                productsContainer.Controls.Add(new LiteralControl(productHtml));
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            LoadProducts();
        }

        protected void ddlCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadProducts();
        }

        protected void ddlSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadProducts();
        }
    }
}
