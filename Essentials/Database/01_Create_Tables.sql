-- =============================================
-- Core Banking Management System - Database Schema
-- Database: PostgreSQL
-- Version: 1.0
-- =============================================

-- Drop tables if exists (in reverse order of dependencies)
DROP TABLE IF EXISTS auditlog CASCADE;
DROP TABLE IF EXISTS servicedependencies CASCADE;
DROP TABLE IF EXISTS bankservices CASCADE;
DROP TABLE IF EXISTS serverdetails CASCADE;
DROP TABLE IF EXISTS bankinfrastructure CASCADE;
DROP TABLE IF EXISTS servicemaster CASCADE;
DROP TABLE IF EXISTS environmentmaster CASCADE;
DROP TABLE IF EXISTS datacentermaster CASCADE;
DROP TABLE IF EXISTS bankmaster CASCADE;
DROP TABLE IF EXISTS statemaster CASCADE;
DROP TABLE IF EXISTS userroles CASCADE;
DROP TABLE IF EXISTS rolemaster CASCADE;
DROP TABLE IF EXISTS usermaster CASCADE;

-- =============================================
-- 1. User Management Tables
-- =============================================

-- Role Master Table
CREATE TABLE rolemaster (
    roleid SERIAL PRIMARY KEY,
    rolename VARCHAR(100) NOT NULL UNIQUE,
    roledescription VARCHAR(500),
    isactive BOOLEAN DEFAULT TRUE,
    createdby INT,
    createddate TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    modifiedby INT,
    modifieddate TIMESTAMP
);

-- User Master Table
CREATE TABLE usermaster (
    userid SERIAL PRIMARY KEY,
    username VARCHAR(100) NOT NULL UNIQUE,
    email VARCHAR(200) NOT NULL UNIQUE,
    passwordhash VARCHAR(500) NOT NULL,
    passwordsalt VARCHAR(500) NOT NULL,
    firstname VARCHAR(100) NOT NULL,
    lastname VARCHAR(100) NOT NULL,
    phonenumber VARCHAR(20),
    isactive BOOLEAN DEFAULT TRUE,
    lastlogindate TIMESTAMP,
    failedloginattempts INT DEFAULT 0,
    islocked BOOLEAN DEFAULT FALSE,
    lockoutend TIMESTAMP,
    createdby INT,
    createddate TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    modifiedby INT,
    modifieddate TIMESTAMP
);

-- User Roles Mapping Table
CREATE TABLE userroles (
    userroleid SERIAL PRIMARY KEY,
    userid INT NOT NULL,
    roleid INT NOT NULL,
    isactive BOOLEAN DEFAULT TRUE,
    createdby INT,
    createddate TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    modifiedby INT,
    modifieddate TIMESTAMP,
    CONSTRAINT fk_userroles_user FOREIGN KEY (userid) REFERENCES usermaster(userid),
    CONSTRAINT fk_userroles_role FOREIGN KEY (roleid) REFERENCES rolemaster(roleid),
    CONSTRAINT uk_userroles UNIQUE (userid, roleid)
);

-- =============================================
-- 2. Master Data Tables
-- =============================================

-- State Master Table
CREATE TABLE statemaster (
    stateid SERIAL PRIMARY KEY,
    statename VARCHAR(100) NOT NULL UNIQUE,
    statecode VARCHAR(10) NOT NULL UNIQUE,
    country VARCHAR(100) DEFAULT 'India',
    isactive BOOLEAN DEFAULT TRUE,
    createdby INT,
    createddate TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    modifiedby INT,
    modifieddate TIMESTAMP
);

-- Bank Master Table
CREATE TABLE bankmaster (
    bankid SERIAL PRIMARY KEY,
    bankname VARCHAR(200) NOT NULL,
    bankcode VARCHAR(50) NOT NULL UNIQUE,
    bankshortname VARCHAR(100),
    stateid INT NOT NULL,
    city VARCHAR(100),
    address TEXT,
    contactperson VARCHAR(100),
    contactemail VARCHAR(200),
    contactphone VARCHAR(20),
    ifsccode VARCHAR(20),
    banktype VARCHAR(50), -- Public/Private/Cooperative
    isproduction BOOLEAN DEFAULT FALSE,
    isuat BOOLEAN DEFAULT FALSE,
    golivedate DATE,
    contractstartdate DATE,
    contractenddate DATE,
    annuallicensefee DECIMAL(18,2),
    isactive BOOLEAN DEFAULT TRUE,
    createdby INT,
    createddate TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    modifiedby INT,
    modifieddate TIMESTAMP,
    CONSTRAINT fk_bank_state FOREIGN KEY (stateid) REFERENCES statemaster(stateid)
);

-- Data Center Master Table
CREATE TABLE datacentermaster (
    datacenterid SERIAL PRIMARY KEY,
    datacentername VARCHAR(200) NOT NULL,
    datacentercode VARCHAR(50) NOT NULL UNIQUE,
    location VARCHAR(200),
    address TEXT,
    stateid INT,
    city VARCHAR(100),
    datacentertype VARCHAR(50), -- Primary/DR/Backup
    tier VARCHAR(20), -- Tier I, II, III, IV
    totalcapacity INT, -- in Racks
    usedcapacity INT,
    powercapacity DECIMAL(10,2), -- in KW
    coolingcapacity DECIMAL(10,2),
    contactperson VARCHAR(100),
    contactemail VARCHAR(200),
    contactphone VARCHAR(20),
    isactive BOOLEAN DEFAULT TRUE,
    createdby INT,
    createddate TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    modifiedby INT,
    modifieddate TIMESTAMP,
    CONSTRAINT fk_datacenter_state FOREIGN KEY (stateid) REFERENCES statemaster(stateid)
);

-- Environment Master Table
CREATE TABLE environmentmaster (
    environmentid SERIAL PRIMARY KEY,
    environmentname VARCHAR(100) NOT NULL UNIQUE,
    environmentcode VARCHAR(20) NOT NULL UNIQUE,
    environmenttype VARCHAR(50), -- Production/UAT/Development/Staging
    description VARCHAR(500),
    isactive BOOLEAN DEFAULT TRUE,
    createdby INT,
    createddate TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    modifiedby INT,
    modifieddate TIMESTAMP
);

-- Service Master Table
CREATE TABLE servicemaster (
    serviceid SERIAL PRIMARY KEY,
    servicename VARCHAR(200) NOT NULL,
    servicecode VARCHAR(50) NOT NULL UNIQUE,
    servicetype VARCHAR(100), -- Application/Database/Web/API/Middleware
    servicecategory VARCHAR(100), -- Core Banking/Payment/Reporting
    defaultport INT,
    protocol VARCHAR(20), -- HTTP/HTTPS/TCP/UDP
    description TEXT,
    vendorname VARCHAR(200),
    supportcontact VARCHAR(200),
    supportemail VARCHAR(200),
    documentationurl VARCHAR(500),
    isactive BOOLEAN DEFAULT TRUE,
    createdby INT,
    createddate TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    modifiedby INT,
    modifieddate TIMESTAMP
);

-- =============================================
-- 3. Infrastructure Tables
-- =============================================

-- Bank Infrastructure Table
CREATE TABLE bankinfrastructure (
    infraid SERIAL PRIMARY KEY,
    bankid INT NOT NULL,
    datacenterid INT NOT NULL,
    environmentid INT NOT NULL,
    setuptype VARCHAR(50), -- Primary/DR/Backup
    networksegment VARCHAR(100),
    vlanid VARCHAR(50),
    subnetmask VARCHAR(50),
    gateway VARCHAR(50),
    dnsprimary VARCHAR(50),
    dnssecondary VARCHAR(50),
    firewallip VARCHAR(50),
    firewallmodel VARCHAR(100),
    loadbalancerip VARCHAR(50),
    loadbalancermodel VARCHAR(100),
    vpntype VARCHAR(50),
    vpnendpoint VARCHAR(200),
    backupsolution VARCHAR(200),
    backupschedule VARCHAR(200),
    backupretentiondays INT,
    storagetype VARCHAR(100), -- SAN/NAS/DAS
    storagecapacitytb DECIMAL(10,2),
    storageusedtb DECIMAL(10,2),
    drsetup BOOLEAN DEFAULT FALSE,
    drlocation VARCHAR(200),
    rtominutes INT, -- Recovery Time Objective
    rpominutes INT, -- Recovery Point Objective
    isactive BOOLEAN DEFAULT TRUE,
    createdby INT,
    createddate TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    modifiedby INT,
    modifieddate TIMESTAMP,
    CONSTRAINT fk_bankinfra_bank FOREIGN KEY (bankid) REFERENCES bankmaster(bankid),
    CONSTRAINT fk_bankinfra_datacenter FOREIGN KEY (datacenterid) REFERENCES datacentermaster(datacenterid),
    CONSTRAINT fk_bankinfra_environment FOREIGN KEY (environmentid) REFERENCES environmentmaster(environmentid)
);

-- Server Details Table
CREATE TABLE serverdetails (
    serverid SERIAL PRIMARY KEY,
    bankid INT NOT NULL,
    infraid INT NOT NULL,
    environmentid INT NOT NULL,
    servername VARCHAR(200) NOT NULL,
    servertype VARCHAR(100), -- Physical/Virtual/Container
    hostname VARCHAR(200),
    ipaddress VARCHAR(50) NOT NULL,
    privateipaddress VARCHAR(50),
    macaddress VARCHAR(50),
    operatingsystem VARCHAR(100),
    osversion VARCHAR(50),
    cpucores INT,
    ramsizegb INT,
    disksizegb INT,
    disktype VARCHAR(50), -- SSD/HDD/NVMe
    serverrole VARCHAR(100), -- Application/Database/Web/API
    vmhost VARCHAR(200),
    hypervisortype VARCHAR(50), -- VMware/Hyper-V/KVM
    serverlocation VARCHAR(200),
    racknumber VARCHAR(50),
    rackposition VARCHAR(50),
    serialnumber VARCHAR(100),
    assettag VARCHAR(100),
    purchasedate DATE,
    warrantyexpirydate DATE,
    patchingschedule VARCHAR(200),
    lastpatcheddate DATE,
    monitoringenabled BOOLEAN DEFAULT TRUE,
    monitoringtool VARCHAR(100),
    backupenabled BOOLEAN DEFAULT TRUE,
    antivirusinstalled BOOLEAN DEFAULT FALSE,
    isactive BOOLEAN DEFAULT TRUE,
    createdby INT,
    createddate TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    modifiedby INT,
    modifieddate TIMESTAMP,
    CONSTRAINT fk_server_bank FOREIGN KEY (bankid) REFERENCES bankmaster(bankid),
    CONSTRAINT fk_server_infra FOREIGN KEY (infraid) REFERENCES bankinfrastructure(infraid),
    CONSTRAINT fk_server_environment FOREIGN KEY (environmentid) REFERENCES environmentmaster(environmentid)
);

-- Bank Services Table
CREATE TABLE bankservices (
    bankserviceid SERIAL PRIMARY KEY,
    bankid INT NOT NULL,
    serverid INT NOT NULL,
    serviceid INT NOT NULL,
    environmentid INT NOT NULL,
    serviceinstancename VARCHAR(200),
    ipaddress VARCHAR(50),
    port INT,
    protocol VARCHAR(20),
    serviceurl VARCHAR(500),
    apiendpoint VARCHAR(500),
    applicationpath VARCHAR(500),
    configpath VARCHAR(500),
    logpath VARCHAR(500),
    serviceaccount VARCHAR(200),
    issslenabled BOOLEAN DEFAULT FALSE,
    sslcertificateexpiry DATE,
    sslissuer VARCHAR(200),
    healthcheckurl VARCHAR(500),
    healthcheckinterval INT, -- in minutes
    startuptype VARCHAR(50), -- Automatic/Manual/Disabled
    servicestatus VARCHAR(50), -- Running/Stopped/Paused
    laststatuscheck TIMESTAMP,
    serviceversion VARCHAR(50),
    licensekey VARCHAR(500),
    licenseexpirydate DATE,
    isactive BOOLEAN DEFAULT TRUE,
    deploymentdate DATE,
    lastrestartdate TIMESTAMP,
    createdby INT,
    createddate TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    modifiedby INT,
    modifieddate TIMESTAMP,
    CONSTRAINT fk_bankservice_bank FOREIGN KEY (bankid) REFERENCES bankmaster(bankid),
    CONSTRAINT fk_bankservice_server FOREIGN KEY (serverid) REFERENCES serverdetails(serverid),
    CONSTRAINT fk_bankservice_service FOREIGN KEY (serviceid) REFERENCES servicemaster(serviceid),
    CONSTRAINT fk_bankservice_environment FOREIGN KEY (environmentid) REFERENCES environmentmaster(environmentid)
);

-- Service Dependencies Table
CREATE TABLE servicedependencies (
    dependencyid SERIAL PRIMARY KEY,
    serviceid INT NOT NULL,
    dependentserviceid INT NOT NULL,
    dependencytype VARCHAR(50), -- Required/Optional
    description VARCHAR(500),
    isactive BOOLEAN DEFAULT TRUE,
    createdby INT,
    createddate TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    modifiedby INT,
    modifieddate TIMESTAMP,
    CONSTRAINT fk_servicedep_service FOREIGN KEY (serviceid) REFERENCES servicemaster(serviceid),
    CONSTRAINT fk_servicedep_depservice FOREIGN KEY (dependentserviceid) REFERENCES servicemaster(serviceid),
    CONSTRAINT uk_servicedependency UNIQUE (serviceid, dependentserviceid)
);

-- =============================================
-- 4. Audit Log Table
-- =============================================

CREATE TABLE auditlog (
    auditid SERIAL PRIMARY KEY,
    userid INT,
    username VARCHAR(100),
    tablename VARCHAR(100),
    recordid INT,
    actiontype VARCHAR(50), -- INSERT/UPDATE/DELETE/LOGIN/LOGOUT
    oldvalue TEXT,
    newvalue TEXT,
    ipaddress VARCHAR(50),
    browser VARCHAR(200),
    actiondate TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    description TEXT
);

-- =============================================
-- 5. Create Indexes for Performance
-- =============================================

-- User Management Indexes
CREATE INDEX idx_usermaster_email ON usermaster(email);
CREATE INDEX idx_usermaster_username ON usermaster(username);
CREATE INDEX idx_usermaster_isactive ON usermaster(isactive);
CREATE INDEX idx_userroles_userid ON userroles(userid);

-- Master Data Indexes
CREATE INDEX idx_bankmaster_bankcode ON bankmaster(bankcode);
CREATE INDEX idx_bankmaster_stateid ON bankmaster(stateid);
CREATE INDEX idx_bankmaster_isactive ON bankmaster(isactive);
CREATE INDEX idx_statemaster_statecode ON statemaster(statecode);
CREATE INDEX idx_servicemaster_servicecode ON servicemaster(servicecode);
CREATE INDEX idx_servicemaster_servicetype ON servicemaster(servicetype);

-- Infrastructure Indexes
CREATE INDEX idx_bankinfra_bankid ON bankinfrastructure(bankid);
CREATE INDEX idx_bankinfra_datacenterid ON bankinfrastructure(datacenterid);
CREATE INDEX idx_bankinfra_environmentid ON bankinfrastructure(environmentid);

CREATE INDEX idx_server_bankid ON serverdetails(bankid);
CREATE INDEX idx_server_ipaddress ON serverdetails(ipaddress);
CREATE INDEX idx_server_servername ON serverdetails(servername);
CREATE INDEX idx_server_environmentid ON serverdetails(environmentid);

CREATE INDEX idx_bankservice_bankid ON bankservices(bankid);
CREATE INDEX idx_bankservice_serverid ON bankservices(serverid);
CREATE INDEX idx_bankservice_serviceid ON bankservices(serviceid);
CREATE INDEX idx_bankservice_environmentid ON bankservices(environmentid);
CREATE INDEX idx_bankservice_isactive ON bankservices(isactive);

-- Audit Log Indexes
CREATE INDEX idx_auditlog_userid ON auditlog(userid);
CREATE INDEX idx_auditlog_tablename ON auditlog(tablename);
CREATE INDEX idx_auditlog_actiondate ON auditlog(actiondate);
CREATE INDEX idx_auditlog_actiontype ON auditlog(actiontype);

-- =============================================
-- Script Complete
-- =============================================
