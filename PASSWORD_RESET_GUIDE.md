# Password Reset Feature - Usage Guide

## Overview
The application now has three ways to reset/change passwords:

1. **Reset Password (Self-Service)** - For users who forgot their password
2. **Change Password (Authenticated)** - For users who know their current password
3. **Admin Reset Password** - For administrators to reset any user's password

---

## 1. Reset Password (Self-Service) - No Authentication Required

### Web UI Method:
1. Go to the login page: `https://localhost:7257/`
2. Click on "Forgot Password?" link
3. Enter your email address
4. Enter your new password (minimum 6 characters)
5. Confirm your new password
6. Click "Reset Password"
7. You'll be redirected to login with your new password

### API Method:
**Endpoint:** `POST /api/auth/reset-password`

**Request Body:**
```json
{
  "email": "admin@example.com",
  "resetToken": "bypass",
  "newPassword": "NewPassword123!"
}
```

**Response (Success):**
```json
{
  "message": "Password reset successfully. You can now login with your new password."
}
```

---

## 2. Change Password (Authenticated Users)

**Endpoint:** `POST /api/auth/change-password`

**Headers:**
```
Authorization: Bearer YOUR_JWT_TOKEN
```

**Request Body:**
```json
{
  "userId": 1,
  "oldPassword": "OldPassword123!",
  "newPassword": "NewPassword123!"
}
```

**Response (Success):**
```json
{
  "message": "Password changed successfully"
}
```

---

## 3. Admin Reset Password

**Endpoint:** `POST /api/auth/admin-reset-password`

**Authorization:** Requires "Super Admin" or "Admin" role

**Headers:**
```
Authorization: Bearer YOUR_ADMIN_JWT_TOKEN
```

**Request Body:**
```json
{
  "userName": "someuser",
  "newPassword": "NewPassword123!"
}
```

**Response (Success):**
```json
{
  "message": "Password reset successfully for user someuser."
}
```

---

## Quick Test Using Swagger

1. Start your application
2. Navigate to: `https://localhost:7257/swagger`
3. Find the `/api/auth/reset-password` endpoint
4. Click "Try it out"
5. Enter:
   ```json
   {
     "email": "admin@example.com",
     "resetToken": "bypass",
     "newPassword": "Admin@456"
   }
   ```
6. Click "Execute"
7. Login with username: `admin` and password: `Admin@456`

---

## Quick Test Using PowerShell

```powershell
# Reset password for admin user
$body = @{
    email = "admin@example.com"
    resetToken = "bypass"
    newPassword = "Admin@789"
} | ConvertTo-Json

Invoke-RestMethod -Uri "https://localhost:7257/api/auth/reset-password" `
    -Method Post `
    -Body $body `
    -ContentType "application/json" `
    -SkipCertificateCheck
```

---

## Database Manual Reset (Emergency)

If you need to manually reset a password in the database:

1. Run the Test endpoint to generate a hash:
   ```
   POST /api/test/hash-password
   Body: "YourNewPassword"
   ```

2. Update the database:
   ```sql
   UPDATE usermaster 
   SET passwordhash = 'hash-from-step-1',
       passwordsalt = 'salt-from-step-1'
   WHERE username = 'admin';
   ```

---

## Security Notes

?? **Important:**
- The current implementation bypasses token validation for simplicity
- In production, you should implement:
  - Email verification
  - Time-limited reset tokens
  - Token storage in database
  - Rate limiting to prevent abuse

? **Current Security Features:**
- Passwords are hashed using HMACSHA512
- Each user has a unique salt
- Failed login attempts are tracked
- Account lockout after 5 failed attempts
- Admin actions are logged with audit trails

---

## Troubleshooting

### Problem: "Password reset failed"
- Check that the email exists in the database
- Check that the user is active (`isactive = true`)

### Problem: "User not found"
- Verify the email/username is correct
- Check the database: `SELECT username, email FROM usermaster;`

### Problem: Cannot access reset page
- Make sure the application is running
- Navigate to: `https://localhost:7257/ResetPassword`
- Check that anonymous access is configured in Program.cs

---

## Files Modified/Created

### New Files:
- `Essentials\Pages\ResetPassword.cshtml` - Reset password UI
- `Essentials\Pages\ResetPassword.cshtml.cs` - Reset password logic
- `Essentials\Api\Controllers\TestController.cs` - Password testing utilities

### Modified Files:
- `Essentials\Core\DTOs\AuthDto.cs` - Added reset DTOs
- `Essentials\Core\Interfaces\Services\IAuthService.cs` - Added reset methods
- `Essentials\Application\Services\AuthService.cs` - Implemented reset logic
- `Essentials\Api\Controllers\AuthController.cs` - Added reset endpoints
- `Essentials\Program.cs` - Added HttpClient and anonymous access
- `Essentials\Pages\Login.cshtml` - Added "Forgot Password" link
