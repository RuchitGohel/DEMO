using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ONLINE_JEWELERRY.Models;
using ONLINE_JEWELERRY.Data;

namespace ONLINE_JEWELERRY
{
    public partial class _Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadFeaturedProducts();
            }
        }

        private void LoadFeaturedProducts()
        {
            try
            {
                var db = new JewelryStoreDB();
                var products = db.GetAllProducts().Take(6).ToList(); // Show first 6 products as featured

                foreach (var product in products)
                {
                    var productHtml = $@"
                        <div class='col-lg-4 col-md-6 mb-4'>
                            <div class='card h-100 product-card'>
                                <div class='card-body text-center'>
                                    <h5 class='card-title'>{product.ProductName}</h5>
                                    <p class='card-text text-muted'>{product.CategoryName}</p>
                                    <p class='card-text'>${product.Price:F2}</p>
                                    <a href='ProductDetail.aspx?id={product.ProductID}' class='btn btn-primary'>View Details</a>
                                </div>
                            </div>
                        </div>";

                    featuredProducts.Controls.Add(new LiteralControl(productHtml));
                }
            }
            catch (Exception ex)
            {
                // Handle error gracefully
                featuredProducts.Controls.Add(new LiteralControl("<div class='col-12 text-center'><p>Featured products will be available soon.</p></div>"));
            }
        }
    }
}