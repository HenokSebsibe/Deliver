# FoodyExpress - Visual System Guide

## 📊 Application Flow Diagram

```
┌─────────────────────────────────────────────────────────────────┐
│                    FOODYEXPRESS APPLICATION                     │
└─────────────────────────────────────────────────────────────────┘

                          LOGIN FORM
                              ↓
                    ┌─────────┼─────────┐
                    ↓         ↓         ↓
                 ADMIN     CUSTOMER   DELIVERY
                    ↓         ↓         ↓
        ┌──────────────┐  ┌──────────────┐  ┌──────────────┐
        │    ADMIN     │  │  CUSTOMER    │  │   DELIVERY   │
        │  DASHBOARD   │  │  DASHBOARD   │  │  DASHBOARD   │
        └──────────────┘  └──────────────┘  └──────────────┘
             ↓ ↓ ↓           ↓ ↓ ↓           ↓ ↓ ↓
    (10 Management Forms) (View Features) (Delivery Ops)
```

---

## 🗄️ Database Relationship Diagram

```
┌──────────────┐         ┌──────────────┐
│   CUSTOMER   │────1  n─┤    ORDER     │
├──────────────┤         ├──────────────┤
│ CustomerID   │         │ OrderID      │
│ Name         │         │ CustomerID   │
│ Email        │         │ Status       │
│ Phone        │         │ TotalAmount  │
│ Address      │         │ DeliveryDate │
│ Password     │         └──────────────┘
└──────────────┘              ├ 1
                              │
                              │ n
                         ┌────────────────┐
                         │   ORDERITEM    │
                         ├────────────────┤
                         │ OrderItemID    │
                         │ OrderID        │
                         │ MenuItemID     │
                         │ Quantity       │
                         │ UnitPrice      │
                         └────────────────┘
                              ↑ n
                              │
                              │ 1
                         ┌──────────────┐
                         │  MENUITEM    │
                         ├──────────────┤
                         │ MenuItemID   │
                         │ ItemName     │
                         │ Price        │
                         │ Description  │
                         └──────────────┘
                              ↑ n
                              │
                              │ 1
                         ┌──────────────┐
                         │ RESTAURANT   │
                         ├──────────────┤
                         │ RestaurantID │
                         │ Name         │
                         │ Address      │
                         │ Phone        │
                         └──────────────┘

┌──────────────┐         ┌──────────────┐         ┌──────────────┐
│     ORDER    │─────n─1─┤ DELIVERY     │─────1─n─│   VEHICLE    │
│              │         │ PERSONNEL    │         │              │
└──────────────┘         ├──────────────┤         ├──────────────┤
                         │ PersonnelID  │         │ VehicleID    │
                         │ Name         │         │ PlateNumber  │
                         │ Phone        │         │ Model        │
                         │ Availability │         │ Type         │
                         └──────────────┘         └──────────────┘

┌──────────────┐
│     ADMIN    │
├──────────────┤
│ AdminID      │
│ Username     │
│ Password     │
└──────────────┘

┌──────────────────────────────────────────┐
│         NOTIFICATION                     │
├──────────────────────────────────────────┤
│ NotificationID                           │
│ RecipientType (Customer/Admin/Delivery)  │
│ RecipientID                              │
│ Message                                  │
│ IsRead                                   │
└──────────────────────────────────────────┘
  ↑ targets many                           
  │ different users                        
  └─ Can target Admin, Customer, or Delivery
```

---

## 🎨 UI Navigation Tree

```
LOGIN FORM
├── Admin Login
│   └── ADMIN DASHBOARD
│       ├── 👥 Manage Customers → CustomerManagementForm
│       ├── 🏪 Manage Restaurants → RestaurantManagementForm
│       ├── 📋 Manage Orders → OrderManagementForm
│       ├── 🚚 Manage Delivery → DeliveryManagementForm
│       ├── 🍽️ Manage Menu Items → MenuItemForm
│       ├── 🔔 Send Notifications → NotificationForm
│       ├── 📊 View Dashboard (Coming Soon)
│       └── 📸 View Reports (Coming Soon)
│
├── Customer Login
│   ├── REGISTER (if new user)
│   │   └── RegisterForm
│   │       ├── Enter: Name, Email, Phone, Address, Password
│   │       └── Redirect to Login
│   │
│   └── CUSTOMER DASHBOARD
│       ├── Tab 1: Browse Restaurants
│       │   └── View all restaurants in DataGridView
│       ├── Tab 2: My Orders
│       │   └── View order history and status
│       └── Tab 3: Notifications
│           └── View all customer notifications
│
└── Delivery Login
    └── DELIVERY DASHBOARD
        ├── Tab 1: My Assigned Orders
        │   └── View orders assigned to this person
        ├── Tab 2: Update Delivery
        │   ├── Enter Order ID
        │   ├── Select Status (Pending, In Transit, Delivered)
        │   └── Update
        └── Tab 3: Notifications
            └── View delivery notifications
```

---

## 💾 Data Flow Diagram

### Registration Flow
```
Customer Enters Details
        ↓
RegisterForm.cs collects:
- Name, Email, Phone, Address
- Password (2 fields for confirmation)
        ↓
Validation:
- Check all fields filled ✓
- Password confirmation matches ✓
- Email format valid ✓
        ↓
Create Customer Model Object
        ↓
Repository.RegisterCustomer(customer)
        ↓
DatabaseConnection.ExecuteNonQuery()
        ↓
SQL INSERT INTO Customer
        ↓
Success/Failure Message
        ↓
Return to LoginForm
```

### Login Flow
```
User Selects Role & Enters Credentials
        ↓
LoginForm validates input
        ↓
┌─────────────────┬──────────────────┬──────────────────┐
│   If Admin      │   If Customer    │   If Delivery    │
└─────────────────┴──────────────────┴──────────────────┘
        ↓                  ↓                    ↓
Repository.          Repository.          Repository.
AdminLogin()         CustomerLogin()      DeliveryLogin()
        ↓                  ↓                    ↓
DatabaseConnection.ExecuteQuery()
        ↓
SQL SELECT WHERE Username=? AND Password=?
        ↓
┌─────────────────┬──────────────────┬──────────────────┐
│   Found?        │   Found?         │   Found?         │
│   Load Admin    │   Load Customer  │   Load Delivery  │
│   Dashboard     │   Dashboard      │   Dashboard      │
└─────────────────┴──────────────────┴──────────────────┘
```

### Order Management Flow
```
Customer Places Order (Future Feature)
        ↓
Order Created with Status: "Pending"
        ↓
Admin Reviews Order
        ↓
Admin Assigns Delivery Personnel
        ↓
Order Status: "Assigned"
        ↓
DeliveryPersonnel Accepts
        ↓
Order Status: "In Transit"
        ↓
Delivery Completes
        ↓
Order Status: "Delivered"
        ↓
Notifications Sent to All Parties
        ↓
Order Complete
```

---

## 🏗️ Code Architecture

```
PRESENTATION LAYER (Forms)
├── LoginForm.cs ...................... Entry point UI
├── RegisterForm.cs ................... Registration UI
├── AdminDashboard.cs ................. Admin menu
├── CustomerDashboard.cs .............. Customer menu
├── DeliveryDashboard.cs .............. Delivery menu
├── CustomerManagementForm.cs ......... CRUD customers
├── RestaurantManagementForm.cs ....... CRUD restaurants
├── OrderManagementForm.cs ............ CRUD orders
├── DeliveryManagementForm.cs ......... CRUD delivery
├── MenuItemForm.cs ................... CRUD menu items
└── NotificationForm.cs ............... Send notifications
            ↓ Uses
BUSINESS LOGIC LAYER
├── Repository.cs .................... All business operations
│   ├── AdminLogin() ................. Authenticate admin
│   ├── CustomerLogin() .............. Authenticate customer
│   ├── GetAllCustomers() ............ Fetch customers
│   ├── AddRestaurant() .............. Create restaurant
│   ├── UpdateOrderStatus() .......... Update order
│   ├── PlaceOrder() ................. Create order
│   ├── GetCustomerOrders() .......... Fetch orders
│   └── SendNotification() ........... Create notification
            ↓ Uses
DATA ACCESS LAYER
├── DatabaseConnection.cs ............ Connection management
│   ├── GetConnection() .............. Get SQL connection
│   ├── ExecuteQuery() ............... Run SELECT
│   ├── ExecuteNonQuery() ............ Run INSERT/UPDATE/DELETE
│   ├── ExecuteScalar() .............. Get single value
│   └── TestConnection() ............. Verify connectivity
└── Models/ .......................... Data objects
    ├── Admin.cs ..................... Admin entity
    ├── Customer.cs .................. Customer entity
    ├── Order.cs ..................... Order entity
    ├── Restaurant.cs ................ Restaurant entity
    ├── MenuItem.cs .................. Menu item entity
    ├── DeliveryPersonnel.cs ......... Delivery entity
    ├── Vehicle.cs ................... Vehicle entity
    ├── OrderItem.cs ................. Order line item
    └── Notification.cs .............. Notification entity
            ↓ Accesses
DATABASE LAYER (SQL Server)
├── Admin Table ...................... Admin accounts
├── Customer Table ................... Customer accounts
├── Restaurant Table ................. Restaurant info
├── MenuItem Table ................... Menu items
├── Order Table ...................... Orders
├── OrderItem Table .................. Order line items
├── Vehicle Table .................... Vehicles
├── DeliveryPersonnel Table .......... Delivery staff
└── Notification Table ............... Notifications
```

---

## 📱 User Interface Structure

### Form Layout Pattern
```
┌─────────────────────────────────────────────────┐
│        TITLE / HEADER (Dark Blue Panel)         │
│  ┌──────────────────────────┐  ┌────────────────┤
│  │  Form Title              │  │ Logout Button  │
│  └──────────────────────────┘  └────────────────┤
└─────────────────────────────────────────────────┘
┌─────────────────────────────────────────────────┐
│       CONTROL AREA (Input Panel)                │
│  ┌──────────────────────────────────────────┐   │
│  │  Label: _________ (TextBox)              │   │
│  │  Label: _________ (ComboBox)             │   │
│  │  [Button] [Button]                       │   │
│  └──────────────────────────────────────────┘   │
└─────────────────────────────────────────────────┘
┌─────────────────────────────────────────────────┐
│       CONTENT AREA (DataGridView/Tabs)          │
│  ┌──────────────────────────────────────────┐   │
│  │ Column1  │ Column2  │ Column3  │ Column4│   │
│  ├──────────┼──────────┼──────────┼────────┤   │
│  │ Value    │ Value    │ Value    │ Value  │   │
│  │ Value    │ Value    │ Value    │ Value  │   │
│  │ Value    │ Value    │ Value    │ Value  │   │
│  └──────────────────────────────────────────┘   │
└─────────────────────────────────────────────────┘
```

### Tab Control Structure
```
┌─────────────────────────────────────┐
│ [Tab 1] [Tab 2] [Tab 3]            │
├──────────────────────────────────────┤
│                                      │
│   Tab Content Area                  │
│   - DataGridView (for lists)         │
│   - Input controls (for forms)       │
│   - ListBox (for notifications)      │
│                                      │
└──────────────────────────────────────┘
```

---

## 🔄 Request/Response Cycle

```
USER ACTION
   ↓
Form Event Handler (e.g., Button_Click)
   ↓
Input Validation
   ↓
Model Object Created
   ↓
Repository.Operation() Called
   ↓
DatabaseConnection.Execute[Query/NonQuery]() Called
   ↓
SQL Command Sent to SQL Server
   ↓
Database Operation Performed
   ↓
Result Returned to Repository
   ↓
Result Mapped Back to Model
   ↓
UI Updated with Result
   ↓
Success/Error Message Shown
   ↓
USER SEES RESULT
```

---

## ⚙️ Configuration Management

```
App.config (XML Configuration File)
├── Connection Strings
│   └── "Server=localhost;Database=FoodyExpressDB;..."
├── Application Settings
│   ├── ApplicationName = "FoodyExpress"
│   ├── ApplicationVersion = "1.0.0"
│   ├── EnableNotifications = "true"
│   └── DatabaseTimeout = "30"
└── Runtime Settings
    └── Assembly Binding Redirects

Accessed in Code:
├── DatabaseConnection.cs
│   └── Uses connection string
└── Program.cs
    └── Displays app info on startup
```

---

## 📊 Sample Data Model

```
Admin
├── AdminID: 1
├── Username: "admin"
├── Password: "admin123"
└── Email: "admin@foodyexpress.com"

Customer
├── CustomerID: 1
├── Name: "Alice Johnson"
├── Email: "alice@customer.com"
├── Phone: "555-1001"
└── Address: "100 Customer St"

Restaurant
├── RestaurantID: 1
├── Name: "Pizza Palace"
├── Phone: "555-0001"
└── Address: "123 Main St"

MenuItem
├── MenuItemID: 1
├── RestaurantID: 1
├── ItemName: "Margherita Pizza"
├── Price: 12.99
└── IsAvailable: true

Order
├── OrderID: 1
├── CustomerID: 1
├── RestaurantID: 1
├── Status: "Pending"
├── TotalAmount: 25.98
└── OrderDate: 2024-01-15

DeliveryPersonnel
├── DeliveryPersonnelID: 1
├── Name: "John Smith"
├── Phone: "555-9001"
└── IsAvailable: true
```

---

## 🎯 Feature Implementation Status

```
✅ COMPLETED FEATURES
├── Authentication (Admin, Customer, Delivery)
├── Customer Registration
├── Role-Based Access Control
├── Admin Dashboard with Menu
├── Customer Dashboard with Tabs
├── Delivery Dashboard with Tabs
├── Customer Management CRUD
├── Restaurant Management CRUD
├── Order Management CRUD
├── Delivery Personnel Management
├── Menu Item Management
├── Notification System
├── Database Schema
└── Connection Management

🔄 FEATURES READY FOR ENHANCEMENT
├── Order Placement (UI prepared)
├── Order Tracking (UI prepared)
├── Maps & Location (placeholders ready)
├── Advanced Filtering (structure ready)
└── Reporting (dashboard prepared)

📋 FUTURE FEATURES (Not Included)
├── Payment Gateway
├── SMS Notifications
├── Email Integration
├── Mobile App
├── API Layer
├── Advanced Analytics
└── Machine Learning Features
```

---

## 🎓 Learning Roadmap

```
Week 1: Understanding the Project
├── Day 1: Read README.md
├── Day 2: Follow SETUP_GUIDE.md
├── Day 3: Study ARCHITECTURE.md
└── Day 4: Explore code structure

Week 2: Database & Models
├── Day 1: Study database schema
├── Day 2: Understand relationships
├── Day 3: Learn Repository pattern
└── Day 4: Review Model classes

Week 3: UI & Forms
├── Day 1: Study LoginForm.cs
├── Day 2: Study Dashboard forms
├── Day 3: Study Management forms
└── Day 4: Understand form navigation

Week 4: Enhancement
├── Day 1: Add validation
├── Day 2: Improve error handling
├── Day 3: Add new features
└── Day 4: Optimize code

Week 5: Mastery
├── Day 1: Refactor code
├── Day 2: Implement best practices
├── Day 3: Add unit tests
└── Day 4: Performance tuning
```

---

## 🆘 Quick Reference

### Common Tasks
```
// Add new customer
Customer c = new Customer { Name = "...", Email = "..." };
Repository.RegisterCustomer(c);

// Get all customers
DataTable dt = Repository.GetAllCustomers();
dataGridView.DataSource = dt;

// Update order status
Repository.UpdateOrderStatus(orderID, "Delivered");

// Send notification
Notification n = new Notification { ... };
Repository.SendNotification(n);

// Login
bool success = Repository.AdminLogin(username, password);
```

---

Perfect visual guide! 📊
