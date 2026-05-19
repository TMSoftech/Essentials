-- =============================================
-- Master Data Initialization Script
-- =============================================

-- =============================================
-- 1. Insert Default Roles
-- =============================================

INSERT INTO rolemaster (rolename, roledescription, isactive, createddate) VALUES
('Super Admin', 'Full system access with all permissions', TRUE, CURRENT_TIMESTAMP),
('Admin', 'Administrative access to manage users and configurations', TRUE, CURRENT_TIMESTAMP),
('Manager', 'Can view and manage bank infrastructure and services', TRUE, CURRENT_TIMESTAMP),
('Operator', 'Can view data and perform basic operations', TRUE, CURRENT_TIMESTAMP),
('Viewer', 'Read-only access to view reports and data', TRUE, CURRENT_TIMESTAMP);

-- =============================================
-- 2. Insert Default Super Admin User
-- Password: Admin@123 (This should be changed after first login)
-- =============================================

INSERT INTO usermaster (username, email, passwordhash, passwordsalt, firstname, lastname, isactive, createddate) VALUES
('admin', 'admin@cbsmanagement.com', 
'AQAAAAIAAYagAAAAELnD8vWZGqKQqW+9BvwQ3TbVZqKQqW+9BvwQ3TbVZqKQqW+9BvwQ3TbVZqKQqW==', 
'SaltValue123', 
'System', 'Administrator', TRUE, CURRENT_TIMESTAMP);

-- Assign Super Admin role to admin user
INSERT INTO userroles (userid, roleid, isactive, createddate) 
SELECT u.userid, r.roleid, TRUE, CURRENT_TIMESTAMP
FROM usermaster u, rolemaster r
WHERE u.username = 'admin' AND r.rolename = 'Super Admin';

-- =============================================
-- 3. Insert Indian States
-- =============================================

INSERT INTO statemaster (statename, statecode, isactive, createddate) VALUES
('Andhra Pradesh', 'AP', TRUE, CURRENT_TIMESTAMP),
('Arunachal Pradesh', 'AR', TRUE, CURRENT_TIMESTAMP),
('Assam', 'AS', TRUE, CURRENT_TIMESTAMP),
('Bihar', 'BR', TRUE, CURRENT_TIMESTAMP),
('Chhattisgarh', 'CG', TRUE, CURRENT_TIMESTAMP),
('Goa', 'GA', TRUE, CURRENT_TIMESTAMP),
('Gujarat', 'GJ', TRUE, CURRENT_TIMESTAMP),
('Haryana', 'HR', TRUE, CURRENT_TIMESTAMP),
('Himachal Pradesh', 'HP', TRUE, CURRENT_TIMESTAMP),
('Jharkhand', 'JH', TRUE, CURRENT_TIMESTAMP),
('Karnataka', 'KA', TRUE, CURRENT_TIMESTAMP),
('Kerala', 'KL', TRUE, CURRENT_TIMESTAMP),
('Madhya Pradesh', 'MP', TRUE, CURRENT_TIMESTAMP),
('Maharashtra', 'MH', TRUE, CURRENT_TIMESTAMP),
('Manipur', 'MN', TRUE, CURRENT_TIMESTAMP),
('Meghalaya', 'ML', TRUE, CURRENT_TIMESTAMP),
('Mizoram', 'MZ', TRUE, CURRENT_TIMESTAMP),
('Nagaland', 'NL', TRUE, CURRENT_TIMESTAMP),
('Odisha', 'OR', TRUE, CURRENT_TIMESTAMP),
('Punjab', 'PB', TRUE, CURRENT_TIMESTAMP),
('Rajasthan', 'RJ', TRUE, CURRENT_TIMESTAMP),
('Sikkim', 'SK', TRUE, CURRENT_TIMESTAMP),
('Tamil Nadu', 'TN', TRUE, CURRENT_TIMESTAMP),
('Telangana', 'TS', TRUE, CURRENT_TIMESTAMP),
('Tripura', 'TR', TRUE, CURRENT_TIMESTAMP),
('Uttar Pradesh', 'UP', TRUE, CURRENT_TIMESTAMP),
('Uttarakhand', 'UK', TRUE, CURRENT_TIMESTAMP),
('West Bengal', 'WB', TRUE, CURRENT_TIMESTAMP),
('Andaman and Nicobar Islands', 'AN', TRUE, CURRENT_TIMESTAMP),
('Chandigarh', 'CH', TRUE, CURRENT_TIMESTAMP),
('Dadra and Nagar Haveli and Daman and Diu', 'DH', TRUE, CURRENT_TIMESTAMP),
('Delhi', 'DL', TRUE, CURRENT_TIMESTAMP),
('Jammu and Kashmir', 'JK', TRUE, CURRENT_TIMESTAMP),
('Ladakh', 'LA', TRUE, CURRENT_TIMESTAMP),
('Lakshadweep', 'LD', TRUE, CURRENT_TIMESTAMP),
('Puducherry', 'PY', TRUE, CURRENT_TIMESTAMP);

-- =============================================
-- 4. Insert Environment Types
-- =============================================

INSERT INTO environmentmaster (environmentname, environmentcode, environmenttype, isactive, createddate) VALUES
('Production', 'PROD', 'Production', TRUE, CURRENT_TIMESTAMP),
('User Acceptance Testing', 'UAT', 'UAT', TRUE, CURRENT_TIMESTAMP),
('Development', 'DEV', 'Development', TRUE, CURRENT_TIMESTAMP),
('Staging', 'STG', 'Staging', TRUE, CURRENT_TIMESTAMP),
('Quality Assurance', 'QA', 'Testing', TRUE, CURRENT_TIMESTAMP),
('Disaster Recovery', 'DR', 'Production', TRUE, CURRENT_TIMESTAMP);

-- =============================================
-- 5. Insert Sample Data Centers
-- =============================================

INSERT INTO datacentermaster (datacentername, datacentercode, location, city, datacentertype, tier, 
                               totalcapacity, usedcapacity, powercapacity, isactive, createddate)
SELECT 'Primary Data Center - Mumbai', 'DC-MUM-01', 'Navi Mumbai, Maharashtra', 'Mumbai', 
       'Primary', 'Tier III', 200, 85, 2000.00, TRUE, CURRENT_TIMESTAMP
WHERE NOT EXISTS (SELECT 1 FROM datacentermaster WHERE datacentercode = 'DC-MUM-01');

INSERT INTO datacentermaster (datacentername, datacentercode, location, city, datacentertype, tier, 
                               totalcapacity, usedcapacity, powercapacity, isactive, createddate)
SELECT 'DR Data Center - Bangalore', 'DC-BLR-01', 'Whitefield, Karnataka', 'Bangalore', 
       'DR', 'Tier III', 150, 60, 1500.00, TRUE, CURRENT_TIMESTAMP
WHERE NOT EXISTS (SELECT 1 FROM datacentermaster WHERE datacentercode = 'DC-BLR-01');

INSERT INTO datacentermaster (datacentername, datacentercode, location, city, datacentertype, tier, 
                               totalcapacity, usedcapacity, powercapacity, isactive, createddate)
SELECT 'Secondary Data Center - Hyderabad', 'DC-HYD-01', 'Hitech City, Telangana', 'Hyderabad', 
       'Backup', 'Tier II', 100, 45, 1000.00, TRUE, CURRENT_TIMESTAMP
WHERE NOT EXISTS (SELECT 1 FROM datacentermaster WHERE datacentercode = 'DC-HYD-01');

-- =============================================
-- 6. Insert Service Master Data
-- =============================================

INSERT INTO servicemaster (servicename, servicecode, servicetype, servicecategory, defaultport, protocol, isactive, createddate) VALUES
('CBS Core Application', 'CBS-CORE', 'Application', 'Core Banking', 8080, 'HTTP', TRUE, CURRENT_TIMESTAMP),
('CBS Database', 'CBS-DB', 'Database', 'Core Banking', 5432, 'TCP', TRUE, CURRENT_TIMESTAMP),
('Web Application Server', 'WEB-APP', 'Web', 'Core Banking', 443, 'HTTPS', TRUE, CURRENT_TIMESTAMP),
('API Gateway', 'API-GW', 'API', 'Core Banking', 8443, 'HTTPS', TRUE, CURRENT_TIMESTAMP),
('Payment Gateway', 'PAY-GW', 'Application', 'Payment', 9443, 'HTTPS', TRUE, CURRENT_TIMESTAMP),
('Mobile Banking API', 'MOB-API', 'API', 'Mobile Banking', 8445, 'HTTPS', TRUE, CURRENT_TIMESTAMP),
('Internet Banking', 'INET-BANK', 'Web', 'Internet Banking', 443, 'HTTPS', TRUE, CURRENT_TIMESTAMP),
('Report Server', 'RPT-SRV', 'Application', 'Reporting', 8081, 'HTTP', TRUE, CURRENT_TIMESTAMP),
('Batch Processing', 'BATCH-PROC', 'Application', 'Core Banking', 8082, 'HTTP', TRUE, CURRENT_TIMESTAMP),
('Message Queue', 'MSG-QUEUE', 'Middleware', 'Integration', 5672, 'TCP', TRUE, CURRENT_TIMESTAMP),
('File Transfer Service', 'FTP-SRV', 'Application', 'Integration', 22, 'SFTP', TRUE, CURRENT_TIMESTAMP),
('SMS Gateway', 'SMS-GW', 'Application', 'Communication', 8090, 'HTTP', TRUE, CURRENT_TIMESTAMP),
('Email Service', 'EMAIL-SRV', 'Application', 'Communication', 587, 'SMTP', TRUE, CURRENT_TIMESTAMP),
('Authentication Service', 'AUTH-SRV', 'API', 'Security', 8444, 'HTTPS', TRUE, CURRENT_TIMESTAMP),
('Monitoring Service', 'MON-SRV', 'Application', 'Monitoring', 9090, 'HTTP', TRUE, CURRENT_TIMESTAMP),
('Backup Service', 'BACKUP-SRV', 'Application', 'Backup', 8083, 'HTTP', TRUE, CURRENT_TIMESTAMP),
('Load Balancer', 'LB', 'Network', 'Infrastructure', 80, 'HTTP', TRUE, CURRENT_TIMESTAMP),
('Firewall', 'FW', 'Network', 'Security', 443, 'HTTPS', TRUE, CURRENT_TIMESTAMP);

-- =============================================
-- 7. Insert Service Dependencies
-- =============================================

-- CBS Core depends on Database
INSERT INTO servicedependencies (serviceid, dependentserviceid, dependencytype, isactive, createddate)
SELECT s1.serviceid, s2.serviceid, 'Required', TRUE, CURRENT_TIMESTAMP
FROM servicemaster s1, servicemaster s2
WHERE s1.servicecode = 'CBS-CORE' AND s2.servicecode = 'CBS-DB';

-- Web App depends on CBS Core
INSERT INTO servicedependencies (serviceid, dependentserviceid, dependencytype, isactive, createddate)
SELECT s1.serviceid, s2.serviceid, 'Required', TRUE, CURRENT_TIMESTAMP
FROM servicemaster s1, servicemaster s2
WHERE s1.servicecode = 'WEB-APP' AND s2.servicecode = 'CBS-CORE';

-- API Gateway depends on CBS Core
INSERT INTO servicedependencies (serviceid, dependentserviceid, dependencytype, isactive, createddate)
SELECT s1.serviceid, s2.serviceid, 'Required', TRUE, CURRENT_TIMESTAMP
FROM servicemaster s1, servicemaster s2
WHERE s1.servicecode = 'API-GW' AND s2.servicecode = 'CBS-CORE';

-- Mobile Banking depends on API Gateway
INSERT INTO servicedependencies (serviceid, dependentserviceid, dependencytype, isactive, createddate)
SELECT s1.serviceid, s2.serviceid, 'Required', TRUE, CURRENT_TIMESTAMP
FROM servicemaster s1, servicemaster s2
WHERE s1.servicecode = 'MOB-API' AND s2.servicecode = 'API-GW';

-- Internet Banking depends on Web App
INSERT INTO servicedependencies (serviceid, dependentserviceid, dependencytype, isactive, createddate)
SELECT s1.serviceid, s2.serviceid, 'Required', TRUE, CURRENT_TIMESTAMP
FROM servicemaster s1, servicemaster s2
WHERE s1.servicecode = 'INET-BANK' AND s2.servicecode = 'WEB-APP';

-- Payment Gateway depends on CBS Core
INSERT INTO servicedependencies (serviceid, dependentserviceid, dependencytype, isactive, createddate)
SELECT s1.serviceid, s2.serviceid, 'Required', TRUE, CURRENT_TIMESTAMP
FROM servicemaster s1, servicemaster s2
WHERE s1.servicecode = 'PAY-GW' AND s2.servicecode = 'CBS-CORE';

-- =============================================
-- Script Complete
-- =============================================

SELECT 'Master data initialization completed successfully' AS Status;
