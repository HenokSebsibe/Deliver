# FoodyExpress - Architecture & Features Documentation

## 🏗️ Application Architecture

### Layered Architecture
```
┌─────────────────────────────────────────────┐
│         PRESENTATION LAYER (Forms)          │
│  (LoginForm, Dashboards, Management Forms)  │
└─────────────────────────────────────────────┘
                      ↓
┌─────────────────────────────────────────────┐
│      BUSINESS LOGIC LAYER (Repository)      │
│    (CRUD Operations, Business Rules)        │
└─────────────────────────────────────────────┘
                      ↓
┌─────────────────────────────────────────────┐
│         DATA ACCESS LAYER (Models)          │
│  (DatabaseConnection, Entity Models)        │
└─────────────────────────────────────────────┘
                      ↓
┌─────────────────────────────────────────────┐
│         DATABASE LAYER (SQL Server)         │
│    (FoodyExpressDB with 9 Tables)           │
└─────────────────────────────────────────────┘
```

---

## 📋 Feature Documentation

### 1. AUTHENTICATION SYSTEM

#### Login Form
- **Purpose:** Role-based authentication
- **Roles:** Customer, Admin, Delivery Personnel
- **Features:**
  - Email/Username verification
  - Password validation
  - Role selection dropdown
  - Error messages

#### Process Flow
```
User Selects Role
        ↓
Enter Credentials
        ↓
Repository.AdminLogin() / CustomerLogin() / DeliveryLogin()
        ↓
Verify in Database
        ↓
Load Appropriate Dashboard
```

#### Code Example
```csharp
// LoginForm.cs
if (Repository.AdminLogin(email, password))
{
    AdminDashboard adminForm = new AdminDashboard();
    adminForm.Show();
    this.Hide();
}
```

---

### 2. ADMIN DASHBOARD

#### Responsibilities
- Manage all system entities
- Send notifications
- View system statistics
- Control user access

#### Available Operations
```
┌─ Manage Customers ─────→ View | Add | Edit | Delete
├─ Manage Restaurants ───→ View | Add | Edit | Delete
├─ Manage Orders ────────→ View | Update Status | Assign
├─ Manage Delivery ──────→ View | Add | Edit | Delete
├─ Manage Menu Items ────→ View | Add | Edit | Delete
├─ Send Notifications ───→ Target User | Send Message
├─ View Dashboard ───────→ Statistics (Coming Soon)
└─ View Reports ─────────→ Analytics (Coming Soon)
```

#### Key Methods
```csharp
// CustomerManagementForm.cs
DataTable customers = Repository.GetAllCustomers();
Repository.DeleteCustomer(customerID);

// RestaurantManagementForm.cs
Repository.AddRestaurant(restaurant);

// OrderManagementForm.cs
Repository.UpdateOrderStatus(orderID, status);
```

---

### 3. CUSTOMER DASHBOARD

#### Features
- Browse restaurants
- View order history
- Receive notifications
- Place orders (UI prepared)

#### Tabs
1. **Browse Restaurants**: View all active restaurants
2. **My Orders**: Order history with status
3. **Notifications**: System messages

#### Sample Code
```csharp
// Load restaurants
DataTable restaurants = Repository.GetAllRestaurants();
restaurantsGrid.DataSource = restaurants;

// Load customer orders
DataTable orders = Repository.GetCustomerOrders(customerID);
ordersGrid.DataSource = orders;

// Load notifications
DataTable notifications = Repository.GetNotifications("Customer", customerID);
```

---

### 4. DELIVERY PERSONNEL DASHBOARD

#### Features
- View assigned orders
- Update delivery status
- Track deliveries
- Receive notifications

#### Operations
1. **View Assigned Orders**
   - Shows orders assigned to this delivery person
   - Displays customer details
   - Shows delivery address

2. **Update Delivery Status**
   - Pending → In Transit → Delivered
   - Update order status in real-time

#### Sample Code
```csharp
// Get assigned orders
DataTable orders = Repository.GetDeliveryPersonnelOrders(deliveryPersonnelID);

// Update status
Repository.UpdateOrderStatus(orderID, "Delivered");
```

---

### 5. CUSTOMER REGISTRATION

#### Process
1. User enters details
   - Name
   - Email (unique)
   - Phone
   - Address
   - Password

2. Validation
   - Check all fields filled
   - Password confirmation match
   - Email uniqueness

3. Database Storage
   - Hash password (should be enhanced)
   - Create customer record
   - Return to login

#### Sample Code
```csharp
Customer customer = new Customer
{
    Name = name,
    Email = email,
    Phone = phone,
    Address = address,
    Password = password,
    IsActive = true
};
Repository.RegisterCustomer(customer);
```

---

### 6. ORDER MANAGEMENT

#### Order Flow
```
Customer Places Order
        ↓
Order Created (Status: Pending)
        ↓
Admin Assigns Delivery Personnel
        ↓
Status Changes (Assigned)
        ↓
Delivery Personnel Picks Up
        ↓
Status Changes (In Transit)
        ↓
Delivery Complete
        ↓
Status Changes (Delivered)
```

#### Order Statuses
- **Pending**: Order placed, awaiting assignment
- **Assigned**: Delivery person assigned
- **In Transit**: Being delivered
- **Delivered**: Successfully delivered
- **Cancelled**: Order cancelled

#### Sample Code
```csharp
// Create order
int orderID = Repository.PlaceOrder(order);

// Assign delivery
Repository.AssignDelivery(orderID, deliveryPersonnelID);

// Update status
Repository.UpdateOrderStatus(orderID, "In Transit");
```

---

### 7. NOTIFICATION SYSTEM

#### Types
- **Customer Notifications**: Order updates, promotions
- **Admin Notifications**: System alerts, reports
- **Delivery Notifications**: New assignments, route changes

#### Sending Notifications
```csharp
Notification notification = new Notification
{
    RecipientType = "Customer",  // "Customer", "Admin", "DeliveryPersonnel"
    RecipientID = customerID,
    Message = "Your order has been delivered!",
    IsRead = false
};
Repository.SendNotification(notification);
```

#### Retrieving Notifications
```csharp
DataTable notifications = Repository.GetNotifications("Customer", customerID);
// Display in ListBox or DataGridView
```

---

### 8. RESTAURANT MANAGEMENT

#### Operations
- **Add Restaurant**
  - Name, address, phone, email
  - Marked as active

- **Update Restaurant**
  - Modify any field
  - Keep historical data

- **Delete Restaurant**
  - Soft delete (IsActive = 0)
  - Data preserved

#### Sample Code
```csharp
Restaurant restaurant = new Restaurant
{
    RestaurantName = "Pizza Palace",
    Address = "123 Main St",
    Phone = "555-0001",
    Email = "pizza@palace.com",
    City = "New York",
    IsActive = true
};
Repository.AddRestaurant(restaurant);
```

---

### 9. MENU ITEM MANAGEMENT

#### Fields
- Menu Item ID (auto)
- Restaurant ID
- Item Name
- Description
- Price
- Availability (active/inactive)

#### Operations
```csharp
// Get menu items by restaurant
DataTable items = Repository.GetMenuItemsByRestaurant(restaurantID);

// Add menu item
Repository.AddMenuItem(menuItem);

// Update menu item
Repository.UpdateMenuItem(menuItem);

// Deactivate menu item
Repository.DeleteMenuItem(menuItemID);  // Soft delete
```

---

## 🗄️ Database Schema Details

### Tables Overview

#### Admin Table
```sql
AdminID (PK, int)
Username (varchar 50, unique)
Password (varchar 255)
Email (varchar 100)
FullName (varchar 100)
CreatedDate (datetime)
```

#### Customer Table
```sql
CustomerID (PK, int)
Name (varchar 100)
Email (varchar 100, unique)
Phone (varchar 20)
Address (varchar 255)
Password (varchar 255)
CreatedDate (datetime)
IsActive (bit)
```

#### Order Table
```sql
OrderID (PK, int)
CustomerID (FK)
RestaurantID (FK)
DeliveryPersonnelID (FK, nullable)
OrderDate (datetime)
DeliveryAddress (varchar 255)
Status (varchar 50)
TotalAmount (decimal)
CreatedDate (datetime)
```

---

## 🔐 Security Notes

### Current Implementation (For Learning)
- Passwords stored as plain text
- SQL queries use string concatenation
- No input validation
- No encryption

### Security Enhancements (For Production)
```csharp
// Use hashing for passwords
using System.Security.Cryptography;
string hashedPassword = BCrypt.HashPassword(password);

// Use parameterized queries
SqlCommand cmd = new SqlCommand("SELECT * FROM Customer WHERE Email=@email", conn);
cmd.Parameters.AddWithValue("@email", email);

// Input validation
if (!IsValidEmail(email))
    throw new ArgumentException("Invalid email");
```

---

## 🎨 UI Components Used

### Forms
- `Form`: Base class for all windows
- `DataGridView`: Display tabular data
- `TabControl`: Multiple tabs per form
- `Button`: Action triggers
- `TextBox`: User input
- `ComboBox`: Selection from options
- `Label`: Display text
- `Panel`: Container and layout

### Styling
- **Colors**: Blue theme (#003d7a, #0078cc)
- **Fonts**: Arial, 10-16pt
- **Layout**: Dock and positioning
- **Effects**: None (kept simple for performance)

---

## 📊 Data Flow Examples

### Login Flow
```
User Input (Email, Password, Role)
        ↓
LoginForm.LoginButton_Click()
        ↓
Repository.AdminLogin() / CustomerLogin()
        ↓
DatabaseConnection.ExecuteQuery()
        ↓
SQL: SELECT * FROM Admin WHERE Username=? AND Password=?
        ↓
Result Returned
        ↓
If Success: Load Dashboard
If Fail: Show Error Message
```

### Add Customer Flow
```
Admin Form Input
        ↓
Customer Model Created
        ↓
Repository.AddCustomer()
        ↓
DatabaseConnection.ExecuteNonQuery()
        ↓
SQL: INSERT INTO Customer VALUES (...)
        ↓
Success/Failure Message
        ↓
Refresh DataGridView
```

---

## 🧪 Testing Checklist

- [ ] Login with each role (Admin, Customer, Delivery)
- [ ] Register new customer account
- [ ] Add/Edit/Delete restaurants
- [ ] Add/Edit/Delete menu items
- [ ] View customer list
- [ ] View order history
- [ ] Update order status
- [ ] Send notifications
- [ ] View delivery assignments
- [ ] Logout functionality

---

## 🚀 Performance Tips

1. **Database**
   - Use indexes on frequently queried columns
   - Avoid SELECT * (specify columns)
   - Use JOINS efficiently

2. **Code**
   - Cache frequently accessed data
   - Minimize database queries
   - Use connection pooling

3. **UI**
   - Load data asynchronously (background threads)
   - Implement pagination for large datasets
   - Use virtual scrolling in DataGridView

---

## 📈 Scalability Considerations

For expanding the application:
1. Add caching layer (Redis)
2. Implement async/await
3. Add batch operations
4. Create stored procedures
5. Implement logging and monitoring
6. Add API layer (REST/GraphQL)
7. Use ORM (Entity Framework)
8. Implement service architecture

---

## 💾 Sample Data

The database comes with pre-loaded:
- 1 Admin user
- 3 Restaurants
- 6 Menu items
- 2 Delivery personnel
- 2 Sample customers
- 3 Vehicles

This allows immediate testing without additional setup.

---

Great reference for your project! 📚
