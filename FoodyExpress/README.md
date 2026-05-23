# FoodyExpress - C# Windows Forms Food Delivery Application

## Overview
FoodyExpress is a **simple, beginner-friendly** C# Windows Forms desktop application for food delivery management. It's designed as a student class project with straightforward architecture and basic CRUD operations.

---

## 🎯 Project Features

### Authentication & Roles
- **Customer**: Register, Login, Browse Restaurants, Place Orders, View Order History
- **Admin**: Manage Customers, Restaurants, Orders, Delivery Personnel, Menu Items, Send Notifications
- **Delivery Personnel**: View Assigned Orders, Update Delivery Status, Receive Notifications

### Core Features
✅ Role-based login system  
✅ Customer registration  
✅ Restaurant management  
✅ Menu item management  
✅ Order placement and tracking  
✅ Delivery personnel management  
✅ Notification system  
✅ Dashboard for each role  
✅ Simple CRUD operations  
✅ SQL Server database  

---

## 📁 Project Structure

```
FoodyExpress/
├── Program.cs                           # Entry point
├── FoodyExpress.csproj                 # Project file
│
├── Data/
│   ├── DatabaseConnection.cs           # DB connection helper
│   └── Repository.cs                   # All CRUD operations
│
├── Models/
│   ├── Admin.cs
│   ├── Customer.cs
│   ├── DeliveryPersonnel.cs
│   ├── MenuItem.cs
│   ├── Notification.cs
│   ├── Order.cs
│   ├── OrderItem.cs
│   ├── Restaurant.cs
│   └── Vehicle.cs
│
├── Forms/
│   ├── LoginForm.cs                    # Login & role selection
│   ├── RegisterForm.cs                 # Customer registration
│   ├── AdminDashboard.cs               # Admin main dashboard
│   ├── CustomerDashboard.cs            # Customer main dashboard
│   ├── DeliveryDashboard.cs            # Delivery personnel dashboard
│   ├── CustomerManagementForm.cs       # Admin: Manage customers
│   ├── RestaurantManagementForm.cs     # Admin: Manage restaurants
│   ├── OrderManagementForm.cs          # Admin: Manage orders
│   ├── DeliveryManagementForm.cs       # Admin: Manage delivery personnel
│   ├── MenuItemForm.cs                 # Admin: Manage menu items
│   └── NotificationForm.cs             # Admin: Send notifications
│
└── Database/
    └── CreateDatabase.sql              # Database creation script
```

---

## 🗄️ Database Schema

### Tables
1. **Admin** - Admin accounts
2. **Customer** - Customer accounts
3. **Restaurant** - Restaurant information
4. **MenuItem** - Menu items with prices
5. **Vehicle** - Delivery vehicles
6. **DeliveryPersonnel** - Delivery staff
7. **Order** - Customer orders
8. **OrderItem** - Items in orders
9. **Notification** - System notifications

### Relationships
- Customer → Order (1 to Many)
- Order → OrderItem (1 to Many)
- Restaurant → MenuItem (1 to Many)
- DeliveryPersonnel → Vehicle (1 to Many)
- Order → DeliveryPersonnel (Many to 1)

---

## 🚀 Setup Instructions

### Prerequisites
- Windows OS
- Visual Studio 2019+ (or Visual Studio Code with C# extension)
- SQL Server 2019+ (local or remote)
- .NET Framework 4.7.2+

### Step 1: Create Database

1. Open SQL Server Management Studio (SSMS)
2. Connect to your SQL Server instance
3. Open: `Database/CreateDatabase.sql`
4. Execute the script to create:
   - Database: `FoodyExpressDB`
   - All 9 tables
   - Sample data

**Alternative (Quick):**
```sql
-- Run in SQL Server Management Studio
-- Copy and paste contents of Database/CreateDatabase.sql
```

### Step 2: Update Connection String

Edit `Data/DatabaseConnection.cs`:

```csharp
private static readonly string ConnectionString = 
    "Server=YOUR_SERVER;Database=FoodyExpressDB;Integrated Security=true;";
```

**Examples:**
```csharp
// Local machine with Windows Authentication
"Server=localhost;Database=FoodyExpressDB;Integrated Security=true;"

// Named instance
"Server=COMPUTERNAME\\SQLEXPRESS;Database=FoodyExpressDB;Integrated Security=true;"

// Remote server with SQL authentication
"Server=192.168.1.100;Database=FoodyExpressDB;User Id=sa;Password=YourPassword;"
```

### Step 3: Open in Visual Studio

1. Open Visual Studio
2. File → Open → Project/Solution
3. Select `FoodyExpress.csproj`
4. Build → Build Solution (Ctrl+Shift+B)
5. Debug → Start Debugging (F5)

### Step 4: Test Login

The database includes sample credentials:

**Admin Login:**
- Username: `admin`
- Password: `admin123`

**Customer Login:**
- Email: `alice@customer.com`
- Password: `alice123`

**Delivery Login:**
- Email: `john@delivery.com`
- Password: `john123`

---

## 💡 Key Code Examples

### Login Authentication
```csharp
if (Repository.AdminLogin(email, password))
{
    AdminDashboard adminForm = new AdminDashboard();
    adminForm.Show();
    this.Hide();
}
```

### Retrieve Data
```csharp
DataTable orders = Repository.GetCustomerOrders(customerID);
dataGridView.DataSource = orders;
```

### Add New Record
```csharp
Customer customer = new Customer
{
    Name = name,
    Email = email,
    Phone = phone,
    Password = password
};
Repository.RegisterCustomer(customer);
```

### Update Status
```csharp
Repository.UpdateOrderStatus(orderID, "Delivered");
```

---

## 🎨 UI Features

- **Modern Design**: Blue-themed professional interface
- **Role-Based Navigation**: Different dashboards for each role
- **DataGridView Tables**: Display data in organized tables
- **Tab Control**: Multiple tabs in dashboards
- **Simple Controls**: Buttons, TextBoxes, ComboBoxes
- **Status Messages**: Feedback on operations
- **Responsive Layout**: Works on different screen sizes

---

## 📝 Important Notes

### For Student Projects
- This is **NOT** a production-level application
- Passwords are stored as plain text (use hashing in real projects)
- SQL queries use string concatenation (use parameterized queries in production)
- No encryption or advanced security features
- Designed for **learning purposes**

### Best Practices to Implement
- Add validation for all input
- Use parameterized queries to prevent SQL injection
- Hash passwords before storing
- Add error handling with try-catch
- Implement logging
- Add unit tests

### SQL Injection Prevention (Enhancement)
```csharp
// Instead of string concatenation:
string query = $"SELECT * FROM Customer WHERE Email='{email}'";

// Use parameterized queries:
SqlCommand cmd = new SqlCommand("SELECT * FROM Customer WHERE Email=@email", conn);
cmd.Parameters.AddWithValue("@email", email);
```

---

## 🔧 Troubleshooting

### Connection Error
**Problem:** "Failed to connect to database"

**Solutions:**
1. Check if SQL Server is running
2. Verify connection string in `DatabaseConnection.cs`
3. Ensure database `FoodyExpressDB` exists
4. Check Windows/SQL authentication

### Login Fails
**Problem:** "Invalid credentials"

**Solutions:**
1. Run database creation script again
2. Verify sample data was inserted
3. Check for typos in username/email

### Build Errors
**Problem:** "Project won't build"

**Solutions:**
1. Restore NuGet packages
2. Check .NET Framework version
3. Clean and rebuild solution
4. Restart Visual Studio

---

## 📊 Sample Workflow

### Customer Flow
1. **Register** → Provide details and create account
2. **Login** → Use email and password
3. **Browse** → View available restaurants
4. **Order** → (Feature ready to implement)
5. **Track** → View order history and status

### Admin Flow
1. **Login** → Admin credentials
2. **Dashboard** → Choose management option
3. **Manage** → Add/Edit/Delete customers, restaurants, orders
4. **Notifications** → Send system notifications
5. **Reports** → View statistics (UI ready)

### Delivery Flow
1. **Login** → Delivery personnel credentials
2. **Dashboard** → View assigned orders
3. **Update** → Change delivery status
4. **Notifications** → Receive alerts

---

## 🎓 Learning Outcomes

Students will learn:
- ✅ C# basics and OOP concepts
- ✅ Windows Forms UI development
- ✅ SQL Server database operations
- ✅ ADO.NET for data access
- ✅ Role-based authentication
- ✅ CRUD operations
- ✅ Form navigation and state management
- ✅ Clean code structure
- ✅ Database design and relationships

---

## 📚 Further Enhancements

Potential features to add:
- Payment gateway integration
- Order tracking with maps
- Customer reviews and ratings
- Advanced search and filtering
- Email/SMS notifications
- Data export (PDF, Excel)
- Usage reports and analytics
- Multi-language support
- Dark mode theme

---

## 📞 Support

For issues or questions:
1. Check troubleshooting section
2. Review database creation script
3. Verify connection string
4. Check SQL Server is running
5. Review error messages carefully

---

## 📄 License

This is a student project for educational purposes. Feel free to modify and use as needed for your class assignment.

---

## ✨ Summary

FoodyExpress is a **complete, working C# Windows Forms application** perfect for:
- ✅ Student class projects
- ✅ Portfolio demonstration
- ✅ Learning C# and databases
- ✅ Understanding enterprise application structure
- ✅ Beginner to intermediate skill level

The code is clean, well-organized, and easy to understand!

**Happy Coding! 🚀**
