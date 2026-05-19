-- =============================================
-- Useful Database Views for Reporting
-- =============================================

-- 1. Complete Bank Infrastructure View
CREATE OR REPLACE VIEW vw_BankInfrastructureComplete AS
SELECT 
    b.BankId,
    b.BankName,
    b.BankCode,
    b.BankShortName,
    s.StateName,
    s.StateCode,
    b.City,
    b.IsProduction,
    b.IsUAT,
    b.GoLiveDate,
    bi.InfraId,
    dc.DataCenterName,
    dc.DataCenterCode,
    dc.Location AS DataCenterLocation,
    e.EnvironmentName,
    e.EnvironmentType,
    bi.SetupType,
    bi.FirewallIP,
    bi.LoadBalancerIP,
    bi.StorageCapacityTB,
    bi.StorageUsedTB,
    bi.DRSetup,
    bi.DRLocation,
    b.IsActive
FROM BankMaster b
INNER JOIN StateMaster s ON b.StateId = s.StateId
LEFT JOIN BankInfrastructure bi ON b.BankId = bi.BankId
LEFT JOIN DataCenterMaster dc ON bi.DataCenterId = dc.DataCenterId
LEFT JOIN EnvironmentMaster e ON bi.EnvironmentId = e.EnvironmentId;

-- 2. Server Details with Bank Information
CREATE OR REPLACE VIEW vw_ServerDetailsComplete AS
SELECT 
    sd.ServerId,
    sd.ServerName,
    sd.IPAddress,
    sd.ServerType,
    sd.ServerRole,
    sd.OperatingSystem,
    sd.OSVersion,
    sd.CPUCores,
    sd.RAMSizeGB,
    sd.DiskSizeGB,
    b.BankName,
    b.BankCode,
    s.StateName,
    e.EnvironmentName,
    e.EnvironmentType,
    dc.DataCenterName,
    sd.MonitoringEnabled,
    sd.BackupEnabled,
    sd.LastPatchedDate,
    sd.WarrantyExpiryDate,
    sd.IsActive
FROM ServerDetails sd
INNER JOIN BankMaster b ON sd.BankId = b.BankId
INNER JOIN StateMaster s ON b.StateId = s.StateId
INNER JOIN EnvironmentMaster e ON sd.EnvironmentId = e.EnvironmentId
INNER JOIN BankInfrastructure bi ON sd.InfraId = bi.InfraId
INNER JOIN DataCenterMaster dc ON bi.DataCenterId = dc.DataCenterId;

-- 3. Service Deployment Details
CREATE OR REPLACE VIEW vw_ServiceDeploymentDetails AS
SELECT 
    bs.BankServiceId,
    b.BankName,
    b.BankCode,
    s.StateName,
    sm.ServiceName,
    sm.ServiceCode,
    sm.ServiceType,
    sm.ServiceCategory,
    sd.ServerName,
    sd.IPAddress AS ServerIP,
    bs.IPAddress AS ServiceIP,
    bs.Port,
    bs.Protocol,
    bs.ServiceURL,
    bs.APIEndpoint,
    e.EnvironmentName,
    e.EnvironmentType,
    bs.IsSSLEnabled,
    bs.SSLCertificateExpiry,
    bs.ServiceStatus,
    bs.LastStatusCheck,
    bs.ServiceVersion,
    bs.LicenseExpiryDate,
    bs.IsActive,
    bs.DeploymentDate
FROM BankServices bs
INNER JOIN BankMaster b ON bs.BankId = b.BankId
INNER JOIN StateMaster s ON b.StateId = s.StateId
INNER JOIN ServerDetails sd ON bs.ServerId = sd.ServerId
INNER JOIN ServiceMaster sm ON bs.ServiceId = sm.ServiceId
INNER JOIN EnvironmentMaster e ON bs.EnvironmentId = e.EnvironmentId;

-- 4. Dashboard Summary Statistics
CREATE OR REPLACE VIEW vw_DashboardStatistics AS
SELECT 
    (SELECT COUNT(*) FROM BankMaster WHERE IsActive = TRUE) AS TotalBanks,
    (SELECT COUNT(*) FROM BankMaster WHERE IsProduction = TRUE AND IsActive = TRUE) AS ProductionBanks,
    (SELECT COUNT(*) FROM BankMaster WHERE IsUAT = TRUE AND IsActive = TRUE) AS UATBanks,
    (SELECT COUNT(*) FROM ServerDetails WHERE IsActive = TRUE AND EnvironmentId IN (SELECT EnvironmentId FROM EnvironmentMaster WHERE EnvironmentType = 'Production')) AS ProductionServers,
    (SELECT COUNT(*) FROM ServerDetails WHERE IsActive = TRUE AND EnvironmentId IN (SELECT EnvironmentId FROM EnvironmentMaster WHERE EnvironmentType = 'UAT')) AS UATServers,
    (SELECT COUNT(*) FROM BankServices WHERE IsActive = TRUE) AS TotalActiveServices,
    (SELECT COUNT(*) FROM BankServices WHERE IsActive = TRUE AND ServiceStatus = 'Running') AS RunningServices,
    (SELECT COUNT(*) FROM BankServices WHERE IsActive = TRUE AND ServiceStatus != 'Running') AS StoppedServices,
    (SELECT COUNT(DISTINCT StateId) FROM BankMaster WHERE IsActive = TRUE) AS StatesWithBanks,
    (SELECT COUNT(*) FROM DataCenterMaster WHERE IsActive = TRUE) AS TotalDataCenters;

-- 5. State-wise Bank Distribution
CREATE OR REPLACE VIEW vw_StatewiseBankDistribution AS
SELECT 
    s.StateId,
    s.StateName,
    s.StateCode,
    COUNT(b.BankId) AS TotalBanks,
    SUM(CASE WHEN b.IsProduction = TRUE THEN 1 ELSE 0 END) AS ProductionBanks,
    SUM(CASE WHEN b.IsUAT = TRUE THEN 1 ELSE 0 END) AS UATBanks,
    SUM(CASE WHEN b.IsActive = TRUE THEN 1 ELSE 0 END) AS ActiveBanks,
    SUM(CASE WHEN b.IsActive = FALSE THEN 1 ELSE 0 END) AS InactiveBanks
FROM StateMaster s
LEFT JOIN BankMaster b ON s.StateId = b.StateId
GROUP BY s.StateId, s.StateName, s.StateCode
ORDER BY TotalBanks DESC;

-- 6. Service-wise Analytics
CREATE OR REPLACE VIEW vw_ServicewiseAnalytics AS
SELECT 
    sm.ServiceId,
    sm.ServiceName,
    sm.ServiceCode,
    sm.ServiceType,
    sm.ServiceCategory,
    COUNT(bs.BankServiceId) AS TotalDeployments,
    SUM(CASE WHEN bs.ServiceStatus = 'Running' THEN 1 ELSE 0 END) AS RunningInstances,
    SUM(CASE WHEN bs.ServiceStatus = 'Stopped' THEN 1 ELSE 0 END) AS StoppedInstances,
    SUM(CASE WHEN bs.IsSSLEnabled = TRUE THEN 1 ELSE 0 END) AS SSLEnabledInstances,
    COUNT(DISTINCT bs.BankId) AS BanksUsing,
    MIN(bs.SSLCertificateExpiry) AS EarliestSSLExpiry,
    MIN(bs.LicenseExpiryDate) AS EarliestLicenseExpiry
FROM ServiceMaster sm
LEFT JOIN BankServices bs ON sm.ServiceId = bs.ServiceId AND bs.IsActive = TRUE
GROUP BY sm.ServiceId, sm.ServiceName, sm.ServiceCode, sm.ServiceType, sm.ServiceCategory
ORDER BY TotalDeployments DESC;

-- 7. Server Health Summary
CREATE OR REPLACE VIEW vw_ServerHealthSummary AS
SELECT 
    b.BankName,
    e.EnvironmentName,
    sd.ServerName,
    sd.IPAddress,
    sd.ServerType,
    sd.OperatingSystem,
    sd.CPUCores,
    sd.RAMSizeGB,
    sd.DiskSizeGB,
    sd.MonitoringEnabled,
    sd.BackupEnabled,
    sd.LastPatchedDate,
    sd.WarrantyExpiryDate,
    CASE 
        WHEN sd.WarrantyExpiryDate < CURRENT_DATE THEN 'Expired'
        WHEN sd.WarrantyExpiryDate < CURRENT_DATE + INTERVAL '90 days' THEN 'Expiring Soon'
        ELSE 'Active'
    END AS WarrantyStatus,
    CASE 
        WHEN sd.LastPatchedDate < CURRENT_DATE - INTERVAL '90 days' THEN 'Needs Patching'
        ELSE 'Up to Date'
    END AS PatchStatus,
    sd.IsActive
FROM ServerDetails sd
INNER JOIN BankMaster b ON sd.BankId = b.BankId
INNER JOIN EnvironmentMaster e ON sd.EnvironmentId = e.EnvironmentId
WHERE sd.IsActive = TRUE;

-- 8. Expiring Certificates and Licenses
CREATE OR REPLACE VIEW vw_ExpiringCertificatesLicenses AS
SELECT 
    'SSL Certificate' AS ItemType,
    b.BankName,
    sm.ServiceName,
    bs.ServiceInstanceName,
    bs.SSLCertificateExpiry AS ExpiryDate,
    CASE 
        WHEN bs.SSLCertificateExpiry < CURRENT_DATE THEN 'Expired'
        WHEN bs.SSLCertificateExpiry < CURRENT_DATE + INTERVAL '30 days' THEN 'Critical'
        WHEN bs.SSLCertificateExpiry < CURRENT_DATE + INTERVAL '90 days' THEN 'Warning'
        ELSE 'Active'
    END AS Status
FROM BankServices bs
INNER JOIN BankMaster b ON bs.BankId = b.BankId
INNER JOIN ServiceMaster sm ON bs.ServiceId = sm.ServiceId
WHERE bs.IsSSLEnabled = TRUE AND bs.SSLCertificateExpiry IS NOT NULL

UNION ALL

SELECT 
    'Service License' AS ItemType,
    b.BankName,
    sm.ServiceName,
    bs.ServiceInstanceName,
    bs.LicenseExpiryDate AS ExpiryDate,
    CASE 
        WHEN bs.LicenseExpiryDate < CURRENT_DATE THEN 'Expired'
        WHEN bs.LicenseExpiryDate < CURRENT_DATE + INTERVAL '30 days' THEN 'Critical'
        WHEN bs.LicenseExpiryDate < CURRENT_DATE + INTERVAL '90 days' THEN 'Warning'
        ELSE 'Active'
    END AS Status
FROM BankServices bs
INNER JOIN BankMaster b ON bs.BankId = b.BankId
INNER JOIN ServiceMaster sm ON bs.ServiceId = sm.ServiceId
WHERE bs.LicenseExpiryDate IS NOT NULL

ORDER BY ExpiryDate;

-- 9. User Activity Summary
CREATE OR REPLACE VIEW vw_UserActivitySummary AS
SELECT 
    u.UserId,
    u.UserName,
    u.Email,
    u.FirstName || ' ' || u.LastName AS FullName,
    r.RoleName,
    u.LastLoginDate,
    u.IsActive,
    u.IsLocked,
    (SELECT COUNT(*) FROM AuditLog WHERE UserId = u.UserId AND ActionType = 'LOGIN') AS TotalLogins,
    (SELECT MAX(ActionDate) FROM AuditLog WHERE UserId = u.UserId) AS LastActivity
FROM UserMaster u
LEFT JOIN UserRoles ur ON u.UserId = ur.UserId AND ur.IsActive = TRUE
LEFT JOIN RoleMaster r ON ur.RoleId = r.RoleId;

-- 10. Recent Audit Activities
CREATE OR REPLACE VIEW vw_RecentAuditActivities AS
SELECT 
    a.AuditId,
    a.UserName,
    a.TableName,
    a.ActionType,
    a.Description,
    a.IPAddress,
    a.Browser,
    a.ActionDate,
    EXTRACT(EPOCH FROM (CURRENT_TIMESTAMP - a.ActionDate))/3600 AS HoursAgo
FROM AuditLog a
ORDER BY a.ActionDate DESC
LIMIT 100;

-- =============================================
-- Script Complete
-- =============================================
