using System;
using System.Security.Cryptography;
using System.Text;
using Npgsql;

namespace Essentials.DatabaseSetup
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===========================================");
            Console.WriteLine("CBS Management - Database Setup Utility");
            Console.WriteLine("===========================================\n");

            string connectionString = "Host=192.168.52.170;Port=5432;Database=CBSManagement;Username=postgres;Password=P05t9res@dw!n";

            try
            {
                using var connection = new NpgsqlConnection(connectionString);
                connection.Open();
                Console.WriteLine("? Connected to database successfully\n");

                // Check if admin user exists
                using (var checkCmd = new NpgsqlCommand("SELECT COUNT(*) FROM UserMaster WHERE UserName = 'admin'", connection))
                {
                    var count = Convert.ToInt32(checkCmd.ExecuteScalar());

                    if (count > 0)
                    {
                        Console.WriteLine("? Admin user already exists. Updating password...");

                        // Generate password hash for Admin@123
                        var (hash, salt) = HashPassword("Admin@123");

                        using var updateCmd = new NpgsqlCommand(
                            "UPDATE UserMaster SET PasswordHash = @hash, PasswordSalt = @salt WHERE UserName = 'admin'", 
                            connection);
                        updateCmd.Parameters.AddWithValue("hash", hash);
                        updateCmd.Parameters.AddWithValue("salt", salt);
                        updateCmd.ExecuteNonQuery();

                        Console.WriteLine("? Admin password updated successfully");
                    }
                    else
                    {
                        Console.WriteLine("Creating admin user...");

                        // Generate password hash for Admin@123
                        var (hash, salt) = HashPassword("Admin@123");

                        // Insert admin user
                        using var insertUserCmd = new NpgsqlCommand(@"
                            INSERT INTO UserMaster (UserName, Email, PasswordHash, PasswordSalt, FirstName, LastName, IsActive, CreatedDate)
                            VALUES ('admin', 'admin@cbsmanagement.com', @hash, @salt, 'System', 'Administrator', true, CURRENT_TIMESTAMP)
                            RETURNING UserId", 
                            connection);
                        insertUserCmd.Parameters.AddWithValue("hash", hash);
                        insertUserCmd.Parameters.AddWithValue("salt", salt);

                        var userId = Convert.ToInt32(insertUserCmd.ExecuteScalar());
                        Console.WriteLine($"? Admin user created with ID: {userId}");

                        // Assign Super Admin role
                        using var checkRoleCmd = new NpgsqlCommand("SELECT RoleId FROM RoleMaster WHERE RoleName = 'Super Admin'", connection);
                        var roleId = checkRoleCmd.ExecuteScalar();

                        if (roleId != null)
                        {
                            using var insertRoleCmd = new NpgsqlCommand(@"
                                INSERT INTO UserRoles (UserId, RoleId, IsActive, CreatedDate)
                                VALUES (@userId, @roleId, true, CURRENT_TIMESTAMP)", 
                                connection);
                            insertRoleCmd.Parameters.AddWithValue("userId", userId);
                            insertRoleCmd.Parameters.AddWithValue("roleId", Convert.ToInt32(roleId));
                            insertRoleCmd.ExecuteNonQuery();

                            Console.WriteLine("? Super Admin role assigned");
                        }
                    }
                }

                Console.WriteLine("\n===========================================");
                Console.WriteLine("? Setup completed successfully!");
                Console.WriteLine("===========================================");
                Console.WriteLine("\nDefault Credentials:");
                Console.WriteLine("  Username: admin");
                Console.WriteLine("  Password: Admin@123");
                Console.WriteLine("\n? Please change this password after first login!");

            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n? Error: {ex.Message}");
                Console.WriteLine($"\nDetails: {ex}");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        static (string hash, string salt) HashPassword(string password)
        {
            using var hmac = new HMACSHA512();
            var salt = Convert.ToBase64String(hmac.Key);
            var hash = Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(password)));
            return (hash, salt);
        }
    }
}
