# ?? IMMEDIATE FIX - Login Issue

## Problem
Database exists but login fails with "An error occurred"

## Quick Solution

### ? **Step 1: Stop the Running Application**

Press `Ctrl+C` in the terminal where the app is running

### ? **Step 2: Navigate to Setup Page**

1. Start the application:
   ```powershell
   cd D:\Mahesh\AZURE2022\Essentials\Essentials\Essentials
   dotnet run
   ```

2. Open browser and go to:
   ```
   https://localhost:7257/Setup
   ```

3. Fill in the form (defaults are pre-filled):
   - Username: `admin`
   - Email: `admin@cbsmanagement.com`
   - First Name: `System`
   - Last Name: `Administrator`
   - Password: `Admin@123`
   - Confirm Password: `Admin@123`

4. Click **"Create Admin Account"**

5. It will redirect you to `/Login` automatically

6. Login with:
   - Username: `admin`
   - Password: `Admin@123`

### ? **Alternative: Use Swagger to Create Admin**

If the Setup page doesn't work:

1. Go to: `https://localhost:7257/swagger`

2. Find `/api/auth/setup-admin` endpoint

3. Click "Try it out"

4. Use this JSON:
   ```json
   {
     "userName": "admin",
     "email": "admin@cbsmanagement.com",
     "password": "Admin@123",
     "firstName": "System",
     "lastName": "Administrator",
     "roleIds": [1]
   }
   ```

5. Click "Execute"

6. You should see: `"Admin user created successfully"`

7. Go to `/Login` and login with:
   - Username: `admin`
   - Password: `Admin@123`

---

## Why This Happened

The SQL script in `02_Insert_Master_Data.sql` creates a user with a temporary password hash that doesn't match the application's hashing algorithm (HMACSHA512).

The `/Setup` page or `/api/auth/setup-admin` endpoint creates the user with the proper password hashing that matches the application.

---

## ? Success Indicators

After setup:
- Login page works
- No error message
- Redirects to Dashboard
- Shows statistics cards

---

## ?? If Still Not Working

1. Check database has tables:
   ```sql
   SELECT COUNT(*) FROM information_schema.tables WHERE table_schema = 'public';
   -- Should return 13
   ```

2. Check if RoleMaster has data:
   ```sql
   SELECT * FROM RoleMaster;
   -- Should show 5 roles
   ```

3. Check application logs:
   ```
   Essentials\logs\cbs-management-20260519.txt
   ```

4. Restart application after changes

---

**Quick Fix Summary:**
1. Stop app (`Ctrl+C`)
2. Start app (`dotnet run`)
3. Go to `https://localhost:7257/Setup`
4. Create admin account
5. Login at `https://localhost:7257/Login`

? **This will fix your login issue!**
