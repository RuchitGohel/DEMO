using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using ONLINE_JEWELERRY.Models;

namespace ONLINE_JEWELERRY.Data
{
    public class JewelryStoreDB
    {
        private readonly string connectionString;

        public JewelryStoreDB()
        {
            connectionString = ConfigurationManager.ConnectionStrings["JewelryStoreConnection"].ConnectionString;
        }

        // Product methods
        public List<Product> GetAllProducts()
        {
            var products = new List<Product>();
            using (var connection = new SqlConnection(connectionString))
            {
                var command = new SqlCommand(@"
                    SELECT p.*, c.CategoryName 
                    FROM Products p 
                    INNER JOIN Categories c ON p.CategoryID = c.CategoryID 
                    WHERE p.IsActive = 1", connection);
                
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        products.Add(new Product
                        {
                            ProductID = Convert.ToInt32(reader["ProductID"]),
                            ProductName = reader["ProductName"].ToString(),
                            Description = reader["Description"].ToString(),
                            Price = Convert.ToDecimal(reader["Price"]),
                            CategoryID = Convert.ToInt32(reader["CategoryID"]),
                            CategoryName = reader["CategoryName"].ToString(),
                            StockQuantity = Convert.ToInt32(reader["StockQuantity"]),
                            ImageURL = reader["ImageURL"].ToString(),
                            IsActive = Convert.ToBoolean(reader["IsActive"]),
                            CreatedDate = Convert.ToDateTime(reader["CreatedDate"])
                        });
                    }
                }
            }
            return products;
        }

        public Product GetProductById(int productId)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                var command = new SqlCommand(@"
                    SELECT p.*, c.CategoryName 
                    FROM Products p 
                    INNER JOIN Categories c ON p.CategoryID = c.CategoryID 
                    WHERE p.ProductID = @ProductID AND p.IsActive = 1", connection);
                
                command.Parameters.AddWithValue("@ProductID", productId);
                connection.Open();
                
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Product
                        {
                            ProductID = Convert.ToInt32(reader["ProductID"]),
                            ProductName = reader["ProductName"].ToString(),
                            Description = reader["Description"].ToString(),
                            Price = Convert.ToDecimal(reader["Price"]),
                            CategoryID = Convert.ToInt32(reader["CategoryID"]),
                            CategoryName = reader["CategoryName"].ToString(),
                            StockQuantity = Convert.ToInt32(reader["StockQuantity"]),
                            ImageURL = reader["ImageURL"].ToString(),
                            IsActive = Convert.ToBoolean(reader["IsActive"]),
                            CreatedDate = Convert.ToDateTime(reader["CreatedDate"])
                        };
                    }
                }
            }
            return null;
        }

        public List<Product> GetProductsByCategory(int categoryId)
        {
            var products = new List<Product>();
            using (var connection = new SqlConnection(connectionString))
            {
                var command = new SqlCommand(@"
                    SELECT p.*, c.CategoryName 
                    FROM Products p 
                    INNER JOIN Categories c ON p.CategoryID = c.CategoryID 
                    WHERE p.CategoryID = @CategoryID AND p.IsActive = 1", connection);
                
                command.Parameters.AddWithValue("@CategoryID", categoryId);
                connection.Open();
                
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        products.Add(new Product
                        {
                            ProductID = Convert.ToInt32(reader["ProductID"]),
                            ProductName = reader["ProductName"].ToString(),
                            Description = reader["Description"].ToString(),
                            Price = Convert.ToDecimal(reader["Price"]),
                            CategoryID = Convert.ToInt32(reader["CategoryID"]),
                            CategoryName = reader["CategoryName"].ToString(),
                            StockQuantity = Convert.ToInt32(reader["StockQuantity"]),
                            ImageURL = reader["ImageURL"].ToString(),
                            IsActive = Convert.ToBoolean(reader["IsActive"]),
                            CreatedDate = Convert.ToDateTime(reader["CreatedDate"])
                        });
                    }
                }
            }
            return products;
        }

        // Category methods
        public List<Category> GetAllCategories()
        {
            var categories = new List<Category>();
            using (var connection = new SqlConnection(connectionString))
            {
                var command = new SqlCommand("SELECT * FROM Categories WHERE IsActive = 1", connection);
                connection.Open();
                
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        categories.Add(new Category
                        {
                            CategoryID = Convert.ToInt32(reader["CategoryID"]),
                            CategoryName = reader["CategoryName"].ToString(),
                            Description = reader["Description"].ToString(),
                            IsActive = Convert.ToBoolean(reader["IsActive"])
                        });
                    }
                }
            }
            return categories;
        }

        // User methods
        public User GetUserByUsername(string username)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                var command = new SqlCommand("SELECT * FROM Users WHERE Username = @Username", connection);
                command.Parameters.AddWithValue("@Username", username);
                connection.Open();
                
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new User
                        {
                            UserID = Convert.ToInt32(reader["UserID"]),
                            Username = reader["Username"].ToString(),
                            Email = reader["Email"].ToString(),
                            Password = reader["Password"].ToString(),
                            FirstName = reader["FirstName"].ToString(),
                            LastName = reader["LastName"].ToString(),
                            Phone = reader["Phone"].ToString(),
                            Address = reader["Address"].ToString(),
                            City = reader["City"].ToString(),
                            State = reader["State"].ToString(),
                            ZipCode = reader["ZipCode"].ToString(),
                            Country = reader["Country"].ToString(),
                            IsAdmin = Convert.ToBoolean(reader["IsAdmin"]),
                            CreatedDate = Convert.ToDateTime(reader["CreatedDate"])
                        };
                    }
                }
            }
            return null;
        }

        public bool CreateUser(User user)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                var command = new SqlCommand(@"
                    INSERT INTO Users (Username, Email, Password, FirstName, LastName, Phone, Address, City, State, ZipCode, Country)
                    VALUES (@Username, @Email, @Password, @FirstName, @LastName, @Phone, @Address, @City, @State, @ZipCode, @Country)", connection);
                
                command.Parameters.AddWithValue("@Username", user.Username);
                command.Parameters.AddWithValue("@Email", user.Email);
                command.Parameters.AddWithValue("@Password", user.Password);
                command.Parameters.AddWithValue("@FirstName", user.FirstName ?? "");
                command.Parameters.AddWithValue("@LastName", user.LastName ?? "");
                command.Parameters.AddWithValue("@Phone", user.Phone ?? "");
                command.Parameters.AddWithValue("@Address", user.Address ?? "");
                command.Parameters.AddWithValue("@City", user.City ?? "");
                command.Parameters.AddWithValue("@State", user.State ?? "");
                command.Parameters.AddWithValue("@ZipCode", user.ZipCode ?? "");
                command.Parameters.AddWithValue("@Country", user.Country ?? "");
                
                connection.Open();
                return command.ExecuteNonQuery() > 0;
            }
        }

        // Cart methods
        public List<CartItem> GetCartItems(int userId)
        {
            var cartItems = new List<CartItem>();
            using (var connection = new SqlConnection(connectionString))
            {
                var command = new SqlCommand(@"
                    SELECT sc.*, p.ProductName, p.Price, p.ImageURL 
                    FROM ShoppingCart sc 
                    INNER JOIN Products p ON sc.ProductID = p.ProductID 
                    WHERE sc.UserID = @UserID", connection);
                
                command.Parameters.AddWithValue("@UserID", userId);
                connection.Open();
                
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        cartItems.Add(new CartItem
                        {
                            CartID = Convert.ToInt32(reader["CartID"]),
                            UserID = Convert.ToInt32(reader["UserID"]),
                            ProductID = Convert.ToInt32(reader["ProductID"]),
                            Quantity = Convert.ToInt32(reader["Quantity"]),
                            AddedDate = Convert.ToDateTime(reader["AddedDate"]),
                            Product = new Product
                            {
                                ProductID = Convert.ToInt32(reader["ProductID"]),
                                ProductName = reader["ProductName"].ToString(),
                                Price = Convert.ToDecimal(reader["Price"]),
                                ImageURL = reader["ImageURL"].ToString()
                            }
                        });
                    }
                }
            }
            return cartItems;
        }

        public bool AddToCart(int userId, int productId, int quantity)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                // Check if item already exists in cart
                var checkCommand = new SqlCommand("SELECT CartID, Quantity FROM ShoppingCart WHERE UserID = @UserID AND ProductID = @ProductID", connection);
                checkCommand.Parameters.AddWithValue("@UserID", userId);
                checkCommand.Parameters.AddWithValue("@ProductID", productId);
                
                connection.Open();
                using (var reader = checkCommand.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        // Update existing item
                        reader.Close();
                        var updateCommand = new SqlCommand("UPDATE ShoppingCart SET Quantity = Quantity + @Quantity WHERE UserID = @UserID AND ProductID = @ProductID", connection);
                        updateCommand.Parameters.AddWithValue("@UserID", userId);
                        updateCommand.Parameters.AddWithValue("@ProductID", productId);
                        updateCommand.Parameters.AddWithValue("@Quantity", quantity);
                        return updateCommand.ExecuteNonQuery() > 0;
                    }
                }
                
                // Add new item
                var insertCommand = new SqlCommand("INSERT INTO ShoppingCart (UserID, ProductID, Quantity) VALUES (@UserID, @ProductID, @Quantity)", connection);
                insertCommand.Parameters.AddWithValue("@UserID", userId);
                insertCommand.Parameters.AddWithValue("@ProductID", productId);
                insertCommand.Parameters.AddWithValue("@Quantity", quantity);
                return insertCommand.ExecuteNonQuery() > 0;
            }
        }

        public bool RemoveFromCart(int cartId)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                var command = new SqlCommand("DELETE FROM ShoppingCart WHERE CartID = @CartID", connection);
                command.Parameters.AddWithValue("@CartID", cartId);
                connection.Open();
                return command.ExecuteNonQuery() > 0;
            }
        }

        public bool UpdateCartQuantity(int cartId, int quantity)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                var command = new SqlCommand("UPDATE ShoppingCart SET Quantity = @Quantity WHERE CartID = @CartID", connection);
                command.Parameters.AddWithValue("@CartID", cartId);
                command.Parameters.AddWithValue("@Quantity", quantity);
                connection.Open();
                return command.ExecuteNonQuery() > 0;
            }
        }

        // Order methods
        public int CreateOrder(Order order)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // Create order
                        var orderCommand = new SqlCommand(@"
                            INSERT INTO Orders (UserID, TotalAmount, Status, ShippingAddress, PaymentMethod, PaymentStatus)
                            VALUES (@UserID, @TotalAmount, @Status, @ShippingAddress, @PaymentMethod, @PaymentStatus);
                            SELECT SCOPE_IDENTITY();", connection, transaction);
                        
                        orderCommand.Parameters.AddWithValue("@UserID", order.UserID);
                        orderCommand.Parameters.AddWithValue("@TotalAmount", order.TotalAmount);
                        orderCommand.Parameters.AddWithValue("@Status", order.Status);
                        orderCommand.Parameters.AddWithValue("@ShippingAddress", order.ShippingAddress ?? "");
                        orderCommand.Parameters.AddWithValue("@PaymentMethod", order.PaymentMethod ?? "");
                        orderCommand.Parameters.AddWithValue("@PaymentStatus", order.PaymentStatus);
                        
                        int orderId = Convert.ToInt32(orderCommand.ExecuteScalar());
                        
                        // Create order details
                        foreach (var detail in order.OrderDetails)
                        {
                            var detailCommand = new SqlCommand(@"
                                INSERT INTO OrderDetails (OrderID, ProductID, Quantity, UnitPrice, TotalPrice)
                                VALUES (@OrderID, @ProductID, @Quantity, @UnitPrice, @TotalPrice)", connection, transaction);
                            
                            detailCommand.Parameters.AddWithValue("@OrderID", orderId);
                            detailCommand.Parameters.AddWithValue("@ProductID", detail.ProductID);
                            detailCommand.Parameters.AddWithValue("@Quantity", detail.Quantity);
                            detailCommand.Parameters.AddWithValue("@UnitPrice", detail.UnitPrice);
                            detailCommand.Parameters.AddWithValue("@TotalPrice", detail.TotalPrice);
                            detailCommand.ExecuteNonQuery();
                        }
                        
                        // Clear cart
                        var clearCartCommand = new SqlCommand("DELETE FROM ShoppingCart WHERE UserID = @UserID", connection, transaction);
                        clearCartCommand.Parameters.AddWithValue("@UserID", order.UserID);
                        clearCartCommand.ExecuteNonQuery();
                        
                        transaction.Commit();
                        return orderId;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public List<Order> GetUserOrders(int userId)
        {
            var orders = new List<Order>();
            using (var connection = new SqlConnection(connectionString))
            {
                var command = new SqlCommand("SELECT * FROM Orders WHERE UserID = @UserID ORDER BY OrderDate DESC", connection);
                command.Parameters.AddWithValue("@UserID", userId);
                connection.Open();
                
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        orders.Add(new Order
                        {
                            OrderID = Convert.ToInt32(reader["OrderID"]),
                            UserID = Convert.ToInt32(reader["UserID"]),
                            OrderDate = Convert.ToDateTime(reader["OrderDate"]),
                            TotalAmount = Convert.ToDecimal(reader["TotalAmount"]),
                            Status = reader["Status"].ToString(),
                            ShippingAddress = reader["ShippingAddress"].ToString(),
                            PaymentMethod = reader["PaymentMethod"].ToString(),
                            PaymentStatus = reader["PaymentStatus"].ToString()
                        });
                    }
                }
            }
            return orders;
        }

        public List<Order> GetAllOrders()
        {
            var orders = new List<Order>();
            using (var connection = new SqlConnection(connectionString))
            {
                var command = new SqlCommand(@"
                    SELECT o.*, u.Username, u.FirstName, u.LastName 
                    FROM Orders o 
                    INNER JOIN Users u ON o.UserID = u.UserID 
                    ORDER BY o.OrderDate DESC", connection);
                
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        orders.Add(new Order
                        {
                            OrderID = Convert.ToInt32(reader["OrderID"]),
                            UserID = Convert.ToInt32(reader["UserID"]),
                            OrderDate = Convert.ToDateTime(reader["OrderDate"]),
                            TotalAmount = Convert.ToDecimal(reader["TotalAmount"]),
                            Status = reader["Status"].ToString(),
                            ShippingAddress = reader["ShippingAddress"].ToString(),
                            PaymentMethod = reader["PaymentMethod"].ToString(),
                            PaymentStatus = reader["PaymentStatus"].ToString(),
                            User = new User
                            {
                                Username = reader["Username"].ToString(),
                                FirstName = reader["FirstName"].ToString(),
                                LastName = reader["LastName"].ToString()
                            }
                        });
                    }
                }
            }
            return orders;
        }
    }
}
