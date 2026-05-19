# Complete Project Folder Structure

## CBS Management System - Full Directory Tree

```
D:\Mahesh\AZURE2022\Essentials\Essentials\Essentials\
?
??? ?? Api/
?   ??? ?? Controllers/
?       ??? ?? AuthController.cs              (Authentication API - Login, Register, User Management)
?       ??? ?? DashboardController.cs          (Dashboard Data API - Statistics, Analytics)
?
??? ?? Application/
?   ??? ?? Services/
?       ??? ?? AuthService.cs                  (Authentication Business Logic)
?       ??? ?? DashboardService.cs             (Dashboard Business Logic)
?
??? ?? Core/
?   ??? ?? DTOs/                               (Data Transfer Objects)
?   ?   ??? ?? AuthDto.cs                      (Login, Register, User DTOs)
?   ?   ??? ?? BankDto.cs                      (Bank, Server, Service DTOs)
?   ?   ??? ?? DashboardDto.cs                 (Dashboard Statistics DTOs)
?   ?
?   ??? ?? Entities/                           (Database Models)
?   ?   ??? ?? AuditLog.cs                     (Audit Trail)
?   ?   ??? ?? BankInfrastructure.cs           (Bank Infrastructure Details)
?   ?   ??? ?? BankMaster.cs                   (Bank Information)
?   ?   ??? ?? BankServices.cs                 (Service Deployments)
?   ?   ??? ?? BaseEntity.cs                   (Base Entity with Audit Fields)
?   ?   ??? ?? DataCenterMaster.cs             (Data Center Information)
?   ?   ??? ?? EnvironmentMaster.cs            (Environment Types)
?   ?   ??? ?? RoleMaster.cs                   (User Roles)
?   ?   ??? ?? ServerDetails.cs                (Server Information)
?   ?   ??? ?? ServiceDependencies.cs          (Service Relationships)
?   ?   ??? ?? ServiceMaster.cs                (Service Catalog)
?   ?   ??? ?? StateMaster.cs                  (States/Regions)
?   ?   ??? ?? UserMaster.cs                   (User Accounts)
?   ?   ??? ?? UserRoles.cs                    (User-Role Mapping)
?   ?
?   ??? ?? Interfaces/                         (Contracts)
?       ??? ?? Services/
?       ?   ??? ?? IAuthService.cs             (Auth Service Interface)
?       ?   ??? ?? IBankService.cs             (Bank Service Interface)
?       ?   ??? ?? IDashboardService.cs        (Dashboard Service Interface)
?       ?   ??? ?? IExcelImportService.cs      (Excel Service Interface)
?       ??? ?? IRepository.cs                  (Generic Repository Interface)
?       ??? ?? IUnitOfWork.cs                  (Unit of Work Interface)
?
??? ?? Database/                               (SQL Scripts)
?   ??? ?? 01_Create_Tables.sql                (Create all tables)
?   ??? ?? 02_Insert_Master_Data.sql           (Insert sample data)
?   ??? ?? 03_Create_Views.sql                 (Create database views)
?   ??? ?? 04_Create_Procedures.sql            (Create stored procedures)
?
??? ?? Infrastructure/
?   ??? ?? Data/
?   ?   ??? ?? ApplicationDbContext.cs         (EF Core DbContext)
?   ?
?   ??? ?? Repositories/
?       ??? ?? Repository.cs                   (Generic Repository Implementation)
?       ??? ?? UnitOfWork.cs                   (Unit of Work Implementation)
?
??? ?? Pages/                                  (Razor Pages UI)
?   ??? ?? Shared/
?   ?   ??? ?? _Layout.cshtml                  (Main Layout)
?   ?   ??? ?? _Layout.cshtml.cs
?   ?   ??? ?? _ValidationScriptsPartial.cshtml
?   ?
?   ??? ?? Error.cshtml                        (Error Page)
?   ??? ?? Error.cshtml.cs
?   ??? ?? Index.cshtml                        (Dashboard Page with Charts)
?   ??? ?? Index.cshtml.cs
?   ??? ?? Login.cshtml                        (Login Page)
?   ??? ?? Login.cshtml.cs
?   ??? ?? Privacy.cshtml
?   ??? ?? Privacy.cshtml.cs
?   ??? ?? _ViewImports.cshtml
?   ??? ?? _ViewStart.cshtml
?
??? ?? Properties/
?   ??? ?? launchSettings.json                 (Application Launch Settings)
?
??? ?? wwwroot/                                (Static Files)
?   ??? ?? css/
?   ?   ??? ?? site.css
?   ??? ?? js/
?   ?   ??? ?? site.js
?   ??? ?? lib/                                (Client Libraries)
?   ?   ??? bootstrap/
?   ?   ??? jquery/
?   ?   ??? jquery-validation/
?   ??? ?? favicon.ico
?
??? ?? obj/                                    (Build Output)
?   ??? ...
?
??? ?? bin/                                    (Compiled Output)
?   ??? ...
?
??? ?? logs/                                   (Application Logs)
?   ??? ?? cbs-management-YYYYMMDD.txt
?
??? ?? appsettings.json                        (Configuration - ConnectionStrings, JWT, etc.)
??? ?? appsettings.Development.json            (Development Configuration)
??? ?? Essentials.csproj                       (Project File with NuGet Packages)
??? ?? Essential_service_Latest.xlsx           (Sample Excel Data)
??? ?? Program.cs                              (Application Entry Point)
?
??? ?? Documentation/                          (Generated Documentation)
    ??? ?? API_DOCUMENTATION.md                (Complete API Reference)
    ??? ?? ARCHITECTURE.md                     (System Architecture)
    ??? ?? DEPLOYMENT.md                       (Deployment Guide)
    ??? ?? PROJECT_SUMMARY.md                  (Project Overview)
    ??? ?? QUICKSTART.md                       (Quick Start Guide)
    ??? ?? README.md                           (Main Documentation)
```

---

## ?? File Count Summary

### By Category:

| Category | Count | Description |
|----------|-------|-------------|
| **Entity Models** | 14 | Domain models for database tables |
| **API Controllers** | 2 | REST API endpoints |
| **Services** | 2 | Business logic implementations |
| **Service Interfaces** | 4 | Service contracts |
| **DTOs** | 3 | Data transfer objects (multiple DTOs per file) |
| **Repository Classes** | 3 | Data access layer |
| **Razor Pages** | 6 | UI pages |
| **SQL Scripts** | 4 | Database setup scripts |
| **Configuration Files** | 3 | appsettings, project file |
| **Documentation** | 6 | Complete guides and references |
| **Total Files** | **47+** | Complete application |

---

## ?? Key Directories Explained

### `/Api/Controllers/`
Contains REST API controllers that handle HTTP requests and return JSON responses. These controllers use the service layer for business logic.

**Files:**
- `AuthController.cs` - Handles authentication, user management
- `DashboardController.cs` - Provides dashboard data and analytics

---

### `/Application/Services/`
Business logic layer that orchestrates operations, enforces business rules, and coordinates between controllers and repositories.

**Files:**
- `AuthService.cs` - User authentication, password management, JWT tokens
- `DashboardService.cs` - Dashboard statistics, analytics, reporting

---

### `/Core/Entities/`
Domain models that represent database tables. These classes are used by Entity Framework Core for ORM mapping.

**Key Features:**
- Inherits from `BaseEntity` for audit fields
- Data annotations for validation
- Navigation properties for relationships
- Foreign key configurations

---

### `/Core/DTOs/`
Data Transfer Objects used to shape data for API responses and requests. Prevents exposing internal entity structure.

**Files:**
- `AuthDto.cs` - Login requests/responses, user DTOs
- `BankDto.cs` - Bank, server, service DTOs
- `DashboardDto.cs` - Statistics and analytics DTOs

---

### `/Core/Interfaces/`
Defines contracts for services and repositories. Enables dependency injection and loose coupling.

**Structure:**
```
Interfaces/
??? Services/           (Business logic contracts)
??? IRepository.cs      (Data access contract)
    IUnitOfWork.cs      (Transaction management contract)
```

---

### `/Database/`
SQL scripts for PostgreSQL database setup. Execute in numerical order.

**Scripts:**
1. `01_Create_Tables.sql` - Creates all 13 tables with relationships
2. `02_Insert_Master_Data.sql` - Inserts sample data (users, roles, states)
3. `03_Create_Views.sql` - Creates 10 database views for reporting
4. `04_Create_Procedures.sql` - Creates stored procedures and functions

---

### `/Infrastructure/`
Data access layer implementing repository pattern and Entity Framework Core configuration.

**Structure:**
```
Infrastructure/
??? Data/
?   ??? ApplicationDbContext.cs    (EF Core context, entity configs)
??? Repositories/
    ??? Repository.cs               (Generic repository)
    ??? UnitOfWork.cs               (Transaction management)
```

---

### `/Pages/`
Razor Pages for UI. Each `.cshtml` file has a corresponding `.cshtml.cs` code-behind file.

**Key Pages:**
- `Index.cshtml` - Dashboard with real-time charts
- `Login.cshtml` - Authentication page
- `_Layout.cshtml` - Master layout template

---

### `/wwwroot/`
Static files served directly to clients (CSS, JavaScript, images).

**Contents:**
- Bootstrap 5.3 CSS/JS
- jQuery and validation libraries
- Custom site.css and site.js
- Favicon

---

## ?? File Relationships

### Request Flow:
```
User Request
    ?
Razor Page (.cshtml)
    ?
API Controller
    ?
Service (Business Logic)
    ?
Unit of Work
    ?
Repository
    ?
DbContext (EF Core)
    ?
PostgreSQL Database
```

### Authentication Flow:
```
Login.cshtml
    ?
AuthController.Login()
    ?
AuthService.LoginAsync()
    ?
UserMaster (Entity)
    ?
JWT Token Generation
    ?
Return to Client
```

### Dashboard Data Flow:
```
Index.cshtml
    ?
JavaScript Fetch API
    ?
DashboardController
    ?
DashboardService
    ?
Multiple Repositories
    ?
Aggregate Data
    ?
Return Statistics DTOs
    ?
Render Charts
```

---

## ?? Configuration Files

### `Essentials.csproj`
```xml
- Target Framework: net8.0
- Package References: 12 NuGet packages
- Nullable: Enabled
- ImplicitUsings: Enabled
```

### `appsettings.json`
```json
- ConnectionStrings (PostgreSQL)
- JWT Configuration
- Logging Settings
- Application Settings
```

### `Program.cs`
```csharp
- Service Registration
- Middleware Configuration
- JWT Authentication Setup
- Swagger Configuration
- CORS Policy
- Serilog Logging
```

---

## ??? Database Objects

### Tables: 13
```
UserMaster, RoleMaster, UserRoles
StateMaster, BankMaster
DataCenterMaster, EnvironmentMaster, ServiceMaster
BankInfrastructure, ServerDetails, BankServices
ServiceDependencies, AuditLog
```

### Views: 10
```
vw_BankInfrastructureComplete
vw_ServerDetailsComplete
vw_ServiceDeploymentDetails
vw_DashboardStatistics
vw_StatewiseBankDistribution
vw_ServicewiseAnalytics
vw_ServerHealthSummary
vw_ExpiringCertificatesLicenses
vw_UserActivitySummary
vw_RecentAuditActivities
```

### Procedures/Functions: 7
```
sp_LogAudit
fn_GetDashboardStats
fn_SearchBanks
fn_GetServerHealthReport
fn_GetExpiringItems
fn_AdvancedSearch
sp_DeactivateBank
```

### Indexes: 19
```
Primary keys on all tables
Foreign key indexes
Composite indexes for common queries
Unique constraints on codes
Performance indexes for searching
```

---

## ?? Documentation Files

### `README.md` (7,000+ words)
Complete project documentation including installation, features, architecture overview, and troubleshooting.

### `DEPLOYMENT.md` (5,000+ words)
Detailed deployment guide for IIS, Docker, database setup, post-deployment tasks, and security checklist.

### `ARCHITECTURE.md` (6,000+ words)
System architecture documentation with diagrams, design patterns, data flow, security architecture, and scalability.

### `API_DOCUMENTATION.md` (4,000+ words)
Complete API reference with all endpoints, request/response examples, authentication guide, and error codes.

### `PROJECT_SUMMARY.md` (3,000+ words)
High-level project overview, achievements, statistics, and what's implemented vs. pending.

### `QUICKSTART.md` (2,500+ words)
Step-by-step guide to get the application running in 5 minutes with troubleshooting tips.

---

## ?? Next Files to Create

When implementing remaining features, you'll add:

### Bank Management:
```
Application/Services/BankService.cs
Api/Controllers/BankController.cs
Pages/Banks/Index.cshtml
Pages/Banks/Create.cshtml
Pages/Banks/Edit.cshtml
Pages/Banks/Details.cshtml
```

### Server Management:
```
Application/Services/ServerService.cs
Api/Controllers/ServerController.cs
Pages/Servers/Index.cshtml
Pages/Servers/Create.cshtml
```

### Service Management:
```
Application/Services/ServiceManagementService.cs
Api/Controllers/ServiceController.cs
Pages/Services/Index.cshtml
Pages/Services/Deploy.cshtml
```

### Reports & Search:
```
Application/Services/ReportService.cs
Api/Controllers/ReportController.cs
Pages/Reports/Index.cshtml
Pages/Search/Advanced.cshtml
```

---

## ?? Build Output

### `/bin/Debug/net8.0/`
Contains compiled assemblies and runtime files.

### `/obj/`
Contains intermediate build files and NuGet cache.

---

## ?? Additional Notes

### Auto-Generated Files:
- All files in `/obj/` folder
- All files in `/bin/` folder
- `.vs/` folder (Visual Studio cache)
- `*.user` files

### Important Configuration:
- **Database**: Connection string in `appsettings.json`
- **JWT**: Secret key in `appsettings.json`
- **Logging**: Serilog configuration in `Program.cs`
- **CORS**: Policy in `Program.cs`

### Development vs Production:
- `appsettings.Development.json` - Development settings
- `appsettings.json` - Production settings (override in environment)
- Environment variable: `ASPNETCORE_ENVIRONMENT`

---

**Total Project Size**: ~50MB (including packages and build output)
**Source Code**: ~5,000 lines
**Documentation**: ~25,000 words
**Database Schema**: 13 tables, 10 views, 7 procedures

---

**Last Updated**: 2024
**Version**: 1.0.0
