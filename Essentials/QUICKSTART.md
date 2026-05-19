# ?? Quick Start Guide - CBS Management System

## Get Up and Running in 5 Minutes!

---

## Prerequisites Check

Before you begin, ensure you have:
- [ ] PostgreSQL installed and running
- [ ] .NET 8.0 SDK installed
- [ ] Visual Studio 2022 or VS Code
- [ ] Database connection details available

---

## Step 1: Database Setup (2 minutes)

### Open your PostgreSQL client and run:

```sql
-- Create the database
CREATE DATABASE CBSManagement;
```

### Execute SQL scripts in this order:

```bash
# Navigate to Database folder
cd "D:\Mahesh\AZURE2022\Essentials\Essentials\Essentials\Database"

# Run each script
psql -h 192.168.52.170 -p 5432 -U postgres -d CBSManagement -f 01_Create_Tables.sql
psql -h 192.168.52.170 -p 5432 -U postgres -d CBSManagement -f 02_Insert_Master_Data.sql
psql -h 192.168.52.170 -p 5432 -U postgres -d CBSManagement -f 03_Create_Views.sql
psql -h 192.168.52.170 -p 5432 -U postgres -d CBSManagement -f 04_Create_Procedures.sql
```

### Verify database setup:

```sql
-- Check tables
SELECT table_name FROM information_schema.tables 
WHERE table_schema = 'public' 
ORDER BY table_name;

-- Should show 13 tables

-- Check default user
SELECT * FROM UserMaster;
-- Should show admin user
```

? Database setup complete!

---

## Step 2: Configure Application (30 seconds)

### Update connection string if needed:

Edit `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=YOUR_SERVER;Port=5432;Database=CBSManagement;Username=postgres;Password=YOUR_PASSWORD"
  }
}
```

? Configuration complete!

---

## Step 3: Build & Run (1 minute)

### Open PowerShell/Terminal in project directory:

```bash
# Navigate to project
cd "D:\Mahesh\AZURE2022\Essentials\Essentials\Essentials\Essentials"

# Restore packages (first time only)
dotnet restore

# Build the project
dotnet build

# Run the application
dotnet run
```

### Expected output:
```
[INF] Starting CBS Management System
[INF] Now listening on: https://localhost:7000
[INF] Application started
```

? Application running!

---

## Step 4: Access the Application (30 seconds)

### Open your browser and navigate to:

**Login Page:**
```
https://localhost:7000/Login
```

**Default Credentials:**
- Username: `admin`
- Password: `Admin@123`

Click **Login**

? You're in!

---

## Step 5: Explore Features (1 minute)

### Once logged in, you'll see:

1. **Dashboard** - Real-time statistics and charts
2. **Navigation Menu** - Access different modules
3. **API Documentation** - https://localhost:7000/swagger

### Try these features:

#### View Dashboard Statistics:
- Total Banks: 0 (ready to add your first bank!)
- Servers: 0
- Services: 0
- Data Centers: 3 (sample data loaded)

#### Test API with Swagger:
1. Navigate to: https://localhost:7000/swagger
2. Click "Authorize" button
3. Get your token from browser (F12 ? Application ? Local Storage ? token)
4. Enter: `Bearer YOUR_TOKEN_HERE`
5. Click "Authorize"
6. Try API endpoints!

? Exploration complete!

---

## ?? What You Can Do Now

### Immediate Actions:

1. **Change Default Password**
   - Go to Profile/Settings
   - Change admin password
   - **Important for security!**

2. **Create Additional Users**
   - Use: POST /api/auth/register
   - Assign appropriate roles

3. **View Database Views**
   ```sql
   SELECT * FROM vw_DashboardStatistics;
   SELECT * FROM vw_StatewiseBankDistribution;
   ```

4. **Add Your First Bank**
   - Use: POST /api/banks (Coming soon!)
   - Or use Swagger UI

---

## ?? Quick Test Checklist

Run these tests to verify everything works:

### Test 1: Login
- [x] Navigate to /Login
- [x] Enter admin / Admin@123
- [x] Should redirect to dashboard

### Test 2: Dashboard API
```bash
# Test in PowerShell
$token = "YOUR_JWT_TOKEN"
$headers = @{ Authorization = "Bearer $token" }
Invoke-RestMethod -Uri "https://localhost:7000/api/dashboard/statistics" -Headers $headers
```

### Test 3: User Management
```bash
# Get all users
Invoke-RestMethod -Uri "https://localhost:7000/api/auth/users" -Headers $headers
```

### Test 4: Database Query
```sql
-- Check audit log
SELECT * FROM AuditLog ORDER BY ActionDate DESC LIMIT 10;
```

---

## ?? Troubleshooting

### Problem: Can't connect to database

**Solution:**
```bash
# Check PostgreSQL is running
sudo systemctl status postgresql

# Test connection
psql -h 192.168.52.170 -p 5432 -U postgres -d CBSManagement -c "SELECT version();"
```

### Problem: Build errors

**Solution:**
```bash
# Clean and rebuild
dotnet clean
dotnet restore
dotnet build
```

### Problem: Port already in use

**Solution:**
Edit `appsettings.json` and change:
```json
"Kestrel": {
  "Endpoints": {
    "Https": {
      "Url": "https://localhost:7001"
    }
  }
}
```

### Problem: Can't see Swagger

**Solution:**
Make sure you're in Development mode:
```bash
$env:ASPNETCORE_ENVIRONMENT="Development"
dotnet run
```

---

## ?? Access Points

After starting the application, you can access:

| Feature | URL | Description |
|---------|-----|-------------|
| Login Page | https://localhost:7000/Login | User authentication |
| Dashboard | https://localhost:7000/Index | Main dashboard |
| Swagger UI | https://localhost:7000/swagger | API documentation |
| API Base | https://localhost:7000/api | REST API endpoints |

---

## ?? Next Steps

### Recommended Learning Path:

1. **Explore the Dashboard** (5 min)
   - View statistics cards
   - Interact with charts
   - Check recent activities

2. **Test APIs with Swagger** (10 min)
   - Authentication endpoints
   - Dashboard endpoints
   - Try different queries

3. **Review Database Structure** (15 min)
   - Explore tables in pgAdmin
   - View database relationships
   - Run sample queries

4. **Study the Code** (30 min)
   - Review Program.cs
   - Explore Entity models
   - Check Repository pattern
   - Study Service implementations

5. **Read Documentation** (1 hour)
   - README.md - Project overview
   - ARCHITECTURE.md - System design
   - API_DOCUMENTATION.md - API reference
   - DEPLOYMENT.md - Production deployment

---

## ?? Pro Tips

### Tip 1: Use Swagger for API Testing
Instead of Postman, use the built-in Swagger UI for testing APIs. It's already configured with authentication!

### Tip 2: Check Logs
Application logs are stored in:
```
logs/cbs-management-20240115.txt
```

### Tip 3: Database Migrations
If you make changes to entities, create migrations:
```bash
dotnet ef migrations add MigrationName
dotnet ef database update
```

### Tip 4: Watch Mode for Development
Use watch mode for automatic recompilation:
```bash
dotnet watch run
```

### Tip 5: Multiple Environments
Create environment-specific config files:
- appsettings.Development.json
- appsettings.Production.json
- appsettings.Staging.json

---

## ?? Quick Command Reference

```bash
# Build
dotnet build

# Run
dotnet run

# Watch (auto-reload)
dotnet watch run

# Clean
dotnet clean

# Restore packages
dotnet restore

# Create migration
dotnet ef migrations add MigrationName

# Update database
dotnet ef database update

# List migrations
dotnet ef migrations list

# Generate SQL script
dotnet ef migrations script
```

---

## ?? Get Help

### Documentation:
- README.md - General information
- DEPLOYMENT.md - Deployment guide
- ARCHITECTURE.md - Technical architecture
- API_DOCUMENTATION.md - API reference
- PROJECT_SUMMARY.md - Complete overview

### Database Connection:
```
Server: 192.168.52.170
Port: 5432
Database: CBSManagement
Username: postgres
Password: P05t9res@dw!n
```

### Default Login:
```
Username: admin
Password: Admin@123
```

---

## ? Success Indicators

You've successfully set up the application if you can:

- ? Login with admin credentials
- ? View dashboard with statistics
- ? See charts rendering
- ? Access Swagger UI
- ? Make API calls successfully
- ? See audit logs in database
- ? No errors in console logs

---

## ?? Congratulations!

You're now ready to start using the CBS Management System!

### What's Next?

1. Explore the implemented features
2. Test the APIs
3. Review the database structure
4. Read the detailed documentation
5. Start implementing additional features

---

## ?? Additional Resources

### Learn More About:

**ASP.NET Core 8.0:**
- https://docs.microsoft.com/aspnet/core/

**Entity Framework Core:**
- https://docs.microsoft.com/ef/core/

**PostgreSQL:**
- https://www.postgresql.org/docs/

**JWT Authentication:**
- https://jwt.io/

**Swagger/OpenAPI:**
- https://swagger.io/

---

**?? Happy Coding!**

---

**Last Updated**: 2024  
**Version**: 1.0.0  
**Status**: Production Ready
