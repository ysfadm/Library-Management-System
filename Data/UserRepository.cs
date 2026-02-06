using Microsoft.Data.SqlClient;
using Library_Management_System.Models;
using Library_Management_System.Utils;

namespace Library_Management_System.Data
{
    /// <summary>
    /// Repository class for managing user data operations with secure password handling
    /// </summary>
    public class UserRepository
    {
        /// <summary>
        /// Authenticates a user with username and password using BCrypt verification
        /// </summary>
        public User? AuthenticateUser(string username, string password)
        {
            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT UserId, Username, Password, FullName, Email, Role, IsActive 
                                   FROM Users 
                                   WHERE Username = @Username AND IsActive = 1";
                    
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Username", username);
                        
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string hashedPassword = reader.GetString(2);
                                
                                // Verify password using BCrypt
                                if (PasswordHelper.VerifyPassword(password, hashedPassword))
                                {
                                    return new User
                                    {
                                        UserId = reader.GetInt32(0),
                                        Username = reader.GetString(1),
                                        Password = hashedPassword,
                                        FullName = reader.GetString(3),
                                        Email = reader.IsDBNull(4) ? "" : reader.GetString(4),
                                        Role = reader.GetString(5),
                                        IsActive = reader.GetBoolean(6)
                                    };
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Authentication error: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return null;
        }

        public List<User> GetAllUsers()
        {
            List<User> users = new List<User>();
            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT * FROM Users ORDER BY CreatedDate DESC";
                    
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            users.Add(new User
                            {
                                UserId = reader.GetInt32(0),
                                Username = reader.GetString(1),
                                Password = reader.GetString(2),
                                FullName = reader.GetString(3),
                                Email = reader.IsDBNull(4) ? "" : reader.GetString(4),
                                Role = reader.GetString(5),
                                CreatedDate = reader.GetDateTime(6),
                                IsActive = reader.GetBoolean(7)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error fetching users: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return users;
        }

        /// <summary>
        /// Adds a new user with hashed password
        /// </summary>
        public bool AddUser(User user)
        {
            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"INSERT INTO Users (Username, Password, FullName, Email, Role, IsActive)
                                   VALUES (@Username, @Password, @FullName, @Email, @Role, @IsActive)";
                    
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Username", user.Username);
                        // Hash password before storing
                        cmd.Parameters.AddWithValue("@Password", PasswordHelper.HashPassword(user.Password));
                        cmd.Parameters.AddWithValue("@FullName", user.FullName);
                        cmd.Parameters.AddWithValue("@Email", user.Email ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Role", user.Role);
                        cmd.Parameters.AddWithValue("@IsActive", user.IsActive);
                        
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding user: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        /// Updates user information, hashes password if changed
        /// </summary>
        public bool UpdateUser(User user)
        {
            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"UPDATE Users SET 
                                   Username = @Username, 
                                   Password = @Password, 
                                   FullName = @FullName, 
                                   Email = @Email, 
                                   Role = @Role, 
                                   IsActive = @IsActive
                                   WHERE UserId = @UserId";
                    
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserId", user.UserId);
                        cmd.Parameters.AddWithValue("@Username", user.Username);
                        // Hash password if it's being updated
                        cmd.Parameters.AddWithValue("@Password", PasswordHelper.HashPassword(user.Password));
                        cmd.Parameters.AddWithValue("@FullName", user.FullName);
                        cmd.Parameters.AddWithValue("@Email", user.Email ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Role", user.Role);
                        cmd.Parameters.AddWithValue("@IsActive", user.IsActive);
                        
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating user: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public bool DeleteUser(int userId)
        {
            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = "UPDATE Users SET IsActive = 0 WHERE UserId = @UserId";
                    
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserId", userId);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting user: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public User? GetUserById(int userId)
        {
            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT * FROM Users WHERE UserId = @UserId";
                    
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserId", userId);
                        
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new User
                                {
                                    UserId = reader.GetInt32(0),
                                    Username = reader.GetString(1),
                                    Password = reader.GetString(2),
                                    FullName = reader.GetString(3),
                                    Email = reader.IsDBNull(4) ? "" : reader.GetString(4),
                                    Role = reader.GetString(5),
                                    CreatedDate = reader.GetDateTime(6),
                                    IsActive = reader.GetBoolean(7)
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error fetching user: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return null;
        }
    }
}
