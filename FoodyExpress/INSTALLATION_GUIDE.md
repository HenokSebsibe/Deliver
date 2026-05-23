# FoodyExpress - Installation & Troubleshooting Guide

## 📋 Pre-Installation Checklist

Before you start, verify you have:

- [ ] Windows 10/11 or Windows Server
- [ ] Visual Studio 2019 Community (or newer)
- [ ] SQL Server 2019+ or SQL Server Express
- [ ] SQL Server Management Studio (SSMS)
- [ ] .NET Framework 4.7.2 or higher
- [ ] Administrator access to install software

**Download Links:**
- Visual Studio Community: https://visualstudio.microsoft.com/downloads/
- SQL Server Express: https://www.microsoft.com/en-us/sql-server/sql-server-downloads
- SSMS: https://docs.microsoft.com/en-us/sql/ssms/download-sql-server-management-studio-ssms

---

## 🔧 Step-by-Step Installation

### STEP 1: Install SQL Server (if not already installed)

#### Option A: SQL Server Express (Recommended for Students)
1. Download SQL Server Express from Microsoft
2. Run installer
3. Accept default settings
4. Choose instance name: `SQLEXPRESS`
5. Enable SQL Server Agent (optional)
6. Complete installation
7. Restart computer

#### Option B: SQL Server Developer Edition
1. Download from Microsoft
2. Run installer
3. Accept license terms
4. Choose mixed authentication (Windows + SQL)
5. Complete installation

### STEP 2: Verify SQL Server Installation

1. Press `Windows + R`
2. Type `services.msc`
3. Look for `SQL Server (SQLEXPRESS)` or `SQL Server`
4. If stopped, right-click and **Start**

### STEP 3: Install SQL Server Management Studio (SSMS)

1. Download SSMS from Microsoft
2. Run installer
3. Choose installation location
4. Complete installation
5. Launch SSMS

### STEP 4: Create Database

1. **Open SQL Server Management Studio**
   - Click Start
   - Search "SQL Server Management Studio"
   - Launch SSMS

2. **Connect to Server**
   - Server name: `localhost` (or `.` or `.\SQLEXPRESS`)
   - Authentication: Windows Authentication
   - Click **Connect**

3. **Create Database from Script**
   - File → Open → File
   - Navigate to: `FoodyExpress/Database/CreateDatabase.sql`
   - Click Open

4. **Execute Script**
   - Click toolbar button "Execute" (or press F5)
   - Wait for completion
   - Check "Commands completed successfully" message

**Verification:**
```
In Object Explorer:
Databases
└── FoodyExpressDB
    ├── Tables
    │   ├── Admin
    │   ├── Customer
    │   ├── Restaurant
    │   ├── MenuItem
    │   ├── Vehicle
    │   ├── DeliveryPersonnel
    │   ├── Order
    │   ├── OrderItem
    │   └── Notification
```

### STEP 5: Open Project in Visual Studio

1. Launch **Visual Studio 2019+**

2. **Open Project**
   - File → Open → Project/Solution
   - Navigate to: `FoodyExpress/FoodyExpress.csproj`
   - Click Open

3. **Wait for Loading**
   - Solution Explorer loads
   - Intellisense indexes files
   - Status bar shows "Ready"

4. **View Project Structure**
   - Solution Explorer shows all files
   - Can see Models, Forms, Data folders

### STEP 6: Configure Connection String

1. Navigate to: `Data/DatabaseConnection.cs`
2. Find the connection string (line ~12)
3. Modify if needed:

**Current (works for local SQL Server Express):**
```csharp
"Server=localhost;Database=FoodyExpressDB;Integrated Security=true;"
```

**If using named instance:**
```csharp
"Server=.\\SQLEXPRESS;Database=FoodyExpressDB;Integrated Security=true;"
```

**If using SQL authentication:**
```csharp
"Server=localhost;Database=FoodyExpressDB;User Id=sa;Password=YourPassword123;"
```

### STEP 7: Build Solution

1. **Build Project**
   - Menu: Build → Build Solution
   - Or press: `Ctrl + Shift + B`

2. **Wait for Build**
   - Output window shows compilation
   - Check for errors (red lines)

3. **Verify Success**
   - Output window: "Build succeeded"
   - Error List is empty

### STEP 8: Run Application

1. **Start Debugging**
   - Press: `F5` or Debug → Start Debugging
   - Or click green play button

2. **First Run Checks**
   - Database connection test
   - If error → Check connection string
   - If success → Login form appears

3. **Login**
   - Role: Admin
   - Username: admin
   - Password: admin123
   - Click Login

4. **Success!**
   - Admin Dashboard loads
   - Application running!

---

## 🆘 Troubleshooting Guide

### ❌ Issue: "Failed to connect to database"

**Cause:** SQL Server not running or wrong connection string

**Solutions:**
```
1. Check SQL Server Service
   - Press Windows + R
   - Type: services.msc
   - Find: SQL Server (SQLEXPRESS)
   - Right-click → Start

2. Test Connection String
   - File → Data/DatabaseConnection.cs
   - Verify server name matches your installation
   
3. Check Database Exists
   - Open SSMS
   - Connect to server
   - Look for FoodyExpressDB in Databases

4. Verify Credentials
   - If using SQL auth, verify username/password
   - If using Windows auth, ensure user has permission
```

### ❌ Issue: "Cannot open database 'FoodyExpressDB'"

**Cause:** Database creation script not executed

**Solution:**
```
1. Open SSMS
2. Connect to your server
3. File → Open → File
4. Select: FoodyExpress/Database/CreateDatabase.sql
5. Execute (F5)
6. Wait for: "Commands completed successfully"
7. Refresh Object Explorer (F5)
8. Verify FoodyExpressDB appears under Databases
```

### ❌ Issue: "Login failed for user"

**Cause:** Wrong credentials or authentication type

**Solution:**
```
Option 1: Use Windows Authentication
- Edit DatabaseConnection.cs
- Use: "Integrated Security=true;"

Option 2: Use SQL Authentication
- Edit DatabaseConnection.cs
- Verify sa password
- Use: "User Id=sa;Password=YourPassword;"

Option 3: Check sample data
- Open SSMS
- Run: SELECT * FROM Admin;
- Should show admin user
- If empty, re-run CreateDatabase.sql
```

### ❌ Issue: "Project won't build"

**Cause:** Missing references or syntax errors

**Solutions:**
```
1. Clean Solution
   - Build → Clean Solution
   - Wait for completion

2. Rebuild
   - Build → Rebuild Solution
   - Check Error List for specific errors

3. Check References
   - Right-click Project → Add Reference
   - Ensure System, System.Data, System.Windows.Forms

4. Restart Visual Studio
   - Close all open files
   - Close Visual Studio
   - Reopen project
   - Try build again

5. Restore NuGet Packages
   - Tools → NuGet Package Manager
   - Package Manager Console
   - Type: Update-Package -Reinstall
```

### ❌ Issue: "Login fails with correct credentials"

**Cause:** Wrong connection string or database not properly initialized

**Solution:**
```
1. Verify database connection
   - Data/DatabaseConnection.cs
   - TestConnection() should return true

2. Verify sample data
   - Open SSMS
   - Query: SELECT * FROM Admin;
   - Should show: admin / admin123

3. Check encoding
   - Passwords are case-sensitive
   - Ensure correct capitalization

4. Check IsActive flag
   - Query: SELECT * FROM Customer WHERE Email='alice@customer.com';
   - IsActive should be 1 (true)
```

### ❌ Issue: "Build succeeds but application crashes on startup"

**Cause:** Connection string or missing dependencies

**Solution:**
```
1. Check Debug Output
   - Debug → Windows → Output
   - Look for exception details

2. Verify Connection String
   - Run DatabaseConnection.TestConnection()
   - Add breakpoint, step through

3. Check Event Viewer
   - Windows → Event Viewer
   - Look for SQL Server or .NET errors

4. Test Database Directly
   - Open SSMS
   - Manual connection test
   - Query: SELECT 1;
```

### ❌ Issue: "DataGridView shows no data"

**Cause:** Wrong query or empty table

**Solution:**
```
1. Verify Data Exists
   - Open SSMS
   - Execute specific query
   - Check results

2. Check Repository Method
   - Verify SQL query is correct
   - Check for typos in table names

3. Add Error Handling
   - Wrap in try-catch
   - Print error messages

4. Debug
   - Add breakpoint
   - Check DataTable.Rows.Count
   - Verify column names
```

### ⚠️ Issue: "Performance is slow"

**Cause:** Large dataset or inefficient queries

**Solutions:**
```
1. Reduce Data Load
   - Add WHERE clause to limit results
   - Implement pagination

2. Use Indexes
   - Database queries are indexed
   - Check execution plan in SSMS

3. Optimize Queries
   - Avoid SELECT *
   - Specify only needed columns

4. Check Network
   - If remote server, verify connectivity
   - Test bandwidth
```

---

## ✅ Verification Tests

After installation, run these tests:

### Test 1: Database Connection
```csharp
bool connected = DatabaseConnection.TestConnection();
// Should return: true
```

### Test 2: Sample Data
```sql
-- In SSMS
SELECT COUNT(*) FROM Admin;           -- Should be 1
SELECT COUNT(*) FROM Customer;        -- Should be 2
SELECT COUNT(*) FROM Restaurant;      -- Should be 3
```

### Test 3: Admin Login
```
Username: admin
Password: admin123
Expected: Admin Dashboard loads
```

### Test 4: Customer Login
```
Email: alice@customer.com
Password: alice123
Expected: Customer Dashboard loads
```

### Test 5: Delivery Login
```
Email: john@delivery.com
Password: john123
Expected: Delivery Dashboard loads
```

---

## 🔍 Getting Help

### Check Logs
```
// Application logs
bin/Debug/FoodyExpress.log

// SQL Server logs
C:\Program Files\Microsoft SQL Server\...\LOG\
```

### Common Commands

```powershell
# Check SQL Server status
Get-Service "MSSQLSERVER"
Get-Service "MSSQL*"

# Start SQL Server
Start-Service "MSSQLSERVER"

# Check .NET Framework version
reg query "HKLM\SOFTWARE\Microsoft\Net Framework Setup\NDP" /s /v Version
```

### Online Resources
- Microsoft SQL Server Docs: https://docs.microsoft.com/sql/
- C# Documentation: https://docs.microsoft.com/en-us/dotnet/csharp/
- Visual Studio Docs: https://docs.microsoft.com/en-us/visualstudio/
- ADO.NET Documentation: https://docs.microsoft.com/en-us/dotnet/framework/data/adonet/

---

## 📞 Support Contact

If issues persist:
1. Document the error message
2. Include connection string (sanitized)
3. Share screenshot of error
4. Include Visual Studio version
5. Include SQL Server version

**Helpful debug info:**
```
Visual Studio Version: Help → About Microsoft Visual Studio
SQL Server Version: SELECT @@VERSION;
.NET Framework: reg query ...
```

---

## 🎓 Learning Resources

### Books
- "C# Player's Guide" - Beginner friendly
- "Database Design Manual" - SQL fundamentals
- "Mastering Windows Forms Programming" - UI development

### Online Courses
- Microsoft Learn (free)
- Udemy (paid)
- YouTube tutorials

### Practice Projects
1. Extend this project with new features
2. Create similar systems for other domains
3. Refactor code to use best practices
4. Optimize database queries
5. Implement additional security

---

## ✨ Congratulations!

If you've reached this point and the application is running:
- ✅ Database is properly configured
- ✅ Connection string is correct
- ✅ Visual Studio is set up properly
- ✅ Application architecture is understood
- ✅ Ready to customize and extend!

**Next Steps:**
1. Explore the codebase
2. Understand the architecture
3. Add new features
4. Customize the UI
5. Optimize the database
6. Deploy to production

---

Happy coding! 🚀
