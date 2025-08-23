using System;
using System.Web;
using ONLINE_JEWELERRY.Data;

namespace ONLINE_JEWELERRY
{
    public partial class AddToCart : System.Web.UI.Page
    {
        private JewelryStoreDB db = new JewelryStoreDB();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.RequestType == "POST")
            {
                ProcessAddToCart();
            }
            else
            {
                Response.Redirect("Products.aspx");
            }
        }

        private void ProcessAddToCart()
        {
            try
            {
                // Check if user is logged in
                if (Session["UserID"] == null)
                {
                    Response.Redirect("Login.aspx?returnUrl=" + HttpUtility.UrlEncode(Request.UrlReferrer?.ToString() ?? "Products.aspx"));
                    return;
                }

                int userId = Convert.ToInt32(Session["UserID"]);
                string productIdParam = Request.Form["productId"];
                string quantityParam = Request.Form["quantity"];

                if (string.IsNullOrEmpty(productIdParam) || string.IsNullOrEmpty(quantityParam))
                {
                    Response.Redirect("Products.aspx");
                    return;
                }

                if (!int.TryParse(productIdParam, out int productId) || !int.TryParse(quantityParam, out int quantity))
                {
                    Response.Redirect("Products.aspx");
                    return;
                }

                if (quantity <= 0)
                {
                    Response.Redirect("Products.aspx");
                    return;
                }

                // Add to cart
                bool success = db.AddToCart(userId, productId, quantity);

                if (success)
                {
                    // Redirect to cart with success message
                    Response.Redirect("Cart.aspx?message=added");
                }
                else
                {
                    // Redirect to cart with error message
                    Response.Redirect("Cart.aspx?message=error");
                }
            }
            catch (Exception ex)
            {
                // Redirect to products page on error
                Response.Redirect("Products.aspx");
            }
        }
    }
}
