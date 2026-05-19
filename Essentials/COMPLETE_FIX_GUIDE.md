# ?? Complete Fix Guide - Build & Run Issues

## ?? Current Problems

1. **Duplicate `@page` directive error** in Index.cshtml
2. **Duplicate assembly attribute errors** in generated files
3. **File access denied** errors (files locked)
4. **Wrong working directory** (build folder instead of project folder)

---

## ? **SOLUTION - Follow These Steps**

### **Step 1: Close Everything**

Close ALL of the following:
- [ ] Visual Studio (if open)
- [ ] Visual Studio Code (if open)
- [ ] Any running terminal with `dotnet run`
- [ ] Any browser tabs with `localhost:7257`

Press `Ctrl+C` in any terminal running the application.

---

### **Step 2: Navigate to Correct Directory**

Open a **new PowerShell terminal** and run:

```powershell
cd D:\Mahesh\AZURE2022\Essentials\Essentials\Essentials
```

Verify you're in the right place:
```powershell
Test-Path "Essentials.csproj"  # Should return: True
Test-Path "Pages"               # Should return: True
```

---

### **Step 3: Clean Build Artifacts**

Run these commands one by one:

```powershell
# Remove obj folder
Remove-Item -Path "obj" -Recurse -Force -ErrorAction SilentlyContinue

# Remove bin folder
Remove-Item -Path "bin" -Recurse -Force -ErrorAction SilentlyContinue

# Clean the project
dotnet clean

# Restore packages
dotnet restore
```

---

### **Step 4: Build the Project**

```powershell
dotnet build
```

**If build is successful**, proceed to Step 5.

**If build fails with duplicate attribute errors:**
```powershell
# Try building with --force flag
dotnet build --force

# OR try with --no-incremental
dotnet build --no-incremental
```

---

### **Step 5: Run the Application**

```powershell
dotnet run
```

You should see:
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:7257
      Now listening on: http://localhost:5000
Application started. Press Ctrl+C to shut down.
```

---

### **Step 6: Test Login ? Dashboard**

1. Open browser: `https://localhost:7257/Login`

2. **If admin user doesn't exist**, go to Setup first:
   ```
   https://localhost:7257/Setup
   ```
   - Fill in the form (defaults are pre-filled)
   - Click "Create Admin Account"
   - Wait for redirect to Login

3. **Login:**
   - Username: `admin`
   - Password: `Admin@123`

4. **Should automatically redirect to:**
   ```
   https://localhost:7257/Index
   ```

5. **Dashboard should display:**
   - ? Navigation bar at top
   - ? Statistics cards (Banks, Servers, Services, Data Centers)
   - ? Charts (State-wise, Service analytics)
   - ? Recent activities list
   - ? Quick action buttons

---

## ?? **If Still Having Issues**

### **Issue: Build fails with "duplicate @page directive"**

**Solution:**
The Index.cshtml file has only ONE `@page` directive. This is a Razor compiler caching issue.

Try:
```powershell
# Delete Razor temp files
Remove-Item -Path "$env:LOCALAPPDATA\Microsoft\VisualStudio\RazorCSharp" -Recurse -Force -ErrorAction SilentlyContinue

# Clean and rebuild
dotnet clean
dotnet build --no-incremental
```

---

### **Issue: Build fails with "duplicate assembly attributes"**

**Solution:**
This happens when Visual Studio and dotnet CLI both generate assembly info.

1. Close Visual Studio completely
2. Delete these folders:
   ```powershell
   Remove-Item -Path ".vs" -Recurse -Force -ErrorAction SilentlyContinue
   Remove-Item -Path "obj" -Recurse -Force -ErrorAction SilentlyContinue
   Remove-Item -Path "bin" -Recurse -Force -ErrorAction SilentlyContinue
   ```
3. Rebuild:
   ```powershell
   dotnet build --no-incremental
   ```

---

### **Issue: Files are locked / Access denied**

**Solution:**
Another process is using the files.

1. **Find and kill dotnet processes:**
   ```powershell
   Get-Process -Name "dotnet" | Stop-Process -Force
   Get-Process -Name "Essentials" -ErrorAction SilentlyContinue | Stop-Process -Force
   ```

2. **Check if IIS Express is running:**
   ```powershell
   Get-Process -Name "iisexpress" -ErrorAction SilentlyContinue | Stop-Process -Force
   ```

3. **Restart your terminal**

---

### **Issue: Dashboard doesn't load after login**

**Solutions:**

**1. Check token is saved:**
```javascript
// Open browser console (F12) and run:
console.log(localStorage.getItem('token'));
console.log(localStorage.getItem('user'));
// Should NOT be null
```

**2. Check API is responding:**
```javascript
// In browser console:
fetch('/api/dashboard/statistics', {
    headers: {
        'Authorization': 'Bearer ' + localStorage.getItem('token')
    }
}).then(r => r.json()).then(console.log);
```

**3. Check browser console for errors:**
- Press `F12`
- Go to Console tab
- Look for red error messages

**4. Clear browser cache:**
- Press `Ctrl+Shift+Delete`
- Clear cached images and files
- Close and reopen browser

---

## ?? **Alternative: Use the Fix Script**

I created a script to automate the fix process:

```powershell
cd D:\Mahesh\AZURE2022\Essentials\Essentials\Essentials
.\fix-build.ps1
```

This script will:
1. Check for running processes
2. Clean build artifacts
3. Restore packages
4. Rebuild the project
5. Report success or failure

---

## ?? **Complete Verification Checklist**

After completing all steps:

- [ ] In correct directory (`D:\Mahesh\AZURE2022\Essentials\Essentials\Essentials`)
- [ ] All Visual Studio/VS Code instances closed
- [ ] No running dotnet processes
- [ ] `obj` and `bin` folders deleted
- [ ] `dotnet clean` completed
- [ ] `dotnet restore` completed
- [ ] `dotnet build` successful
- [ ] `dotnet run` starts without errors
- [ ] Can access `https://localhost:7257/Login`
- [ ] Can login or setup admin
- [ ] Redirects to dashboard
- [ ] Dashboard loads with data
- [ ] Navigation works
- [ ] No console errors in browser

---

## ?? **Quick Reset (Nuclear Option)**

If nothing else works:

```powershell
# Navigate to project
cd D:\Mahesh\AZURE2022\Essentials\Essentials\Essentials

# Kill all processes
Get-Process -Name "dotnet" -ErrorAction SilentlyContinue | Stop-Process -Force
Get-Process -Name "iisexpress" -ErrorAction SilentlyContinue | Stop-Process -Force

# Delete ALL build artifacts
Remove-Item -Path ".vs" -Recurse -Force -ErrorAction SilentlyContinue
Remove-Item -Path "obj" -Recurse -Force -ErrorAction SilentlyContinue
Remove-Item -Path "bin" -Recurse -Force -ErrorAction SilentlyContinue
Remove-Item -Path "$env:TEMP\RazorCSharp" -Recurse -Force -ErrorAction SilentlyContinue

# Clean, restore, build, run
dotnet clean
dotnet restore --force
dotnet build --no-incremental --force
dotnet run
```

---

## ?? **Still Stuck?**

If you're still having issues:

1. **Check the log files:**
   ```
   Essentials\logs\cbs-management-YYYYMMDD.txt
   ```

2. **Check database connection:**
   - Can you connect to `192.168.52.170:5432`?
   - Does database `CBSManagement` exist?
   - Does table `UserMaster` exist?

3. **Restart your computer**
   - Sometimes file handles don't release properly
   - A restart clears everything

---

## ? **Expected Final Result**

When everything is working:

```
D:\Mahesh\AZURE2022\Essentials\Essentials\Essentials> dotnet run

Building...
Build succeeded.
    0 Warning(s)
    0 Error(s)

info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:7257
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
```

Browser at `https://localhost:7257/Login`:
- ? Login page loads
- ? Can login with admin/Admin@123
- ? Redirects to Dashboard
- ? Dashboard shows all data
- ? Navigation works perfectly

---

**Status:** Ready to fix! Follow the steps above carefully. ??
