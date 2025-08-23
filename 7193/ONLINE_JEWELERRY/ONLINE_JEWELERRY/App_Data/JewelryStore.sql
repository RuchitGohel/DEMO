-- Jewelry Store Database Schema
-- Create database tables for Online Jewelry Store

-- Categories table
CREATE TABLE Categories (
    CategoryID INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500),
    IsActive BIT DEFAULT 1
);

-- Products table
CREATE TABLE Products (
    ProductID INT IDENTITY(1,1) PRIMARY KEY,
    ProductName NVARCHAR(200) NOT NULL,
    Description NVARCHAR(1000),
    Price DECIMAL(10,2) NOT NULL,
    CategoryID INT FOREIGN KEY REFERENCES Categories(CategoryID),
    StockQuantity INT DEFAULT 0,
    ImageURL NVARCHAR(500),
    IsActive BIT DEFAULT 1,
    CreatedDate DATETIME DEFAULT GETDATE()
);

-- Users table
CREATE TABLE Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) UNIQUE NOT NULL,
    Email NVARCHAR(100) UNIQUE NOT NULL,
    Password NVARCHAR(255) NOT NULL,
    FirstName NVARCHAR(50),
    LastName NVARCHAR(50),
    Phone NVARCHAR(20),
    Address NVARCHAR(500),
    City NVARCHAR(100),
    State NVARCHAR(100),
    ZipCode NVARCHAR(20),
    Country NVARCHAR(100),
    IsAdmin BIT DEFAULT 0,
    CreatedDate DATETIME DEFAULT GETDATE()
);

-- Orders table
CREATE TABLE Orders (
    OrderID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT FOREIGN KEY REFERENCES Users(UserID),
    OrderDate DATETIME DEFAULT GETDATE(),
    TotalAmount DECIMAL(10,2) NOT NULL,
    Status NVARCHAR(50) DEFAULT 'Pending',
    ShippingAddress NVARCHAR(500),
    PaymentMethod NVARCHAR(50),
    PaymentStatus NVARCHAR(50) DEFAULT 'Pending'
);

-- OrderDetails table
CREATE TABLE OrderDetails (
    OrderDetailID INT IDENTITY(1,1) PRIMARY KEY,
    OrderID INT FOREIGN KEY REFERENCES Orders(OrderID),
    ProductID INT FOREIGN KEY REFERENCES Products(ProductID),
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(10,2) NOT NULL,
    TotalPrice DECIMAL(10,2) NOT NULL
);

-- Shopping Cart table
CREATE TABLE ShoppingCart (
    CartID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT FOREIGN KEY REFERENCES Users(UserID),
    ProductID INT FOREIGN KEY REFERENCES Products(ProductID),
    Quantity INT NOT NULL,
    AddedDate DATETIME DEFAULT GETDATE()
);

-- Insert sample categories
INSERT INTO Categories (CategoryName, Description) VALUES
('Rings', 'Beautiful rings for all occasions'),
('Necklaces', 'Elegant necklaces and pendants'),
('Bracelets', 'Stylish bracelets and bangles'),
('Earrings', 'Dazzling earrings and studs'),
('Watches', 'Luxury watches and timepieces');

-- Insert sample products
INSERT INTO Products (ProductName, Description, Price, CategoryID, StockQuantity, ImageURL) VALUES
('Diamond Engagement Ring', 'Stunning 1-carat diamond engagement ring in white gold setting', 2999.99, 1, 10, '~/Images/Products/diamond-ring.jpg'),
('Gold Wedding Band', 'Classic 14k gold wedding band for men', 599.99, 1, 25, '~/Images/Products/gold-band.jpg'),
('Pearl Necklace', 'Elegant freshwater pearl necklace with silver clasp', 199.99, 2, 15, '~/Images/Products/pearl-necklace.jpg'),
('Silver Chain Necklace', 'Minimalist silver chain necklace', 89.99, 2, 30, '~/Images/Products/silver-chain.jpg'),
('Gold Bangle Bracelet', 'Beautiful 18k gold bangle bracelet', 399.99, 3, 12, '~/Images/Products/gold-bangle.jpg'),
('Crystal Bracelet', 'Sparkling crystal bracelet with adjustable clasp', 79.99, 3, 20, '~/Images/Products/crystal-bracelet.jpg'),
('Diamond Stud Earrings', 'Classic diamond stud earrings in white gold', 899.99, 4, 8, '~/Images/Products/diamond-studs.jpg'),
('Gold Hoop Earrings', 'Elegant gold hoop earrings', 149.99, 4, 18, '~/Images/Products/gold-hoops.jpg'),
('Luxury Watch', 'Premium Swiss-made luxury watch', 2499.99, 5, 5, '~/Images/Products/luxury-watch.jpg'),
('Silver Watch', 'Stylish silver watch with leather strap', 299.99, 5, 15, '~/Images/Products/silver-watch.jpg');

-- Insert admin user (password: admin123)
INSERT INTO Users (Username, Email, Password, FirstName, LastName, IsAdmin) VALUES
('admin', 'admin@jewelrystore.com', 'admin123', 'Admin', 'User', 1);
