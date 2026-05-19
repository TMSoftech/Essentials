# CBS Management System - API Documentation

## Base URL
```
Development: https://localhost:7000/api
Production: https://your-domain.com/api
```

## Authentication
All endpoints except `/auth/login` require JWT Bearer token authentication.

### Headers
```http
Authorization: Bearer {token}
Content-Type: application/json
```

---

## API Endpoints

## 1. Authentication

### 1.1 Login
Authenticate user and receive JWT token.

**Endpoint**: `POST /api/auth/login`

**Request Body**:
```json
{
  "userName": "admin",
  "password": "Admin@123"
}
```

**Response** (200 OK):
```json
{
  "success": true,
  "message": "Login successful",
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "user": {
    "userId": 1,
    "userName": "admin",
    "email": "admin@cbsmanagement.com",
    "firstName": "System",
    "lastName": "Administrator",
    "fullName": "System Administrator",
    "roles": ["Super Admin"],
    "lastLoginDate": "2024-01-15T10:30:00Z"
  }
}
```

**Response** (401 Unauthorized):
```json
{
  "success": false,
  "message": "Invalid username or password"
}
```

---

### 1.2 Register User
Create a new user (Admin only).

**Endpoint**: `POST /api/auth/register`

**Authorization**: Roles: Super Admin, Admin

**Request Body**:
```json
{
  "userName": "johndoe",
  "email": "john.doe@company.com",
  "password": "SecurePass123!",
  "firstName": "John",
  "lastName": "Doe",
  "phoneNumber": "+91-9876543210",
  "roleIds": [3, 4]
}
```

**Response** (200 OK):
```json
{
  "message": "User registered successfully"
}
```

**Response** (400 Bad Request):
```json
{
  "message": "User already exists or registration failed"
}
```

---

### 1.3 Change Password
Change user password.

**Endpoint**: `POST /api/auth/change-password`

**Authorization**: Required

**Request Body**:
```json
{
  "userId": 5,
  "oldPassword": "OldPass123!",
  "newPassword": "NewPass123!"
}
```

**Response** (200 OK):
```json
{
  "message": "Password changed successfully"
}
```

---

### 1.4 Get All Users
Retrieve all users (Admin only).

**Endpoint**: `GET /api/auth/users`

**Authorization**: Roles: Super Admin, Admin

**Response** (200 OK):
```json
[
  {
    "userId": 1,
    "userName": "admin",
    "email": "admin@company.com",
    "firstName": "System",
    "lastName": "Administrator",
    "fullName": "System Administrator",
    "roles": ["Super Admin"],
    "lastLoginDate": "2024-01-15T10:30:00Z"
  },
  {
    "userId": 2,
    "userName": "operator1",
    "email": "operator@company.com",
    "firstName": "John",
    "lastName": "Operator",
    "fullName": "John Operator",
    "roles": ["Operator"],
    "lastLoginDate": "2024-01-14T15:20:00Z"
  }
]
```

---

### 1.5 Get User By ID
Retrieve specific user details.

**Endpoint**: `GET /api/auth/users/{id}`

**Authorization**: Required

**Response** (200 OK):
```json
{
  "userId": 2,
  "userName": "operator1",
  "email": "operator@company.com",
  "firstName": "John",
  "lastName": "Operator",
  "fullName": "John Operator",
  "roles": ["Operator"],
  "lastLoginDate": "2024-01-14T15:20:00Z"
}
```

---

### 1.6 Deactivate User
Deactivate a user account (Admin only).

**Endpoint**: `POST /api/auth/users/{id}/deactivate`

**Authorization**: Roles: Super Admin, Admin

**Response** (200 OK):
```json
{
  "message": "User deactivated successfully"
}
```

---

### 1.7 Unlock User
Unlock a locked user account (Admin only).

**Endpoint**: `POST /api/auth/users/{id}/unlock`

**Authorization**: Roles: Super Admin, Admin

**Response** (200 OK):
```json
{
  "message": "User unlocked successfully"
}
```

---

## 2. Dashboard

### 2.1 Get Dashboard Statistics
Retrieve overall system statistics.

**Endpoint**: `GET /api/dashboard/statistics`

**Authorization**: Required

**Response** (200 OK):
```json
{
  "totalBanks": 45,
  "productionBanks": 32,
  "uatBanks": 13,
  "productionServers": 128,
  "uatServers": 64,
  "activeServices": 256,
  "runningServices": 245,
  "stoppedServices": 11,
  "statesWithBanks": 18,
  "totalDataCenters": 3
}
```

---

### 2.2 Get State-wise Bank Distribution
Retrieve bank distribution by state.

**Endpoint**: `GET /api/dashboard/statewise-distribution`

**Authorization**: Required

**Response** (200 OK):
```json
[
  {
    "stateId": 14,
    "stateName": "Maharashtra",
    "stateCode": "MH",
    "totalBanks": 12,
    "productionBanks": 10,
    "uatBanks": 2,
    "activeBanks": 11,
    "inactiveBanks": 1
  },
  {
    "stateId": 11,
    "stateName": "Karnataka",
    "stateCode": "KA",
    "totalBanks": 8,
    "productionBanks": 6,
    "uatBanks": 2,
    "activeBanks": 8,
    "inactiveBanks": 0
  }
]
```

---

### 2.3 Get Service Analytics
Retrieve service deployment analytics.

**Endpoint**: `GET /api/dashboard/service-analytics`

**Authorization**: Required

**Response** (200 OK):
```json
[
  {
    "serviceId": 1,
    "serviceName": "CBS Core Application",
    "serviceCode": "CBS-CORE",
    "serviceType": "Application",
    "serviceCategory": "Core Banking",
    "totalDeployments": 45,
    "runningInstances": 43,
    "stoppedInstances": 2,
    "sslEnabledInstances": 45,
    "banksUsing": 45,
    "earliestSslExpiry": "2024-06-15T00:00:00Z",
    "earliestLicenseExpiry": "2024-12-31T00:00:00Z"
  }
]
```

---

### 2.4 Get Recent Activities
Retrieve recent system activities.

**Endpoint**: `GET /api/dashboard/recent-activities`

**Query Parameters**:
- `count` (optional): Number of activities to retrieve (default: 10)

**Example**: `GET /api/dashboard/recent-activities?count=20`

**Authorization**: Required

**Response** (200 OK):
```json
[
  {
    "auditId": 1245,
    "userName": "admin",
    "actionType": "LOGIN",
    "description": "User logged in successfully",
    "actionDate": "2024-01-15T10:30:00Z",
    "timeAgo": "2 hours ago"
  },
  {
    "auditId": 1244,
    "userName": "operator1",
    "actionType": "UPDATE",
    "description": "Updated bank: HDFC Bank",
    "actionDate": "2024-01-15T09:15:00Z",
    "timeAgo": "3 hours ago"
  }
]
```

---

### 2.5 Get Expiring Items
Retrieve expiring SSL certificates and licenses.

**Endpoint**: `GET /api/dashboard/expiring-items`

**Query Parameters**:
- `daysThreshold` (optional): Days to look ahead (default: 90)

**Example**: `GET /api/dashboard/expiring-items?daysThreshold=30`

**Authorization**: Required

**Response** (200 OK):
```json
[
  {
    "itemType": "SSL Certificate",
    "bankName": "HDFC Bank",
    "serviceName": "CBS Core Application",
    "instanceName": "CBS-HDFC-PROD-01",
    "expiryDate": "2024-02-28T00:00:00Z",
    "daysUntilExpiry": 43,
    "status": "Warning"
  },
  {
    "itemType": "Service License",
    "bankName": "ICICI Bank",
    "serviceName": "Payment Gateway",
    "instanceName": "PAY-ICICI-PROD-01",
    "expiryDate": "2024-03-15T00:00:00Z",
    "daysUntilExpiry": 58,
    "status": "Warning"
  }
]
```

**Status Values**:
- `Expired` - Already expired
- `Critical` - Expires within 30 days
- `Warning` - Expires within 90 days
- `Active` - More than 90 days remaining

---

## 3. Banks (To be implemented)

### 3.1 Get All Banks
**Endpoint**: `GET /api/banks`

**Query Parameters**:
- `pageNumber` (optional): Page number (default: 1)
- `pageSize` (optional): Items per page (default: 20)
- `isActive` (optional): Filter by active status

**Example**: `GET /api/banks?pageNumber=1&pageSize=20&isActive=true`

**Response** (200 OK):
```json
{
  "data": [
    {
      "bankId": 1,
      "bankName": "HDFC Bank",
      "bankCode": "HDFC001",
      "bankShortName": "HDFC",
      "stateId": 14,
      "stateName": "Maharashtra",
      "city": "Mumbai",
      "isProduction": true,
      "isUAT": true,
      "goLiveDate": "2023-06-15T00:00:00Z",
      "isActive": true
    }
  ],
  "totalCount": 45,
  "pageNumber": 1,
  "pageSize": 20
}
```

---

### 3.2 Get Bank By ID
**Endpoint**: `GET /api/banks/{id}`

**Response** (200 OK):
```json
{
  "bankId": 1,
  "bankName": "HDFC Bank",
  "bankCode": "HDFC001",
  "bankShortName": "HDFC",
  "stateId": 14,
  "stateName": "Maharashtra",
  "city": "Mumbai",
  "address": "HDFC House, Senapati Bapat Marg, Lower Parel, Mumbai - 400013",
  "contactPerson": "Ramesh Kumar",
  "contactEmail": "ramesh.kumar@hdfcbank.com",
  "contactPhone": "+91-22-12345678",
  "ifscCode": "HDFC0000001",
  "bankType": "Private",
  "isProduction": true,
  "isUAT": true,
  "goLiveDate": "2023-06-15T00:00:00Z",
  "contractStartDate": "2023-01-01T00:00:00Z",
  "contractEndDate": "2025-12-31T00:00:00Z",
  "annualLicenseFee": 5000000.00,
  "isActive": true
}
```

---

### 3.3 Create Bank
**Endpoint**: `POST /api/banks`

**Authorization**: Roles: Super Admin, Admin, Manager

**Request Body**:
```json
{
  "bankName": "State Bank of India",
  "bankCode": "SBI001",
  "bankShortName": "SBI",
  "stateId": 14,
  "city": "Mumbai",
  "address": "Corporate Centre, Madame Cama Road, Nariman Point, Mumbai - 400021",
  "contactPerson": "Suresh Sharma",
  "contactEmail": "suresh.sharma@sbi.co.in",
  "contactPhone": "+91-22-98765432",
  "ifscCode": "SBIN0000001",
  "bankType": "Public",
  "isProduction": true,
  "isUAT": false,
  "goLiveDate": "2024-03-01",
  "contractStartDate": "2024-01-01",
  "contractEndDate": "2026-12-31",
  "annualLicenseFee": 8000000.00
}
```

**Response** (201 Created):
```json
{
  "bankId": 46,
  "bankName": "State Bank of India",
  "bankCode": "SBI001",
  "message": "Bank created successfully"
}
```

---

### 3.4 Update Bank
**Endpoint**: `PUT /api/banks/{id}`

**Authorization**: Roles: Super Admin, Admin, Manager

**Request Body**:
```json
{
  "bankId": 46,
  "bankName": "State Bank of India",
  "bankCode": "SBI001",
  "bankShortName": "SBI",
  "stateId": 14,
  "city": "Mumbai",
  "contactPhone": "+91-22-98765433",
  "isActive": true
}
```

**Response** (200 OK):
```json
{
  "message": "Bank updated successfully"
}
```

---

### 3.5 Delete Bank
**Endpoint**: `DELETE /api/banks/{id}`

**Authorization**: Roles: Super Admin, Admin

**Response** (200 OK):
```json
{
  "message": "Bank deactivated successfully"
}
```

---

### 3.6 Search Banks
**Endpoint**: `GET /api/banks/search`

**Query Parameters**:
- `bankName` (optional): Bank name (partial match)
- `bankCode` (optional): Bank code (exact match)
- `stateId` (optional): State ID
- `isProduction` (optional): Production status
- `isActive` (optional): Active status

**Example**: `GET /api/banks/search?bankName=HDFC&isProduction=true`

**Response** (200 OK):
```json
[
  {
    "bankId": 1,
    "bankName": "HDFC Bank",
    "bankCode": "HDFC001",
    "stateName": "Maharashtra",
    "city": "Mumbai",
    "isProduction": true,
    "isActive": true
  }
]
```

---

## 4. Servers (To be implemented)

### 4.1 Get All Servers
**Endpoint**: `GET /api/servers`

### 4.2 Get Servers by Bank
**Endpoint**: `GET /api/servers/bank/{bankId}`

### 4.3 Create Server
**Endpoint**: `POST /api/servers`

**Request Body**:
```json
{
  "bankId": 1,
  "infraId": 1,
  "environmentId": 1,
  "serverName": "HDFC-PROD-APP-01",
  "serverType": "Virtual",
  "hostName": "hdfc-prod-app-01.local",
  "ipAddress": "192.168.10.10",
  "privateIpAddress": "10.0.1.10",
  "operatingSystem": "Red Hat Enterprise Linux",
  "osVersion": "8.5",
  "cpuCores": 8,
  "ramSizeGB": 32,
  "diskSizeGB": 500,
  "serverRole": "Application Server",
  "monitoringEnabled": true,
  "backupEnabled": true
}
```

---

## 5. Services (To be implemented)

### 5.1 Get All Services
**Endpoint**: `GET /api/services`

### 5.2 Get Services by Bank
**Endpoint**: `GET /api/services/bank/{bankId}`

### 5.3 Deploy Service
**Endpoint**: `POST /api/services`

**Request Body**:
```json
{
  "bankId": 1,
  "serverId": 5,
  "serviceId": 1,
  "environmentId": 1,
  "serviceInstanceName": "CBS-HDFC-PROD-01",
  "ipAddress": "192.168.10.10",
  "port": 8080,
  "serviceURL": "https://cbs-hdfc.internal.com",
  "apiEndpoint": "https://api-hdfc.internal.com",
  "isSSLEnabled": true,
  "sslCertificateExpiry": "2025-12-31",
  "serviceStatus": "Running"
}
```

---

## Error Responses

### 400 Bad Request
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "BankName": ["The BankName field is required."],
    "BankCode": ["The BankCode field is required."]
  }
}
```

### 401 Unauthorized
```json
{
  "message": "Unauthorized access. Please login."
}
```

### 403 Forbidden
```json
{
  "message": "You don't have permission to access this resource."
}
```

### 404 Not Found
```json
{
  "message": "Resource not found."
}
```

### 500 Internal Server Error
```json
{
  "message": "An error occurred while processing your request.",
  "details": "Error details (only in development)"
}
```

---

## Rate Limiting
- Default: 100 requests per minute per user
- Exceeding limit returns: `429 Too Many Requests`

## Pagination
For endpoints returning lists:
```json
{
  "data": [...],
  "totalCount": 100,
  "pageNumber": 1,
  "pageSize": 20,
  "totalPages": 5
}
```

## Swagger Documentation
Access interactive API documentation at:
```
https://your-domain.com/swagger
```

---

**API Version**: 1.0  
**Last Updated**: 2024  
**Base URL**: https://your-domain.com/api
