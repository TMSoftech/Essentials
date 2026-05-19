-- ==========================================
-- Quick Database Setup Script
-- Run this in PostgreSQL Query Tool
-- ==========================================

-- Step 1: Create the database (run this first, then connect to CBSManagement)
CREATE DATABASE CBSManagement;

-- Step 2: After creating database, connect to it and run the rest

-- You need to manually execute these SQL files in order:
-- 1. Essentials\Database\01_Create_Tables.sql
-- 2. Essentials\Database\02_Insert_Master_Data.sql  
-- 3. Essentials\Database\03_Create_Views.sql
-- 4. Essentials\Database\04_Create_Procedures.sql

-- To verify setup, run:
SELECT COUNT(*) as "Total Tables" FROM information_schema.tables WHERE table_schema = 'public';
SELECT UserName, Email FROM UserMaster WHERE UserName = 'admin';

-- Expected results:
-- Total Tables: 13
-- UserName: admin, Email: admin@cbsmanagement.com
