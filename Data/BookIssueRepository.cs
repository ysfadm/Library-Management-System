using Microsoft.Data.SqlClient;
using Library_Management_System.Models;

namespace Library_Management_System.Data
{
    public class BookIssueRepository
    {
        public List<BookIssue> GetAllIssues()
        {
            List<BookIssue> issues = new List<BookIssue>();
            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT bi.*, b.Title, b.ISBN, u.FullName 
                                   FROM BookIssues bi
                                   INNER JOIN Books b ON bi.BookId = b.BookId
                                   INNER JOIN Users u ON bi.UserId = u.UserId
                                   ORDER BY bi.IssueDate DESC";
                    
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            issues.Add(ReadBookIssueFromReader(reader));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error fetching book issues: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return issues;
        }

        public List<BookIssue> GetActiveIssues()
        {
            List<BookIssue> issues = new List<BookIssue>();
            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT bi.*, b.Title, b.ISBN, u.FullName 
                                   FROM BookIssues bi
                                   INNER JOIN Books b ON bi.BookId = b.BookId
                                   INNER JOIN Users u ON bi.UserId = u.UserId
                                   WHERE bi.Status = 'Issued' OR bi.Status = 'Overdue'
                                   ORDER BY bi.DueDate";
                    
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            issues.Add(ReadBookIssueFromReader(reader));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error fetching active issues: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return issues;
        }

        public bool IssueBook(BookIssue issue)
        {
            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    
                    // Check if book is available
                    string checkQuery = "SELECT AvailableCopies FROM Books WHERE BookId = @BookId";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@BookId", issue.BookId);
                        int available = (int)checkCmd.ExecuteScalar();
                        
                        if (available <= 0)
                        {
                            MessageBox.Show("This book is not available for issue.", "Not Available", 
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return false;
                        }
                    }
                    
                    // Insert issue record
                    string query = @"INSERT INTO BookIssues (BookId, UserId, IssueDate, DueDate, Status, IssuedBy)
                                   VALUES (@BookId, @UserId, @IssueDate, @DueDate, @Status, @IssuedBy)";
                    
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@BookId", issue.BookId);
                        cmd.Parameters.AddWithValue("@UserId", issue.UserId);
                        cmd.Parameters.AddWithValue("@IssueDate", issue.IssueDate);
                        cmd.Parameters.AddWithValue("@DueDate", issue.DueDate);
                        cmd.Parameters.AddWithValue("@Status", "Issued");
                        cmd.Parameters.AddWithValue("@IssuedBy", issue.IssuedBy);
                        
                        if (cmd.ExecuteNonQuery() > 0)
                        {
                            // Update book availability
                            string updateQuery = @"UPDATE Books SET AvailableCopies = AvailableCopies - 1 
                                                 WHERE BookId = @BookId";
                            using (SqlCommand updateCmd = new SqlCommand(updateQuery, conn))
                            {
                                updateCmd.Parameters.AddWithValue("@BookId", issue.BookId);
                                updateCmd.ExecuteNonQuery();
                            }
                            return true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error issuing book: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return false;
        }

        public bool ReturnBook(int issueId, decimal fineAmount)
        {
            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    
                    // Get BookId
                    string getBookQuery = "SELECT BookId FROM BookIssues WHERE IssueId = @IssueId";
                    int bookId;
                    using (SqlCommand getCmd = new SqlCommand(getBookQuery, conn))
                    {
                        getCmd.Parameters.AddWithValue("@IssueId", issueId);
                        bookId = (int)getCmd.ExecuteScalar();
                    }
                    
                    // Update issue record
                    string query = @"UPDATE BookIssues SET 
                                   ReturnDate = @ReturnDate, 
                                   Status = 'Returned', 
                                   FineAmount = @FineAmount
                                   WHERE IssueId = @IssueId";
                    
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@IssueId", issueId);
                        cmd.Parameters.AddWithValue("@ReturnDate", DateTime.Now);
                        cmd.Parameters.AddWithValue("@FineAmount", fineAmount);
                        
                        if (cmd.ExecuteNonQuery() > 0)
                        {
                            // Update book availability
                            string updateQuery = @"UPDATE Books SET AvailableCopies = AvailableCopies + 1 
                                                 WHERE BookId = @BookId";
                            using (SqlCommand updateCmd = new SqlCommand(updateQuery, conn))
                            {
                                updateCmd.Parameters.AddWithValue("@BookId", bookId);
                                updateCmd.ExecuteNonQuery();
                            }
                            return true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error returning book: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return false;
        }

        public void UpdateOverdueStatus()
        {
            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"UPDATE BookIssues SET Status = 'Overdue' 
                                   WHERE DueDate < GETDATE() AND Status = 'Issued'";
                    
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating overdue status: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private BookIssue ReadBookIssueFromReader(SqlDataReader reader)
        {
            return new BookIssue
            {
                IssueId = reader.GetInt32(0),
                BookId = reader.GetInt32(1),
                UserId = reader.GetInt32(2),
                IssueDate = reader.GetDateTime(3),
                DueDate = reader.GetDateTime(4),
                ReturnDate = reader.IsDBNull(5) ? null : reader.GetDateTime(5),
                Status = reader.GetString(6),
                FineAmount = reader.IsDBNull(7) ? 0 : reader.GetDecimal(7),
                IssuedBy = reader.GetInt32(8),
                BookTitle = reader.GetString(9),
                ISBN = reader.GetString(10),
                MemberName = reader.GetString(11)
            };
        }
    }
}

