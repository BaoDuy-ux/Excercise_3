using System;
using System.Data;
using System.Data.SqlClient;

namespace Multi_Socket
{
    public static class DatabaseHelper
    {
        // CẤU HÌNH CHO SQL SERVER MICROSOFT
        // Connection string đã được cấu hình cho SQL Server thông thường
        
        // Option A: SQL Server với tên mặc định (MSSQLSERVER)
        private static string connectionString = "Data Source=DESKTOP-OC58STH;Initial Catalog=MultiSocketDB;Integrated Security=True;TrustServerCertificate=True";
        
        // Option B: SQL Server Express (nếu bạn cài SQL Express, bỏ comment dòng này và comment dòng trên)
        // private static string connectionString = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=MultiSocketDB;Integrated Security=True;TrustServerCertificate=True";
        
        // Option C: SQL Server với username/password
        // private static string connectionString = "Data Source=localhost;Initial Catalog=MultiSocketDB;User ID=sa;Password=yourpassword;TrustServerCertificate=True";

        public static void CreateDatabaseIfNotExists()
        {
            try
            {
                // Connect to master database to create the database
                // Sử dụng cùng connection string nhưng thay Initial Catalog=master
                string masterConnString = connectionString.Replace("Initial Catalog=MultiSocketDB", "Initial Catalog=master");
                
                using (SqlConnection connection = new SqlConnection(masterConnString))
                {
                    connection.Open();
                    string createDbQuery = @"
                        IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'MultiSocketDB')
                        BEGIN
                            CREATE DATABASE MultiSocketDB
                        END";
                    
                    using (SqlCommand command = new SqlCommand(createDbQuery, connection))
                    {
                        command.ExecuteNonQuery();
                        Console.WriteLine("Database created successfully!");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating database: {ex.Message}");
                System.Windows.Forms.MessageBox.Show($"Lỗi tạo database: {ex.Message}\n\nHãy xem file HUONG_DAN_DATABASE.txt để biết cách thiết lập.", 
                    "Lỗi Database", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
            }
        }

        public static void CreateTablesIfNotExists()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string createTableQuery = @"
                        IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Users' AND xtype='U')
                        BEGIN
                            CREATE TABLE Users (
                                UserId INT PRIMARY KEY IDENTITY(1,1),
                                Username NVARCHAR(50) UNIQUE NOT NULL,
                                Password NVARCHAR(256) NOT NULL,
                                Email NVARCHAR(100) NOT NULL,
                                FullName NVARCHAR(100),
                                Birthday DATE
                            )
                        END";
                    
                    using (SqlCommand command = new SqlCommand(createTableQuery, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating tables: {ex.Message}");
            }
        }

        public static bool CheckUsernameExists(string username)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT COUNT(*) FROM Users WHERE Username = @Username";
                    
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Username", username);
                        int count = (int)command.ExecuteScalar();
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error checking username: {ex.Message}");
                return false;
            }
        }

        public static bool RegisterUser(string username, string password, string email, string fullName, DateTime? birthday)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"
                        INSERT INTO Users (Username, Password, Email, FullName, Birthday)
                        VALUES (@Username, @Password, @Email, @FullName, @Birthday)";
                    
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Username", username);
                        command.Parameters.AddWithValue("@Password", password);
                        command.Parameters.AddWithValue("@Email", email);
                        command.Parameters.AddWithValue("@FullName", fullName ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@Birthday", birthday ?? (object)DBNull.Value);
                        
                        command.ExecuteNonQuery();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error registering user: {ex.Message}");
                return false;
            }
        }

        public static dynamic LoginUser(string username, string password)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"
                        SELECT UserId, Username, Email, FullName, Birthday
                        FROM Users
                        WHERE Username = @Username AND Password = @Password";
                    
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Username", username);
                        command.Parameters.AddWithValue("@Password", password);
                        
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new
                                {
                                    userId = reader["UserId"],
                                    username = reader["Username"].ToString(),
                                    email = reader["Email"].ToString(),
                                    fullname = reader["FullName"]?.ToString() ?? "",
                                    birthday = reader["Birthday"] != DBNull.Value ? ((DateTime)reader["Birthday"]).ToString("yyyy-MM-dd") : ""
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error logging in user: {ex.Message}");
            }
            return null;
        }
    }
}

