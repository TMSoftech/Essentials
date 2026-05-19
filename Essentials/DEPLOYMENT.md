# CBS Management System - Deployment Guide

## Table of Contents
1. [Prerequisites](#prerequisites)
2. [Database Setup](#database-setup)
3. [Application Configuration](#application-configuration)
4. [IIS Deployment](#iis-deployment)
5. [Docker Deployment](#docker-deployment)
6. [Post-Deployment](#post-deployment)
7. [Troubleshooting](#troubleshooting)

---

## Prerequisites

### Software Requirements
- **Operating System**: Windows Server 2016+ or Linux
- **.NET Runtime**: .NET 8.0 Runtime (ASP.NET Core)
- **Database**: PostgreSQL 15 or later
- **Web Server**: IIS 10+ or Nginx (for Linux)
- **Memory**: Minimum 4GB RAM (8GB recommended)
- **Storage**: Minimum 10GB free space

### Tools Needed
- PostgreSQL Client (psql or pgAdmin)
- IIS Manager (for Windows deployment)
- .NET 8.0 SDK (for building)
- Text Editor for configuration

---

## Database Setup

### Step 1: Install PostgreSQL

**Windows:**
```powershell
# Download from https://www.postgresql.org/download/windows/
# Install PostgreSQL 15 or later
# Note down the password for postgres user
```

**Linux:**
```bash
sudo apt update
sudo apt install postgresql postgresql-contrib
sudo systemctl start postgresql
sudo systemctl enable postgresql
```

### Step 2: Create Database

```bash
# Connect to PostgreSQL
psql -h 192.168.52.170 -p 5432 -U postgres

# Create database
CREATE DATABASE CBSManagement;

# Verify
\l

# Exit
\q
```

### Step 3: Execute Database Scripts

Navigate to the Database folder and execute scripts in order:

```bash
# Script 1: Create Tables
psql -h 192.168.52.170 -p 5432 -U postgres -d CBSManagement -f 01_Create_Tables.sql

# Script 2: Insert Master Data
psql -h 192.168.52.170 -p 5432 -U postgres -d CBSManagement -f 02_Insert_Master_Data.sql

# Script 3: Create Views
psql -h 192.168.52.170 -p 5432 -U postgres -d CBSManagement -f 03_Create_Views.sql

# Script 4: Create Procedures
psql -h 192.168.52.170 -p 5432 -U postgres -d CBSManagement -f 04_Create_Procedures.sql
```

### Step 4: Verify Database Setup

```sql
-- Connect to database
psql -h 192.168.52.170 -p 5432 -U postgres -d CBSManagement

-- Check tables
\dt

-- Verify master data
SELECT * FROM UserMaster;
SELECT * FROM RoleMaster;
SELECT * FROM StateMaster;

-- Should show default admin user and roles
```

---

## Application Configuration

### Step 1: Update appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=YOUR_DB_SERVER;Port=5432;Database=CBSManagement;Username=postgres;Password=YOUR_PASSWORD;Include Error Detail=true"
  },
  "Jwt": {
    "Key": "GENERATE_A_NEW_SECURE_KEY_AT_LEAST_32_CHARACTERS_LONG",
    "Issuer": "CBSManagementSystem",
    "Audience": "CBSManagementSystem",
    "ExpiryHours": 8
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

### Step 2: Generate Secure JWT Key

**PowerShell:**
```powershell
# Generate random 64-character key
$bytes = New-Object Byte[] 32
[Security.Cryptography.RNGCryptoServiceProvider]::Create().GetBytes($bytes)
$key = [Convert]::ToBase64String($bytes)
Write-Host $key
```

**Linux:**
```bash
openssl rand -base64 32
```

### Step 3: Build Application

```bash
cd /path/to/Essentials

# Restore packages
dotnet restore

# Build in Release mode
dotnet build -c Release

# Publish
dotnet publish -c Release -o ./publish
```

---

## IIS Deployment

### Step 1: Install Prerequisites

1. **Install .NET 8.0 Hosting Bundle**
   - Download from: https://dotnet.microsoft.com/download/dotnet/8.0
   - Install: `dotnet-hosting-8.0.x-win.exe`
   - Restart IIS: `iisreset`

2. **Enable IIS Features**
   ```powershell
   # Run as Administrator
   Enable-WindowsOptionalFeature -Online -FeatureName IIS-WebServerRole
   Enable-WindowsOptionalFeature -Online -FeatureName IIS-WebServer
   Enable-WindowsOptionalFeature -Online -FeatureName IIS-CommonHttpFeatures
   Enable-WindowsOptionalFeature -Online -FeatureName IIS-HttpErrors
   Enable-WindowsOptionalFeature -Online -FeatureName IIS-ApplicationDevelopment
   Enable-WindowsOptionalFeature -Online -FeatureName IIS-NetFxExtensibility45
   Enable-WindowsOptionalFeature -Online -FeatureName IIS-HealthAndDiagnostics
   Enable-WindowsOptionalFeature -Online -FeatureName IIS-HttpLogging
   Enable-WindowsOptionalFeature -Online -FeatureName IIS-Security
   Enable-WindowsOptionalFeature -Online -FeatureName IIS-RequestFiltering
   Enable-WindowsOptionalFeature -Online -FeatureName IIS-WebSockets
   ```

### Step 2: Create Application Pool

1. Open IIS Manager
2. Right-click **Application Pools** ? **Add Application Pool**
3. Configure:
   - **Name**: CBSManagement
   - **.NET CLR version**: No Managed Code
   - **Managed pipeline mode**: Integrated
   - Click **OK**

4. Select the new pool ? **Advanced Settings**:
   - **Identity**: ApplicationPoolIdentity
   - **Start Mode**: AlwaysRunning
   - **Idle Time-out (minutes)**: 0
   - **Regular Time Interval (minutes)**: 0

### Step 3: Create Website

1. Right-click **Sites** ? **Add Website**
2. Configure:
   - **Site name**: CBSManagement
   - **Application pool**: CBSManagement
   - **Physical path**: C:\inetpub\wwwroot\CBSManagement
   - **Binding**: 
     - Type: https
     - Port: 443
     - Host name: cbsmanagement.yourdomain.com
   - Click **OK**

### Step 4: Deploy Files

1. **Copy Published Files**
   ```powershell
   # Copy all files from publish folder to IIS directory
   Copy-Item -Path ".\publish\*" -Destination "C:\inetpub\wwwroot\CBSManagement" -Recurse -Force
   ```

2. **Set Permissions**
   ```powershell
   # Grant IIS_IUSRS read access
   icacls "C:\inetpub\wwwroot\CBSManagement" /grant "IIS_IUSRS:(OI)(CI)RX" /T
   ```

### Step 5: Configure SSL Certificate

1. **Using Self-Signed Certificate (Development)**
   ```powershell
   # Create self-signed certificate
   New-SelfSignedCertificate -DnsName "cbsmanagement.yourdomain.com" -CertStoreLocation "cert:\LocalMachine\My"
   ```

2. **Using Production Certificate**
   - Import certificate to Local Machine ? Personal
   - In IIS, select site ? Bindings ? Edit ? Select certificate

### Step 6: Start Website

1. In IIS Manager, select the site
2. Click **Start** in the Actions panel
3. Verify in browser: https://cbsmanagement.yourdomain.com

---

## Docker Deployment

### Step 1: Create Dockerfile

Create `Dockerfile` in project root:

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["Essentials.csproj", "./"]
RUN dotnet restore
COPY . .
RUN dotnet build "Essentials.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Essentials.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Essentials.dll"]
```

### Step 2: Create docker-compose.yml

```yaml
version: '3.8'

services:
  postgres:
    image: postgres:15
    container_name: cbs-postgres
    environment:
      POSTGRES_DB: CBSManagement
      POSTGRES_USER: postgres
      POSTGRES_PASSWORD: P05t9res@dw!n
    ports:
      - "5432:5432"
    volumes:
      - postgres-data:/var/lib/postgresql/data
      - ./Database:/docker-entrypoint-initdb.d
    networks:
      - cbs-network

  web:
    build: .
    container_name: cbs-web
    ports:
      - "8080:80"
      - "8443:443"
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
      - ASPNETCORE_URLS=https://+:443;http://+:80
    depends_on:
      - postgres
    networks:
      - cbs-network

volumes:
  postgres-data:

networks:
  cbs-network:
    driver: bridge
```

### Step 3: Build and Run

```bash
# Build image
docker-compose build

# Start containers
docker-compose up -d

# View logs
docker-compose logs -f

# Stop containers
docker-compose down
```

### Step 4: Access Application

- Application: http://localhost:8080 or https://localhost:8443
- Database: localhost:5432

---

## Post-Deployment

### Step 1: Verify Installation

1. **Check Database Connection**
   ```bash
   # Test connection
   psql -h YOUR_SERVER -p 5432 -U postgres -d CBSManagement -c "SELECT COUNT(*) FROM UserMaster;"
   ```

2. **Test Login**
   - Navigate to: https://your-server/Login
   - Use credentials: admin / Admin@123
   - Should redirect to dashboard

3. **Test API**
   - Navigate to: https://your-server/swagger
   - Should show API documentation

### Step 2: Change Default Password

1. Login with default credentials
2. Go to Profile/Settings
3. Change password immediately
4. Update documentation with new credentials

### Step 3: Create Additional Users

```bash
# Using API or UI
POST /api/auth/register
{
  "userName": "operator1",
  "email": "operator1@company.com",
  "password": "SecurePassword123!",
  "firstName": "John",
  "lastName": "Doe",
  "roleIds": [4]
}
```

### Step 4: Configure Backup

**Database Backup (Daily)**
```bash
# Create backup script
#!/bin/bash
BACKUP_DIR="/backups/cbs"
DATE=$(date +%Y%m%d_%H%M%S)
pg_dump -h 192.168.52.170 -U postgres CBSManagement > "$BACKUP_DIR/cbs_$DATE.sql"

# Keep only last 30 days
find $BACKUP_DIR -name "cbs_*.sql" -mtime +30 -delete
```

**Schedule with cron (Linux)**
```bash
# Edit crontab
crontab -e

# Add daily backup at 2 AM
0 2 * * * /scripts/backup_cbs.sh
```

**Schedule with Task Scheduler (Windows)**
```powershell
# Create scheduled task
$action = New-ScheduledTaskAction -Execute 'powershell.exe' -Argument '-File C:\Scripts\BackupCBS.ps1'
$trigger = New-ScheduledTaskTrigger -Daily -At 2am
Register-ScheduledTask -Action $action -Trigger $trigger -TaskName "CBS_Daily_Backup" -Description "Daily backup of CBS database"
```

### Step 5: Setup Monitoring

1. **Enable Health Checks**
   - Monitor: https://your-server/health
   - Setup alerts for downtime

2. **Log Monitoring**
   - Location: `logs/cbs-management-*.txt`
   - Setup log rotation
   - Monitor for errors

3. **Performance Monitoring**
   - Monitor CPU/Memory usage
   - Database connection pool
   - Response times

---

## Troubleshooting

### Issue: Cannot connect to database

**Solution:**
```bash
# 1. Check PostgreSQL is running
sudo systemctl status postgresql

# 2. Check firewall
sudo ufw allow 5432/tcp

# 3. Verify pg_hba.conf allows connections
sudo nano /etc/postgresql/15/main/pg_hba.conf
# Add: host all all 0.0.0.0/0 md5

# 4. Restart PostgreSQL
sudo systemctl restart postgresql
```

### Issue: 500 Internal Server Error

**Solution:**
1. Check logs in `logs/` folder
2. Verify appsettings.json configuration
3. Check database connection string
4. Ensure all migrations applied

### Issue: JWT Token Invalid

**Solution:**
1. Verify JWT Key in appsettings.json
2. Check token expiration
3. Ensure system clocks are synchronized
4. Clear browser cache/cookies

### Issue: Permission Denied

**Solution:**
```powershell
# Windows - Reset permissions
icacls "C:\inetpub\wwwroot\CBSManagement" /reset /T
icacls "C:\inetpub\wwwroot\CBSManagement" /grant "IIS_IUSRS:(OI)(CI)F" /T
```

```bash
# Linux - Fix ownership
sudo chown -R www-data:www-data /var/www/cbsmanagement
sudo chmod -R 755 /var/www/cbsmanagement
```

---

## Security Checklist

- [ ] Changed default admin password
- [ ] Generated new JWT secret key
- [ ] Enabled HTTPS/SSL
- [ ] Configured firewall rules
- [ ] Setup database backups
- [ ] Enabled audit logging
- [ ] Restricted database access
- [ ] Updated all packages
- [ ] Configured CORS properly
- [ ] Setup monitoring/alerts

---

## Maintenance Tasks

### Daily
- [ ] Check application logs
- [ ] Verify backups completed
- [ ] Monitor disk space

### Weekly
- [ ] Review audit logs
- [ ] Check SSL certificate expiry
- [ ] Monitor service licenses

### Monthly
- [ ] Update NuGet packages
- [ ] Security patch updates
- [ ] Performance review
- [ ] Backup restoration test

---

## Support Contacts

- **Technical Support**: support@cbsmanagement.com
- **Database Issues**: dba@company.com
- **Security Issues**: security@company.com

---

**Document Version**: 1.0  
**Last Updated**: 2024  
**Next Review Date**: 3 months from deployment
