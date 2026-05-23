# FoodyExpress - Quick Setup Guide

## ⚡ 5-Minute Quick Start

### 1. Create Database (2 minutes)
```sql
-- Open SQL Server Management Studio
-- New Query → Copy from Database/CreateDatabase.sql
-- Execute (F5)
```

### 2. Update Connection String (1 minute)
File: `Data/DatabaseConnection.cs`

Change line:
```csharp
private static readonly string ConnectionString = 
    "Server=localhost;Database=FoodyExpressDB;Integrated Security=true;";
```

### 3. Build & Run (2 minutes)
```
Visual Studio:
- Open FoodyExpress.csproj
- Build → Build Solution (Ctrl+Shift+B)
- Debug → Start (F5)
```

---

## 🔐 Test Credentials

### Admin
- **Username:** admin
- **Password:** admin123

### Customer
- **Email:** alice@customer.com
- **Password:** alice123

### Delivery
- **Email:** john@delivery.com
- **Password:** john123

---

## 🛠️ Connection String Examples

### Local Machine (Recommended for Students)
```csharp
"Server=localhost;Database=FoodyExpressDB;Integrated Security=true;"
```

### SQL Server Express
```csharp
"Server=.\\SQLEXPRESS;Database=FoodyExpressDB;Integrated Security=true;"
```

### Named Instance
```csharp
"Server=COMPUTER_NAME\\SQLINSTANCE;Database=FoodyExpressDB;Integrated Security=true;"
```

### Remote Server (SQL Authentication)
```csharp
"Server=192.168.1.100;Database=FoodyExpressDB;User Id=sa;Password=YourPassword123;"
```

### With Specific Port
```csharp
"Server=localhost,1433;Database=FoodyExpressDB;Integrated Security=true;"
```

---

## ✅ Verification Checklist

- [ ] SQL Server is installed and running
- [ ] SQL Server Management Studio can connect
- [ ] Database creation script executed successfully
- [ ] Connection string is correct
- [ ] Visual Studio 2019 or later installed
- [ ] .NET Framework 4.7.2 or later installed
- [ ] Project builds without errors
- [ ] Can login with test credentials

---

## 🚨 Common Issues & Fixes

### Issue: "Cannot open database 'FoodyExpressDB'"
**Fix:** Run CreateDatabase.sql in SSMS first

### Issue: "Named Pipes Provider connection error"
**Fix:** 
1. Check SQL Server is running: Services.msc
2. SQL Server → Right click → Start
3. Try connection string: `"Server=localhost\\SQLEXPRESS;..."`

### Issue: "Login failed for user 'sa'"
**Fix:** Use Integrated Security (Windows Auth) instead:
```csharp
"Server=localhost;Database=FoodyExpressDB;Integrated Security=true;"
```

### Issue: "Build error: Cannot find namespace"
**Fix:** Ensure all using statements are correct and project file is valid

---

## 📋 File Checklist

Required files for successful build:
```
✓ Program.cs
✓ FoodyExpress.csproj
✓ Data/DatabaseConnection.cs
✓ Data/Repository.cs
✓ Models/*.cs (9 files)
✓ Forms/*.cs (10 files)
✓ Database/CreateDatabase.sql
```

---

## 🎯 Next Steps

After successful setup:

1. **Explore the Code**
   - Start with Program.cs
   - Study LoginForm.cs
   - Review Repository.cs for database operations

2. **Test Features**
   - Login as different roles
   - Try CRUD operations
   - Check DataGridView displays

3. **Customize**
   - Change colors/theme
   - Add new features
   - Modify database fields

4. **Enhance**
   - Add validation
   - Implement error handling
   - Use parameterized queries

---

## 📞 Need Help?

1. **Database Issues**
   - Verify SQL Server service is running
   - Check connection string
   - Run CreateDatabase.sql again

2. **Build Issues**
   - Clean solution and rebuild
   - Close and reopen Visual Studio
   - Check .NET Framework version

3. **Runtime Issues**
   - Read error messages carefully
   - Check Event Viewer logs
   - Enable SQL Server logging

---

Good luck! 🚀
