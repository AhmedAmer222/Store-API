/* =====================================================================
   STORE DATABASE - SQL Server
   Built from ERD with agreed changes:
     - Shipping table removed
     - Transactions.PaymentMethod removed
     - Addresses table removed -> address fields merged into Orders
     - Orders.OrderStatus removed
     - Product.OtherRealtiveData removed
   ===================================================================== */

CREATE DATABASE StoreDB;
GO

USE StoreDB;
GO

/* ---------------------------------------------------------------------
   ROLES
   --------------------------------------------------------------------- */
CREATE TABLE Roles (
    RoleID      INT IDENTITY(1,1) PRIMARY KEY,
    RoleName    NVARCHAR(50)  NOT NULL UNIQUE,
);
GO

/* ---------------------------------------------------------------------
   USERS
   --------------------------------------------------------------------- */
CREATE TABLE Users (
    UserID         INT IDENTITY(1,1) PRIMARY KEY,
    FirstName      NVARCHAR(50)  NOT NULL,
    LastName       NVARCHAR(50)  NOT NULL,
    Email          NVARCHAR(100) NOT NULL UNIQUE,
    UserName       NVARCHAR(50)  NOT NULL UNIQUE,
    Password       NVARCHAR(255) NOT NULL,           -- store a hash, not plaintext
    RoleID         INT NOT NULL,
    CreatedAt      DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleID) REFERENCES Roles(RoleID)
);
GO

/* ---------------------------------------------------------------------
   PRODUCT CATEGORIES
   --------------------------------------------------------------------- */
CREATE TABLE ProductCategories (
    CategoryID   INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(50) NOT NULL UNIQUE
);
GO

/* ---------------------------------------------------------------------
   PRODUCTS
   --------------------------------------------------------------------- */
CREATE TABLE Product (
    ProductID   INT IDENTITY(1,1) PRIMARY KEY,
    ProductName NVARCHAR(100)  NOT NULL UNIQUE,
    Description NVARCHAR(MAX)  NULL,
    Price       DECIMAL(10,2)  NOT NULL CHECK (Price >= 0),
    Quantity    INT            NOT NULL DEFAULT 0 CHECK (Quantity >= 0),
    CategoryID  INT            NOT NULL,
    CreatedAt   DATETIME       NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Product_Category FOREIGN KEY (CategoryID) REFERENCES ProductCategories(CategoryID)
);
GO

/* ---------------------------------------------------------------------
   PRODUCT IMAGES
   --------------------------------------------------------------------- */
CREATE TABLE ProductImages (
    ImageID    INT IDENTITY(1,1) PRIMARY KEY,
    ProductID  INT NOT NULL,
    ImageURL   NVARCHAR(255) NOT NULL,
    ImageOrder INT NOT NULL DEFAULT 0,
    IsMain     BIT NOT NULL DEFAULT 0,
    CONSTRAINT FK_ProductImages_Product FOREIGN KEY (ProductID) REFERENCES Product(ProductID) ON DELETE CASCADE,
    CONSTRAINT UQ_ProductImages_Product_Order UNIQUE (ProductID, ImageOrder)
);
GO

CREATE UNIQUE INDEX UQ_ProductImages_OneMainPerProduct
ON ProductImages(ProductID)
WHERE IsMain = 1;
GO

/* ---------------------------------------------------------------------
   CARTS  (one cart per user)
   --------------------------------------------------------------------- */
CREATE TABLE Carts (
    CartID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NOT NULL UNIQUE,
    CONSTRAINT FK_Carts_Users FOREIGN KEY (UserID) REFERENCES Users(UserID) ON DELETE CASCADE
);
GO

/* ---------------------------------------------------------------------
   CART ITEMS
   --------------------------------------------------------------------- */
CREATE TABLE CartItems (
    CartItemID INT IDENTITY(1,1) PRIMARY KEY,
    CartID     INT NOT NULL,
    ProductID  INT NOT NULL,
    Quantity   INT NOT NULL DEFAULT 1 CHECK (Quantity > 0),
    CONSTRAINT FK_CartItems_Cart FOREIGN KEY (CartID) REFERENCES Carts(CartID) ON DELETE CASCADE,
    CONSTRAINT FK_CartItems_Product FOREIGN KEY (ProductID) REFERENCES Product(ProductID),
    CONSTRAINT UQ_CartItems_Cart_Product UNIQUE (CartID, ProductID)
);
GO

/* ---------------------------------------------------------------------
   FAVORITES  (one favorites list per user)
   --------------------------------------------------------------------- */
CREATE TABLE Favorites (
    FavoriteID INT IDENTITY(1,1) PRIMARY KEY,
    UserID     INT NOT NULL UNIQUE,
    CONSTRAINT FK_Favorites_Users FOREIGN KEY (UserID) REFERENCES Users(UserID) ON DELETE CASCADE
);
GO

/* ---------------------------------------------------------------------
   FAVORITE ITEMS
   --------------------------------------------------------------------- */
CREATE TABLE FavoriteItems (
    FavoriteItemID INT IDENTITY(1,1) PRIMARY KEY,
    FavoriteID     INT NOT NULL,
    ProductID      INT NOT NULL,
    CONSTRAINT FK_FavoriteItems_Favorite FOREIGN KEY (FavoriteID) REFERENCES Favorites(FavoriteID) ON DELETE CASCADE,
    CONSTRAINT FK_FavoriteItems_Product FOREIGN KEY (ProductID) REFERENCES Product(ProductID),
    CONSTRAINT UQ_FavoriteItems_Favorite_Product UNIQUE (FavoriteID, ProductID)
);
GO

/* ---------------------------------------------------------------------
   REVIEWS  (one review per user per product)
   --------------------------------------------------------------------- */
CREATE TABLE Reviews (
    ReviewID    INT IDENTITY(1,1) PRIMARY KEY,
    UserID      INT NOT NULL,
    ProductID   INT NOT NULL,
    ReviewText  NVARCHAR(MAX) NULL,
    RatingScore INT NOT NULL CHECK (RatingScore BETWEEN 1 AND 5),
    ReviewDate  DATETIME NOT NULL DEFAULT GETDATE(),
    UpdatedAt   DATETIME NULL,
    CONSTRAINT FK_Reviews_Users FOREIGN KEY (UserID) REFERENCES Users(UserID) ON DELETE CASCADE,
    CONSTRAINT FK_Reviews_Product FOREIGN KEY (ProductID) REFERENCES Product(ProductID),
    CONSTRAINT UQ_Reviews_User_Product UNIQUE (UserID, ProductID)
);
GO

/* ---------------------------------------------------------------------
   ORDERS  (address fields merged in, OrderStatus removed)
   --------------------------------------------------------------------- */
CREATE TABLE Orders (
    OrderID    INT IDENTITY(1,1) PRIMARY KEY,
    UserID     INT NOT NULL,
    OrderDate  DATETIME NOT NULL DEFAULT GETDATE(),
    TotalPrice DECIMAL(10,2) NOT NULL CHECK (TotalPrice >= 0),
    City       NVARCHAR(100) NOT NULL,
    Street     NVARCHAR(150) NOT NULL,
    CreatedAt  DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Orders_Users FOREIGN KEY (UserID) REFERENCES Users(UserID)
);
GO

/* ---------------------------------------------------------------------
   ORDER ITEMS
   --------------------------------------------------------------------- */
CREATE TABLE OrderItems (
    OrderItemID INT IDENTITY(1,1) PRIMARY KEY,
    OrderID     INT NOT NULL,
    ProductID   INT NOT NULL,
    Quantity    INT NOT NULL CHECK (Quantity > 0),
    CONSTRAINT FK_OrderItems_Order FOREIGN KEY (OrderID) REFERENCES Orders(OrderID) ON DELETE CASCADE,
    CONSTRAINT FK_OrderItems_Product FOREIGN KEY (ProductID) REFERENCES Product(ProductID),
    CONSTRAINT UQ_OrderItems_Order_Product UNIQUE (OrderID, ProductID)
);
GO

/* ---------------------------------------------------------------------
   TRANSACTIONS  (PaymentMethod removed)
   --------------------------------------------------------------------- */
CREATE TABLE Transactions (
    TransactionID INT IDENTITY(1,1) PRIMARY KEY,
    UserID        INT NOT NULL,
    OrderID       INT NOT NULL,
    PaymentAmount DECIMAL(10,2) NOT NULL CHECK (PaymentAmount >= 0),
    Timestamp     DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Transactions_Users FOREIGN KEY (UserID) REFERENCES Users(UserID),
    CONSTRAINT FK_Transactions_Orders FOREIGN KEY (OrderID) REFERENCES Orders(OrderID)
);
GO