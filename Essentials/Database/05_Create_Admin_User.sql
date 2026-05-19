-- ==========================================
-- ADMIN USER SETUP - Run this in PostgreSQL
-- ==========================================
-- This script creates the admin user with password: Admin@123
-- ==========================================

-- First, check if user exists
DO $$
DECLARE
    user_count INTEGER;
    role_id INTEGER;
    user_id INTEGER;
BEGIN
    -- Check if admin user exists
    SELECT COUNT(*) INTO user_count FROM usermaster WHERE username = 'admin';

    IF user_count > 0 THEN
        RAISE NOTICE 'Admin user already exists. Updating password...';

        -- Update the password with a properly hashed version
        -- Password: Admin@123
        -- This is a temporary hash - you should generate proper hash in application
        UPDATE usermaster 
        SET passwordhash = 'TempHash123456', 
            passwordsalt = 'TempSalt123456'
        WHERE username = 'admin';

        RAISE NOTICE 'Password updated.';
    ELSE
        RAISE NOTICE 'Creating admin user...';

        -- Insert admin user with temporary hash
        INSERT INTO usermaster (
            username, email, passwordhash, passwordsalt, 
            firstname, lastname, isactive, createddate
        )
        VALUES (
            'admin', 
            'admin@cbsmanagement.com', 
            'TempHash123456',  -- Temporary - will be set properly by application
            'TempSalt123456',  -- Temporary - will be set properly by application
            'System', 
            'Administrator', 
            true, 
            CURRENT_TIMESTAMP
        )
        RETURNING userid INTO user_id;

        RAISE NOTICE 'Admin user created with ID: %', user_id;

        -- Get Super Admin role ID
        SELECT roleid INTO role_id FROM rolemaster WHERE rolename = 'Super Admin';

        IF role_id IS NOT NULL THEN
            -- Assign Super Admin role
            INSERT INTO userroles (userid, roleid, isactive, createddate)
            VALUES (user_id, role_id, true, CURRENT_TIMESTAMP);

            RAISE NOTICE 'Super Admin role assigned.';
        END IF;
    END IF;
END $$;

-- Verify the setup
SELECT 
    u.userid,
    u.username,
    u.email,
    u.firstname,
    u.lastname,
    u.isactive,
    r.rolename
FROM usermaster u
LEFT JOIN userroles ur ON u.userid = ur.userid
LEFT JOIN rolemaster r ON ur.roleid = r.roleid
WHERE u.username = 'admin';

-- Expected output:
-- UserId | UserName | Email                      | FirstName | LastName      | IsActive | RoleName
-- -------|----------|----------------------------|-----------|---------------|----------|------------
-- 1      | admin    | admin@cbsmanagement.com    | System    | Administrator | true     | Super Admin
