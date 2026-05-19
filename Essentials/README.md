# CBS Management System - Complete Documentation

## Project Overview

This is a comprehensive Core Banking System (CBS) Infrastructure Management Portal designed for internal use to manage customer banking infrastructure, data center details, UAT environments, services, and hosted applications.

## Technology Stack

### Backend
- **Framework**: ASP.NET Core 8.0
- **Language**: C# 12
- **Architecture**: Layered Architecture with Repository Pattern
- **ORM**: Entity Framework Core 8.0
- **Database**: PostgreSQL 15+
- **Authentication**: JWT Bearer Token
- **API Documentation**: Swagger/OpenAPI

### Frontend
- **Framework**: ASP.NET Core Razor Pages
- **UI Framework**: Bootstrap 5.3
- **Charts**: Chart.js 4.4
- **Icons**: Bootstrap Icons

### Additional Libraries
- **EPPlus**: Excel file processing
- **ClosedXML**: Excel export/import
- **Serilog**: Structured logging
- **AutoMapper**: Object-to-object mapping
- **FluentValidation**: Input validation

## Project Structure

```
Essentials/
?
??? Api/
?   ??? Controllers/          # API Controllers
?       ??? AuthController.cs
?       ??? DashboardController.cs
?       ??? BankController.cs
?       ??? ...
?
??? Application/
?   ??? Services/             # Business Logic Layer
?       ??? AuthService.cs
?       ??? DashboardService.cs
?       ??? BankService.cs
?       ??? ...
?
??? Core/
?   ??? Entities/             # Domain Models
?   ?   ??? BaseEntity.cs
?   ?   ??? UserMaster.cs
?   ?   ??? BankMaster.cs
?   ?   ??? ...
?   ?
?   ??? DTOs/                 # Data Transfer Objects
?   ?   ??? AuthDto.cs
?   ?   ??? DashboardDto.cs
?   ?   ??? ...
?   ?
?   ??? Interfaces/           # Interfaces
?       ??? IRepository.cs
?       ??? IUnitOfWork.cs
?       ??? Services/
?
??? Infrastructure/
?   ??? Data/
?   ?   ??? ApplicationDbContext.cs
?   ?
?   ??? Repositories/
?       ??? Repository.cs
?       ??? UnitOfWork.cs
?
??? Pages/                    # Razor Pages (UI)
?   ??? Index.cshtml
?   ??? Login.cshtml
?   ??? Banks/
?   ??? Servers/
?   ??? ...
?
??? Database/                 # Database Scripts
?   ??? 01_Create_Tables.sql
?   ??? 02_Insert_Master_Data.sql
?   ??? 03_Create_Views.sql
?   ??? 04_Create_Procedures.sql
?
??? wwwroot/                  # Static Files
?   ??? css/
?   ??? js/
?   ??? lib/
?
??? appsettings.json          # Configuration
??? Program.cs                # Application Entry Point
??? Essential_service_Latest.xlsx  # Sample Data
```

## Database Setup

### Connection Details
- **Server**: 192.168.52.170
- **Port**: 5432
- **Database**: CBSManagement
- **Username**: postgres
- **Password**: P05t9res@dw!n

### Setup Steps

1. **Create Database**
   ```sql
   CREATE DATABASE CBSManagement;
   ```

2. **Run Database Scripts** (in order)
   ```bash
   # Execute in PostgreSQL
   psql -h 192.168.52.170 -p 5432 -U postgres -d CBSManagement -f Database/01_Create_Tables.sql
   psql -h 192.168.52.170 -p 5432 -U postgres -d CBSManagement -f Database/02_Insert_Master_Data.sql
   psql -h 192.168.52.170 -p 5432 -U postgres -d CBSManagement -f Database/03_Create_Views.sql
   psql -h 192.168.52.170 -p 5432 -U postgres -d CBSManagement -f Database/04_Create_Procedures.sql
   ```

## Installation & Setup

### Prerequisites
- .NET 8.0 SDK or later
- PostgreSQL 15 or later
- Visual Studio 2022 or VS Code
- Git (optional)

### Installation Steps

1. **Clone/Download the Project**
   ```bash
   cd path/to/project/Essentials
   ```

2. **Restore NuGet Packages**
   ```bash
   dotnet restore
   ```

3. **Update Database Connection**
   - Verify `appsettings.json` has correct connection string
   - Update if your database credentials differ

4. **Apply Database Migrations** (or run SQL scripts manually)
   ```bash
   dotnet ef database update
   ```

5. **Build the Project**
   ```bash
   dotnet build
   ```

6. **Run the Application**
   ```bash
   dotnet run
   ```

7. **Access the Application**
   - Web UI: https://localhost:7000 (or configured port)
   - Swagger API: https://localhost:7000/swagger
   - Login Page: https://localhost:7000/Login

### Default Credentials
- **Username**: admin
- **Password**: Admin@123

?? **IMPORTANT**: Change the default password after first login!

## API Endpoints

### Authentication
- `POST /api/auth/login` - User login
- `POST /api/auth/register` - Register new user (Admin only)
- `POST /api/auth/change-password` - Change password
- `GET /api/auth/users` - Get all users (Admin only)
- `GET /api/auth/users/{id}` - Get user by ID
- `POST /api/auth/users/{id}/deactivate` - Deactivate user
- `POST /api/auth/users/{id}/unlock` - Unlock user account

### Dashboard
- `GET /api/dashboard/statistics` - Get dashboard statistics
- `GET /api/dashboard/statewise-distribution` - Get state-wise bank distribution
- `GET /api/dashboard/service-analytics` - Get service analytics
- `GET /api/dashboard/recent-activities` - Get recent activities
- `GET /api/dashboard/expiring-items` - Get expiring certificates/licenses

### Banks (To be implemented)
- `GET /api/banks` - Get all banks
- `GET /api/banks/{id}` - Get bank by ID
- `POST /api/banks` - Create new bank
- `PUT /api/banks/{id}` - Update bank
- `DELETE /api/banks/{id}` - Delete bank
- `GET /api/banks/search` - Search banks

### Servers (To be implemented)
- `GET /api/servers` - Get all servers
- `GET /api/servers/{id}` - Get server by ID
- `POST /api/servers` - Create new server
- `PUT /api/servers/{id}` - Update server
- `DELETE /api/servers/{id}` - Delete server

### Services (To be implemented)
- `GET /api/services` - Get all services
- `GET /api/services/{id}` - Get service by ID
- `POST /api/services` - Deploy new service
- `PUT /api/services/{id}` - Update service
- `DELETE /api/services/{id}` - Remove service

## Features

### Implemented Features ?
1. **User Management**
   - User registration and authentication
   - Role-based access control
   - Password management
   - Account locking after failed attempts
   - JWT token authentication

2. **Dashboard**
   - Real-time statistics
   - State-wise bank distribution charts
   - Service analytics
   - Recent activity feed
   - Expiring certificates/licenses alerts

3. **Database Structure**
   - Complete normalized schema
   - Master data tables
   - Infrastructure tables
   - Audit logging
   - Database views for reporting
   - Stored procedures

4. **Security**
   - JWT authentication
   - Password hashing with salt
   - Role-based authorization
   - Audit trail logging
   - Session management

### Features to Implement ??

1. **Bank Management**
   - Complete CRUD operations
   - Bank details form
   - Infrastructure setup wizard
   - Historical tracking

2. **Server Management**
   - Server registration
   - Health monitoring
   - Patch management tracking
   - Warranty tracking

3. **Service Management**
   - Service deployment
   - Service status monitoring
   - SSL certificate management
   - License management

4. **Excel Import/Export**
   - Import from Essential_service_Latest.xlsx
   - Export functionality for reports
   - Bulk data operations

5. **Advanced Search**
   - Multi-criteria search
   - Global search across entities
   - Export search results

6. **Reports**
   - Bank-wise reports
   - State-wise reports
   - Service-wise reports
   - Custom date range reports
   - PDF export

7. **Notifications**
   - Email notifications
   - SSL expiry alerts
   - License expiry alerts
   - System alerts

## Configuration

### appsettings.json Structure
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=192.168.52.170;Port=5432;Database=CBSManagement;..."
  },
  "Jwt": {
    "Key": "Your-Secret-Key-Here",
    "Issuer": "CBSManagementSystem",
    "Audience": "CBSManagementSystem",
    "ExpiryHours": 8
  },
  "ApplicationSettings": {
    "AppName": "Core Banking System Management",
    "Version": "1.0.0"
  }
}
```

## Deployment

### IIS Deployment
1. Publish the application
   ```bash
   dotnet publish -c Release -o ./publish
   ```

2. Create IIS Application Pool
   - .NET CLR Version: No Managed Code
   - Managed Pipeline Mode: Integrated

3. Create IIS Website
   - Point to publish folder
   - Configure bindings
   - Set application pool

4. Configure `web.config`
   - Will be auto-generated during publish

### Docker Deployment
```dockerfile
# Dockerfile (create this file)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["Essentials.csproj", "./"]
RUN dotnet restore
COPY . .
RUN dotnet build -c Release -o /app/build

FROM build AS publish
RUN dotnet publish -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Essentials.dll"]
```

Build and run:
```bash
docker build -t cbs-management .
docker run -d -p 8080:80 --name cbs-app cbs-management
```

## Best Practices

### Security
- ? Use HTTPS in production
- ? Change default admin password
- ? Implement strong password policy
- ? Regular security audits
- ? Keep dependencies updated

### Performance
- ? Use caching where appropriate
- ? Implement pagination
- ? Optimize database queries
- ? Use async/await properly
- ? Monitor application performance

### Maintenance
- ? Regular database backups
- ? Log rotation
- ? Monitor error logs
- ? Keep audit trail clean
- ? Regular updates

## Troubleshooting

### Common Issues

1. **Database Connection Failed**
   - Verify PostgreSQL is running
   - Check connection string
   - Verify firewall rules
   - Test with pgAdmin

2. **JWT Token Issues**
   - Verify JWT configuration
   - Check token expiration
   - Ensure secret key is long enough

3. **Build Errors**
   - Restore NuGet packages
   - Clean and rebuild
   - Check .NET SDK version

## Support

For issues, questions, or contributions:
- Create an issue in the project repository
- Contact: support@cbsmanagement.com
- Documentation: [Project Wiki]

## License

This is an internal enterprise application. All rights reserved.

## Version History

### Version 1.0.0 (Current)
- Initial release
- Core infrastructure setup
- Authentication & authorization
- Dashboard with analytics
- Database schema complete
- API documentation with Swagger

---

**Last Updated**: 2024
**Author**: CBS Management Development Team
