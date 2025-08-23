using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using ONLINE_JEWELERRY.Models;
using ONLINE_JEWELERRY.Data;

namespace ONLINE_JEWELERRY
{
    public partial class Cart : Page
    {
        private JewelryStoreDB db = new JewelryStoreDB();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCart();
                ShowMessages();
            }
        }

        private void ShowMessages()
        {
            string message = Request.QueryString["message"];
            if (!string.IsNullOrEmpty(message))
            {
                messagePanel.Visible = true;
                switch (message)
                {
                    case "added":
                        messageLiteral.Text = "Product added to cart successfully!";
                        break;
                    case "removed":
                        messageLiteral.Text = "Product removed from cart successfully!";
                        break;
                    case "updated":
                        messageLiteral.Text = "Cart updated successfully!";
                        break;
                    case "error":
                        messageLiteral.Text = "An error occurred. Please try again.";
                        messagePanel.CssClass = "alert alert-danger";
                        break;
                }
            }
        }

        private void LoadCart()
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("Login.aspx?returnUrl=" + Server.UrlEncode(Request.Url.ToString()));
                return;
            }

            try
            {
                int userId = Convert.ToInt32(Session["UserID"]);
                var cartItems = db.GetCartItems(userId);

                if (cartItems.Count == 0)
                {
                    ShowEmptyCart();
                    return;
                }

                DisplayCartItems(cartItems);
                CalculateAndDisplaySummary(cartItems);
            }
            catch (Exception ex)
            {
                ShowEmptyCart();
            }
        }

        private void DisplayCartItems(List<CartItem> cartItems)
        {
            cartItemsContainer.Controls.Clear();

            foreach (var item in cartItems)
            {
                var itemHtml = $@"
                    <div class='col-12'>
                        <div class='cart-item'>
                            <div class='row align-items-center'>
                                <div class='col-md-2'>
                                    <div class='cart-item-image'>
                                        💎
                                    </div>
                                </div>
                                <div class='col-md-4'>
                                    <h5>{item.Product.ProductName}</h5>
                                    <p class='text-muted'>${item.Product.Price:F2} each</p>
                                </div>
                                <div class='col-md-3'>
                                    <div class='quantity-controls'>
                                        <form method='post' action='UpdateCart.aspx' style='display: inline;'>
                                            <input type='hidden' name='cartId' value='{item.CartID}' />
                                            <input type='number' name='quantity' value='{item.Quantity}' min='1' class='form-control quantity-input' />
                                            <button type='submit' class='btn btn-sm btn-outline-primary'>Update</button>
                                        </form>
                                    </div>
                                </div>
                                <div class='col-md-2'>
                                    <strong>${(item.Product.Price * item.Quantity):F2}</strong>
                                </div>
                                <div class='col-md-1'>
                                    <form method='post' action='RemoveFromCart.aspx' style='display: inline;'>
                                        <input type='hidden' name='cartId' value='{item.CartID}' />
                                        <button type='submit' class='remove-btn' onclick='return confirm(""Are you sure you want to remove this item?"")'>
                                            🗑️
                                        </button>
                                    </form>
                                </div>
                            </div>
                        </div>
                    </div>";

                cartItemsContainer.Controls.Add(new LiteralControl(itemHtml));
            }
        }

        private void CalculateAndDisplaySummary(List<CartItem> cartItems)
        {
            decimal subtotal = cartItems.Sum(item => item.Product.Price * item.Quantity);
            decimal tax = subtotal * 0.085m; // 8.5% tax
            decimal total = subtotal + tax;

            subtotalLiteral.Text = $"${subtotal:F2}";
            taxLiteral.Text = $"${tax:F2}";
            totalLiteral.Text = $"${total:F2}";

            cartSummary.Visible = true;
        }

        private void ShowEmptyCart()
        {
            cartItemsContainer.Visible = false;
            cartSummary.Visible = false;
            emptyCartMessage.Visible = true;
        }
    }
}
