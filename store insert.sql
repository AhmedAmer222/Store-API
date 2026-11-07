/* =====================================================================
   SEED DATA - StoreDB
   Run after the schema script. Respects all FK order and constraints.
   ===================================================================== */

USE StoreDB;
GO

/* ---------------------------------------------------------------------
   ROLES
   --------------------------------------------------------------------- */
INSERT INTO Roles (RoleName) VALUES
('Admin'),
('Customer');
GO

/* ---------------------------------------------------------------------
   USERS
   --------------------------------------------------------------------- 
INSERT INTO Users (FirstName, LastName, Email, UserName, Password, RoleID) VALUES
('Ahmed',  'Salah',   'ahmed.salah@example.com',  'ahmeds',  'HASHED_PWD_1', 1),
('Sara',   'Mahmoud', 'sara.mahmoud@example.com', 'saram',   'HASHED_PWD_2', 2),
('Youssef','Ali',     'youssef.ali@example.com',  'youssefa','HASHED_PWD_3', 2);
GO*/

/* ---------------------------------------------------------------------
   PRODUCT CATEGORIES
   --------------------------------------------------------------------- */
INSERT INTO ProductCategories (CategoryName) VALUES
('Electronics'),
('Clothing'),
('Home & Kitchen');
GO

/* ---------------------------------------------------------------------
   PRODUCTS
   --------------------------------------------------------------------- */
INSERT INTO Product (ProductName, Description, Price, Quantity, CategoryID) VALUES
('Wireless Mouse',      'Ergonomic 2.4GHz wireless mouse',      299.99, 50, 1),
('Bluetooth Headphones','Over-ear noise cancelling headphones', 899.50, 30, 1),
('Men''s T-Shirt',      '100% cotton, crew neck',                149.00, 100, 2),
('Non-stick Frying Pan','26cm non-stick frying pan',             229.75, 40, 3);
GO

/* ---------------------------------------------------------------------
   PRODUCT IMAGES  (ImageOrder unique per product, only one IsMain=1 per product)
   --------------------------------------------------------------------- 
INSERT INTO ProductImages (ProductID, ImageURL, ImageOrder, IsMain) VALUES
(1, 'https://cdn.example.com/products/mouse_1.jpg',      0, 1),
(1, 'https://cdn.example.com/products/mouse_2.jpg',      1, 0),
(2, 'https://cdn.example.com/products/headphones_1.jpg', 0, 1),
(2, 'https://cdn.example.com/products/headphones_2.jpg', 1, 0),
(3, 'https://cdn.example.com/products/tshirt_1.jpg',     0, 1),
(4, 'https://cdn.example.com/products/pan_1.jpg',        0, 1);
GO*/

/* ---------------------------------------------------------------------
   CARTS  (one per user)
   --------------------------------------------------------------------- 
INSERT INTO Carts (UserID) VALUES
(2),  -- Sara's cart
(3);  -- Youssef's cart
GO*/

/* ---------------------------------------------------------------------
   CART ITEMS
   --------------------------------------------------------------------- 
INSERT INTO CartItems (CartID, ProductID, Quantity) VALUES
(1, 1, 2),   -- Sara: 2x Wireless Mouse
(1, 3, 1),   -- Sara: 1x T-Shirt
(2, 2, 1);   -- Youssef: 1x Headphones
GO*/

/* ---------------------------------------------------------------------
   FAVORITES  (one per user)
   --------------------------------------------------------------------- 
INSERT INTO Favorites (UserID) VALUES
(2),
(3);
GO*/

/* ---------------------------------------------------------------------
   FAVORITE ITEMS
   --------------------------------------------------------------------- 
INSERT INTO FavoriteItems (FavoriteID, ProductID) VALUES
(1, 2),   -- Sara favorited Headphones
(2, 4);   -- Youssef favorited Frying Pan
GO*/

/* ---------------------------------------------------------------------
   REVIEWS  (one per user per product)
   --------------------------------------------------------------------- 
INSERT INTO Reviews (UserID, ProductID, ReviewText, RatingScore) VALUES
(2, 1, 'Smooth tracking, great value for the price.', 5),
(3, 2, 'Good sound but a bit tight on the ears.',      4);
GO*/

/* ---------------------------------------------------------------------
   ORDERS
   --------------------------------------------------------------------- 
INSERT INTO Orders (UserID, TotalPrice, City, Street) VALUES
(2, 748.99, 'Cairo',      '12 Tahrir St'),
(3, 899.50, 'Alexandria', '4 Corniche Rd');
GO*/

/* ---------------------------------------------------------------------
   ORDER ITEMS
   --------------------------------------------------------------------- 
INSERT INTO OrderItems (OrderID, ProductID, Quantity) VALUES
(1, 1, 2),   -- Order 1: 2x Wireless Mouse (599.98)
(1, 3, 1),   -- Order 1: 1x T-Shirt      (149.00)  -> total 748.98 ~ adjust as needed
(2, 2, 1);   -- Order 2: 1x Headphones   (899.50)
GO*/

/* ---------------------------------------------------------------------
   TRANSACTIONS
   --------------------------------------------------------------------- 
INSERT INTO Transactions (UserID, OrderID, PaymentAmount) VALUES
(2, 1, 748.99),
(3, 2, 899.50);
GO*/