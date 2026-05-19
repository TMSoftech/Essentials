-- =============================================
-- Stored Procedures for Common Operations
-- =============================================

-- 1. Procedure to Log Audit Trail
CREATE OR REPLACE FUNCTION sp_LogAudit(
    p_UserId INT,
    p_UserName VARCHAR,
    p_TableName VARCHAR,
    p_RecordId INT,
    p_ActionType VARCHAR,
    p_OldValue TEXT,
    p_NewValue TEXT,
    p_IPAddress VARCHAR,
    p_Browser VARCHAR,
    p_Description TEXT
)
RETURNS VOID AS $$
BEGIN
    INSERT INTO AuditLog (UserId, UserName, TableName, RecordId, ActionType, OldValue, NewValue, IPAddress, Browser, Description, ActionDate)
    VALUES (p_UserId, p_UserName, p_TableName, p_RecordId, p_ActionType, p_OldValue, p_NewValue, p_IPAddress, p_Browser, p_Description, CURRENT_TIMESTAMP);
END;
$$ LANGUAGE plpgsql;

-- 2. Function to Get Dashboard Statistics
CREATE OR REPLACE FUNCTION fn_GetDashboardStats()
RETURNS TABLE (
    TotalBanks BIGINT,
    ProductionBanks BIGINT,
    UATBanks BIGINT,
    ProductionServers BIGINT,
    UATServers BIGINT,
    ActiveServices BIGINT,
    RunningServices BIGINT,
    StoppedServices BIGINT,
    StatesWithBanks BIGINT,
    TotalDataCenters BIGINT
) AS $$
BEGIN
    RETURN QUERY
    SELECT 
        (SELECT COUNT(*) FROM BankMaster WHERE IsActive = TRUE),
        (SELECT COUNT(*) FROM BankMaster WHERE IsProduction = TRUE AND IsActive = TRUE),
        (SELECT COUNT(*) FROM BankMaster WHERE IsUAT = TRUE AND IsActive = TRUE),
        (SELECT COUNT(*) FROM ServerDetails WHERE IsActive = TRUE AND EnvironmentId IN (SELECT EnvironmentId FROM EnvironmentMaster WHERE EnvironmentType = 'Production')),
        (SELECT COUNT(*) FROM ServerDetails WHERE IsActive = TRUE AND EnvironmentId IN (SELECT EnvironmentId FROM EnvironmentMaster WHERE EnvironmentType = 'UAT')),
        (SELECT COUNT(*) FROM BankServices WHERE IsActive = TRUE),
        (SELECT COUNT(*) FROM BankServices WHERE IsActive = TRUE AND ServiceStatus = 'Running'),
        (SELECT COUNT(*) FROM BankServices WHERE IsActive = TRUE AND ServiceStatus != 'Running'),
        (SELECT COUNT(DISTINCT StateId) FROM BankMaster WHERE IsActive = TRUE),
        (SELECT COUNT(*) FROM DataCenterMaster WHERE IsActive = TRUE);
END;
$$ LANGUAGE plpgsql;

-- 3. Procedure to Search Banks with Multiple Criteria
CREATE OR REPLACE FUNCTION fn_SearchBanks(
    p_BankName VARCHAR DEFAULT NULL,
    p_BankCode VARCHAR DEFAULT NULL,
    p_StateId INT DEFAULT NULL,
    p_IsProduction BOOLEAN DEFAULT NULL,
    p_IsActive BOOLEAN DEFAULT NULL
)
RETURNS TABLE (
    BankId INT,
    BankName VARCHAR,
    BankCode VARCHAR,
    StateName VARCHAR,
    City VARCHAR,
    IsProduction BOOLEAN,
    IsUAT BOOLEAN,
    GoLiveDate DATE,
    IsActive BOOLEAN
) AS $$
BEGIN
    RETURN QUERY
    SELECT 
        b.BankId,
        b.BankName,
        b.BankCode,
        s.StateName,
        b.City,
        b.IsProduction,
        b.IsUAT,
        b.GoLiveDate,
        b.IsActive
    FROM BankMaster b
    INNER JOIN StateMaster s ON b.StateId = s.StateId
    WHERE 
        (p_BankName IS NULL OR b.BankName ILIKE '%' || p_BankName || '%')
        AND (p_BankCode IS NULL OR b.BankCode = p_BankCode)
        AND (p_StateId IS NULL OR b.StateId = p_StateId)
        AND (p_IsProduction IS NULL OR b.IsProduction = p_IsProduction)
        AND (p_IsActive IS NULL OR b.IsActive = p_IsActive)
    ORDER BY b.BankName;
END;
$$ LANGUAGE plpgsql;

-- 4. Function to Get Server Health Report
CREATE OR REPLACE FUNCTION fn_GetServerHealthReport()
RETURNS TABLE (
    ServerId INT,
    ServerName VARCHAR,
    BankName VARCHAR,
    EnvironmentName VARCHAR,
    IPAddress VARCHAR,
    WarrantyStatus VARCHAR,
    PatchStatus VARCHAR,
    MonitoringEnabled BOOLEAN,
    BackupEnabled BOOLEAN
) AS $$
BEGIN
    RETURN QUERY
    SELECT 
        sd.ServerId,
        sd.ServerName,
        b.BankName,
        e.EnvironmentName,
        sd.IPAddress,
        CASE 
            WHEN sd.WarrantyExpiryDate < CURRENT_DATE THEN 'Expired'
            WHEN sd.WarrantyExpiryDate < CURRENT_DATE + INTERVAL '90 days' THEN 'Expiring Soon'
            ELSE 'Active'
        END AS WarrantyStatus,
        CASE 
            WHEN sd.LastPatchedDate < CURRENT_DATE - INTERVAL '90 days' THEN 'Needs Patching'
            ELSE 'Up to Date'
        END AS PatchStatus,
        sd.MonitoringEnabled,
        sd.BackupEnabled
    FROM ServerDetails sd
    INNER JOIN BankMaster b ON sd.BankId = b.BankId
    INNER JOIN EnvironmentMaster e ON sd.EnvironmentId = e.EnvironmentId
    WHERE sd.IsActive = TRUE
    ORDER BY sd.ServerName;
END;
$$ LANGUAGE plpgsql;

-- 5. Function to Get Expiring Items (Certificates/Licenses)
CREATE OR REPLACE FUNCTION fn_GetExpiringItems(p_DaysThreshold INT DEFAULT 90)
RETURNS TABLE (
    ItemType VARCHAR,
    BankName VARCHAR,
    ServiceName VARCHAR,
    InstanceName VARCHAR,
    ExpiryDate DATE,
    DaysUntilExpiry INT,
    Status VARCHAR
) AS $$
BEGIN
    RETURN QUERY
    SELECT 
        'SSL Certificate'::VARCHAR AS ItemType,
        b.BankName,
        sm.ServiceName,
        bs.ServiceInstanceName,
        bs.SSLCertificateExpiry AS ExpiryDate,
        (bs.SSLCertificateExpiry - CURRENT_DATE)::INT AS DaysUntilExpiry,
        CASE 
            WHEN bs.SSLCertificateExpiry < CURRENT_DATE THEN 'Expired'
            WHEN bs.SSLCertificateExpiry < CURRENT_DATE + INTERVAL '30 days' THEN 'Critical'
            WHEN bs.SSLCertificateExpiry < CURRENT_DATE + p_DaysThreshold THEN 'Warning'
            ELSE 'Active'
        END AS Status
    FROM BankServices bs
    INNER JOIN BankMaster b ON bs.BankId = b.BankId
    INNER JOIN ServiceMaster sm ON bs.ServiceId = sm.ServiceId
    WHERE bs.IsSSLEnabled = TRUE 
        AND bs.SSLCertificateExpiry IS NOT NULL
        AND bs.SSLCertificateExpiry < CURRENT_DATE + p_DaysThreshold

    UNION ALL

    SELECT 
        'Service License'::VARCHAR AS ItemType,
        b.BankName,
        sm.ServiceName,
        bs.ServiceInstanceName,
        bs.LicenseExpiryDate AS ExpiryDate,
        (bs.LicenseExpiryDate - CURRENT_DATE)::INT AS DaysUntilExpiry,
        CASE 
            WHEN bs.LicenseExpiryDate < CURRENT_DATE THEN 'Expired'
            WHEN bs.LicenseExpiryDate < CURRENT_DATE + INTERVAL '30 days' THEN 'Critical'
            WHEN bs.LicenseExpiryDate < CURRENT_DATE + p_DaysThreshold THEN 'Warning'
            ELSE 'Active'
        END AS Status
    FROM BankServices bs
    INNER JOIN BankMaster b ON bs.BankId = b.BankId
    INNER JOIN ServiceMaster sm ON bs.ServiceId = sm.ServiceId
    WHERE bs.LicenseExpiryDate IS NOT NULL
        AND bs.LicenseExpiryDate < CURRENT_DATE + p_DaysThreshold

    ORDER BY ExpiryDate;
END;
$$ LANGUAGE plpgsql;

-- 6. Function for Advanced Search
CREATE OR REPLACE FUNCTION fn_AdvancedSearch(
    p_SearchType VARCHAR, -- 'Bank', 'Server', 'Service', 'State', 'Environment', 'IP', 'DataCenter'
    p_SearchValue VARCHAR
)
RETURNS TABLE (
    ResultType VARCHAR,
    Id INT,
    Name VARCHAR,
    Code VARCHAR,
    Details TEXT,
    Status VARCHAR
) AS $$
BEGIN
    IF p_SearchType = 'Bank' THEN
        RETURN QUERY
        SELECT 
            'Bank'::VARCHAR AS ResultType,
            b.BankId AS Id,
            b.BankName AS Name,
            b.BankCode AS Code,
            ('State: ' || s.StateName || ', City: ' || COALESCE(b.City, 'N/A')) AS Details,
            CASE WHEN b.IsActive THEN 'Active' ELSE 'Inactive' END AS Status
        FROM BankMaster b
        INNER JOIN StateMaster s ON b.StateId = s.StateId
        WHERE b.BankName ILIKE '%' || p_SearchValue || '%' 
           OR b.BankCode ILIKE '%' || p_SearchValue || '%';

    ELSIF p_SearchType = 'Server' THEN
        RETURN QUERY
        SELECT 
            'Server'::VARCHAR AS ResultType,
            sd.ServerId AS Id,
            sd.ServerName AS Name,
            sd.IPAddress AS Code,
            ('Bank: ' || b.BankName || ', OS: ' || COALESCE(sd.OperatingSystem, 'N/A')) AS Details,
            CASE WHEN sd.IsActive THEN 'Active' ELSE 'Inactive' END AS Status
        FROM ServerDetails sd
        INNER JOIN BankMaster b ON sd.BankId = b.BankId
        WHERE sd.ServerName ILIKE '%' || p_SearchValue || '%' 
           OR sd.IPAddress ILIKE '%' || p_SearchValue || '%';

    ELSIF p_SearchType = 'Service' THEN
        RETURN QUERY
        SELECT 
            'Service'::VARCHAR AS ResultType,
            bs.BankServiceId AS Id,
            sm.ServiceName AS Name,
            sm.ServiceCode AS Code,
            ('Bank: ' || b.BankName || ', Status: ' || COALESCE(bs.ServiceStatus, 'Unknown')) AS Details,
            CASE WHEN bs.IsActive THEN 'Active' ELSE 'Inactive' END AS Status
        FROM BankServices bs
        INNER JOIN ServiceMaster sm ON bs.ServiceId = sm.ServiceId
        INNER JOIN BankMaster b ON bs.BankId = b.BankId
        WHERE sm.ServiceName ILIKE '%' || p_SearchValue || '%' 
           OR sm.ServiceCode ILIKE '%' || p_SearchValue || '%';

    ELSIF p_SearchType = 'IP' THEN
        RETURN QUERY
        SELECT 
            'Server'::VARCHAR AS ResultType,
            sd.ServerId AS Id,
            sd.ServerName AS Name,
            sd.IPAddress AS Code,
            ('Bank: ' || b.BankName || ', Type: ' || COALESCE(sd.ServerType, 'N/A')) AS Details,
            CASE WHEN sd.IsActive THEN 'Active' ELSE 'Inactive' END AS Status
        FROM ServerDetails sd
        INNER JOIN BankMaster b ON sd.BankId = b.BankId
        WHERE sd.IPAddress ILIKE '%' || p_SearchValue || '%' 
           OR sd.PrivateIPAddress ILIKE '%' || p_SearchValue || '%';

    ELSE
        RETURN;
    END IF;
END;
$$ LANGUAGE plpgsql;

-- 7. Procedure to Deactivate Bank and Related Records
CREATE OR REPLACE FUNCTION sp_DeactivateBank(
    p_BankId INT,
    p_UserId INT,
    p_UserName VARCHAR
)
RETURNS VOID AS $$
BEGIN
    -- Deactivate Bank
    UPDATE BankMaster SET IsActive = FALSE, ModifiedBy = p_UserId, ModifiedDate = CURRENT_TIMESTAMP
    WHERE BankId = p_BankId;

    -- Deactivate Infrastructure
    UPDATE BankInfrastructure SET IsActive = FALSE, ModifiedBy = p_UserId, ModifiedDate = CURRENT_TIMESTAMP
    WHERE BankId = p_BankId;

    -- Deactivate Servers
    UPDATE ServerDetails SET IsActive = FALSE, ModifiedBy = p_UserId, ModifiedDate = CURRENT_TIMESTAMP
    WHERE BankId = p_BankId;

    -- Deactivate Services
    UPDATE BankServices SET IsActive = FALSE, ModifiedBy = p_UserId, ModifiedDate = CURRENT_TIMESTAMP
    WHERE BankId = p_BankId;

    -- Log Audit
    INSERT INTO AuditLog (UserId, UserName, TableName, RecordId, ActionType, Description, ActionDate)
    VALUES (p_UserId, p_UserName, 'BankMaster', p_BankId, 'DEACTIVATE', 'Bank and all related records deactivated', CURRENT_TIMESTAMP);
END;
$$ LANGUAGE plpgsql;

-- =============================================
-- Script Complete
-- =============================================
