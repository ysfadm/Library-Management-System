using Microsoft.Data.SqlClient;
using Library_Management_System.Utils;

namespace Library_Management_System.Data
{
    public class DatabaseConnection
    {
        private static readonly string connectionString = @"Data Source=.;Initial Catalog=LibraryDB;Integrated Security=True;TrustServerCertificate=True";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        public static void InitializeDatabase()
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();

                    string createUsersTable = "IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Users') CREATE TABLE Users (UserId INT PRIMARY KEY IDENTITY(1,1), Username NVARCHAR(50) UNIQUE NOT NULL, Password NVARCHAR(255) NOT NULL, FullName NVARCHAR(100) NOT NULL, Email NVARCHAR(100), Role NVARCHAR(20) NOT NULL, CreatedDate DATETIME DEFAULT GETDATE(), IsActive BIT DEFAULT 1)";
                    using (SqlCommand cmd = new SqlCommand(createUsersTable, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    string createBooksTable = "IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Books') CREATE TABLE Books (BookId INT PRIMARY KEY IDENTITY(1,1), ISBN NVARCHAR(20) UNIQUE NOT NULL, Title NVARCHAR(200) NOT NULL, Author NVARCHAR(100) NOT NULL, Publisher NVARCHAR(100), PublicationYear INT, Category NVARCHAR(50), TotalCopies INT DEFAULT 1, AvailableCopies INT DEFAULT 1, ShelfLocation NVARCHAR(20), AddedDate DATETIME DEFAULT GETDATE())";
                    using (SqlCommand cmd = new SqlCommand(createBooksTable, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    string createBookIssuesTable = "IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'BookIssues') CREATE TABLE BookIssues (IssueId INT PRIMARY KEY IDENTITY(1,1), BookId INT FOREIGN KEY REFERENCES Books(BookId), UserId INT FOREIGN KEY REFERENCES Users(UserId), IssueDate DATETIME DEFAULT GETDATE(), DueDate DATETIME NOT NULL, ReturnDate DATETIME NULL, Status NVARCHAR(20) DEFAULT 'Issued', FineAmount DECIMAL(10,2) DEFAULT 0, IssuedBy INT FOREIGN KEY REFERENCES Users(UserId))";
                    using (SqlCommand cmd = new SqlCommand(createBookIssuesTable, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    string checkAdmin = "SELECT COUNT(*) FROM Users WHERE Username = 'admin'";
                    using (SqlCommand cmd = new SqlCommand(checkAdmin, conn))
                    {
                        int count = (int)cmd.ExecuteScalar();
                        if (count == 0)
                        {
                            string hashedPassword = PasswordHelper.HashPassword("admin123");
                            string insertAdmin = "INSERT INTO Users (Username, Password, FullName, Email, Role, IsActive) VALUES (@Username, @Password, @FullName, @Email, @Role, @IsActive)";
                            using (SqlCommand insertCmd = new SqlCommand(insertAdmin, conn))
                            {
                                insertCmd.Parameters.AddWithValue("@Username", "admin");
                                insertCmd.Parameters.AddWithValue("@Password", hashedPassword);
                                insertCmd.Parameters.AddWithValue("@FullName", "System Administrator");
                                insertCmd.Parameters.AddWithValue("@Email", "admin@library.com");
                                insertCmd.Parameters.AddWithValue("@Role", "Admin");
                                insertCmd.Parameters.AddWithValue("@IsActive", true);
                                insertCmd.ExecuteNonQuery();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
