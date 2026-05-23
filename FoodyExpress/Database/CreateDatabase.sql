-- =====================================================
-- FOODYEXPRESS DATABASE CREATION SCRIPT
-- SQL Server
-- =====================================================

-- Create Database
IF EXISTS (SELECT * FROM sys.databases WHERE name = 'FoodyExpressDB')
    DROP DATABASE FoodyExpressDB;
GO

CREATE DATABASE FoodyExpressDB;
GO

USE FoodyExpressDB;
GO

-- =====================================================
-- TABLE: Admin
-- =====================================================
CREATE TABLE Admin (
    AdminID INT PRIMARY KEY IDENTITY(1,1),
    Username VARCHAR(50) UNIQUE NOT NULL,
    Password VARCHAR(255) NOT NULL,
    Email VARCHAR(100),
    FullName VARCHAR(100),
    CreatedDate DATETIME DEFAULT GETDATE()
);
GO

-- =====================================================
-- TABLE: Customer
-- =====================================================
CREATE TABLE Customer (
    CustomerID INT PRIMARY KEY IDENTITY(1,1),
    Name VARCHAR(100) NOT NULL,
    Email VARCHAR(100) UNIQUE NOT NULL,
    Phone VARCHAR(20) NOT NULL,
    Address VARCHAR(255),
    Password VARCHAR(255) NOT NULL,
    CreatedDate DATETIME DEFAULT GETDATE(),
    IsActive BIT DEFAULT 1
);
GO

-- =====================================================
-- TABLE: Restaurant
-- =====================================================
CREATE TABLE Restaurant (
    RestaurantID INT PRIMARY KEY IDENTITY(1,1),
    RestaurantName VARCHAR(100) NOT NULL,
    Address VARCHAR(255) NOT NULL,
    Phone VARCHAR(20) NOT NULL,
    Email VARCHAR(100),
    City VARCHAR(50),
    CreatedDate DATETIME DEFAULT GETDATE(),
    IsActive BIT DEFAULT 1
);
GO

-- =====================================================
-- TABLE: MenuItem
-- =====================================================
CREATE TABLE MenuItem (
    MenuItemID INT PRIMARY KEY IDENTITY(1,1),
    RestaurantID INT NOT NULL,
    ItemName VARCHAR(100) NOT NULL,
    Description VARCHAR(500),
    Price DECIMAL(10, 2) NOT NULL,
    IsAvailable BIT DEFAULT 1,
    CreatedDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (RestaurantID) REFERENCES Restaurant(RestaurantID)
);
GO

-- =====================================================
-- TABLE: Vehicle
-- =====================================================
CREATE TABLE Vehicle (
    VehicleID INT PRIMARY KEY IDENTITY(1,1),
    PlateNumber VARCHAR(20) UNIQUE NOT NULL,
    Model VARCHAR(100) NOT NULL,
    VehicleType VARCHAR(50),
    CreatedDate DATETIME DEFAULT GETDATE(),
    IsActive BIT DEFAULT 1
);
GO

-- =====================================================
-- TABLE: DeliveryPersonnel
-- =====================================================
CREATE TABLE DeliveryPersonnel (
    DeliveryPersonnelID INT PRIMARY KEY IDENTITY(1,1),
    Name VARCHAR(100) NOT NULL,
    Email VARCHAR(100) UNIQUE NOT NULL,
    Phone VARCHAR(20) NOT NULL,
    VehicleID INT,
    Password VARCHAR(255) NOT NULL,
    IsAvailable BIT DEFAULT 1,
    CreatedDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (VehicleID) REFERENCES Vehicle(VehicleID)
);
GO

-- =====================================================
-- TABLE: Order
-- =====================================================
CREATE TABLE [Order] (
    OrderID INT PRIMARY KEY IDENTITY(1,1),
    CustomerID INT NOT NULL,
    RestaurantID INT NOT NULL,
    DeliveryPersonnelID INT,
    OrderDate DATETIME DEFAULT GETDATE(),
    DeliveryAddress VARCHAR(255) NOT NULL,
    Status VARCHAR(50) DEFAULT 'Pending',
    TotalAmount DECIMAL(10, 2) NOT NULL,
    CreatedDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (CustomerID) REFERENCES Customer(CustomerID),
    FOREIGN KEY (RestaurantID) REFERENCES Restaurant(RestaurantID),
    FOREIGN KEY (DeliveryPersonnelID) REFERENCES DeliveryPersonnel(DeliveryPersonnelID)
);
GO

-- =====================================================
-- TABLE: OrderItem
-- =====================================================
CREATE TABLE OrderItem (
    OrderItemID INT PRIMARY KEY IDENTITY(1,1),
    OrderID INT NOT NULL,
    MenuItemID INT NOT NULL,
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(10, 2) NOT NULL,
    Subtotal DECIMAL(10, 2) NOT NULL,
    FOREIGN KEY (OrderID) REFERENCES [Order](OrderID),
    FOREIGN KEY (MenuItemID) REFERENCES MenuItem(MenuItemID)
);
GO

-- =====================================================
-- TABLE: Notification
-- =====================================================
CREATE TABLE Notification (
    NotificationID INT PRIMARY KEY IDENTITY(1,1),
    RecipientType VARCHAR(50) NOT NULL,  -- 'Customer', 'Admin', 'DeliveryPersonnel'
    RecipientID INT NOT NULL,
    Message VARCHAR(500) NOT NULL,
    IsRead BIT DEFAULT 0,
    CreatedDate DATETIME DEFAULT GETDATE()
);
GO

-- =====================================================
-- INSERT SAMPLE DATA
-- =====================================================

-- Insert Admin
INSERT INTO Admin (Username, Password, Email, FullName)
VALUES ('admin', 'admin123', 'admin@foodyexpress.com', 'Administrator');
GO

-- Insert Restaurants
INSERT INTO Restaurant (RestaurantName, Address, Phone, Email, City)
VALUES 
    ('Pizza Palace', '123 Main St', '555-0001', 'pizza@palace.com', 'New York'),
    ('Burger Barn', '456 Oak Ave', '555-0002', 'burger@barn.com', 'Los Angeles'),
    ('Sushi Supreme', '789 Pine Rd', '555-0003', 'sushi@supreme.com', 'Chicago');
GO

-- Insert Menu Items
INSERT INTO MenuItem (RestaurantID, ItemName, Description, Price, IsAvailable)
VALUES 
    (1, 'Margherita Pizza', 'Classic pizza with mozzarella and basil', 12.99, 1),
    (1, 'Pepperoni Pizza', 'Pizza with pepperoni and cheese', 14.99, 1),
    (2, 'Classic Burger', 'Beef burger with lettuce, tomato, onion', 10.99, 1),
    (2, 'Chicken Burger', 'Crispy chicken burger with special sauce', 11.99, 1),
    (3, 'California Roll', 'Fresh sushi with crab and avocado', 13.99, 1),
    (3, 'Dragon Roll', 'Premium sushi with eel and avocado', 15.99, 1);
GO

-- Insert Vehicle
INSERT INTO Vehicle (PlateNumber, Model, VehicleType)
VALUES 
    ('ABC123', 'Honda Civic', 'Car'),
    ('XYZ789', 'Toyota Corolla', 'Car'),
    ('DEF456', 'Yamaha Bike', 'Motorcycle');
GO

-- Insert Delivery Personnel
INSERT INTO DeliveryPersonnel (Name, Email, Phone, VehicleID, Password, IsAvailable)
VALUES 
    ('John Smith', 'john@delivery.com', '555-9001', 1, 'john123', 1),
    ('Maria Garcia', 'maria@delivery.com', '555-9002', 2, 'maria123', 1);
GO

-- Insert Sample Customers
INSERT INTO Customer (Name, Email, Phone, Address, Password, IsActive)
VALUES 
    ('Alice Johnson', 'alice@customer.com', '555-1001', '100 Customer St', 'alice123', 1),
    ('Bob Williams', 'bob@customer.com', '555-1002', '200 Customer St', 'bob123', 1);
GO

-- =====================================================
-- INDEXES FOR PERFORMANCE
-- =====================================================
CREATE INDEX idx_customer_email ON Customer(Email);
CREATE INDEX idx_menuitem_restaurant ON MenuItem(RestaurantID);
CREATE INDEX idx_order_customer ON [Order](CustomerID);
CREATE INDEX idx_order_status ON [Order](Status);
CREATE INDEX idx_orderitem_order ON OrderItem(OrderID);
CREATE INDEX idx_notification_recipient ON Notification(RecipientID, RecipientType);
GO

-- =====================================================
-- VERIFICATION
-- =====================================================
PRINT 'Database FoodyExpressDB created successfully!';
PRINT 'Tables created: Admin, Customer, Restaurant, MenuItem, Vehicle, DeliveryPersonnel, Order, OrderItem, Notification';
GO
