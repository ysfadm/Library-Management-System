using Microsoft.Data.SqlClient;
using Library_Management_System.Models;

namespace Library_Management_System.Data
{
    public class BookRepository
    {
        public List<Book> GetAllBooks()
        {
            List<Book> books = new List<Book>();
            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT * FROM Books ORDER BY Title";
                    
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            books.Add(ReadBookFromReader(reader));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error fetching books: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return books;
        }

        public List<Book> SearchBooks(string searchTerm)
        {
            List<Book> books = new List<Book>();
            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT * FROM Books 
                                   WHERE Title LIKE @Search 
                                   OR Author LIKE @Search 
                                   OR ISBN LIKE @Search 
                                   OR Category LIKE @Search
                                   ORDER BY Title";
                    
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Search", $"%{searchTerm}%");
                        
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                books.Add(ReadBookFromReader(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error searching books: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return books;
        }

        public bool AddBook(Book book)
        {
            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"INSERT INTO Books (ISBN, Title, Author, Publisher, PublicationYear, 
                                   Category, TotalCopies, AvailableCopies, ShelfLocation)
                                   VALUES (@ISBN, @Title, @Author, @Publisher, @PublicationYear, 
                                   @Category, @TotalCopies, @AvailableCopies, @ShelfLocation)";
                    
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ISBN", book.ISBN);
                        cmd.Parameters.AddWithValue("@Title", book.Title);
                        cmd.Parameters.AddWithValue("@Author", book.Author);
                        cmd.Parameters.AddWithValue("@Publisher", book.Publisher ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@PublicationYear", book.PublicationYear);
                        cmd.Parameters.AddWithValue("@Category", book.Category ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@TotalCopies", book.TotalCopies);
                        cmd.Parameters.AddWithValue("@AvailableCopies", book.AvailableCopies);
                        cmd.Parameters.AddWithValue("@ShelfLocation", book.ShelfLocation ?? (object)DBNull.Value);
                        
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding book: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public bool UpdateBook(Book book)
        {
            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"UPDATE Books SET 
                                   ISBN = @ISBN, 
                                   Title = @Title, 
                                   Author = @Author, 
                                   Publisher = @Publisher, 
                                   PublicationYear = @PublicationYear, 
                                   Category = @Category, 
                                   TotalCopies = @TotalCopies, 
                                   AvailableCopies = @AvailableCopies, 
                                   ShelfLocation = @ShelfLocation
                                   WHERE BookId = @BookId";
                    
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@BookId", book.BookId);
                        cmd.Parameters.AddWithValue("@ISBN", book.ISBN);
                        cmd.Parameters.AddWithValue("@Title", book.Title);
                        cmd.Parameters.AddWithValue("@Author", book.Author);
                        cmd.Parameters.AddWithValue("@Publisher", book.Publisher ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@PublicationYear", book.PublicationYear);
                        cmd.Parameters.AddWithValue("@Category", book.Category ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@TotalCopies", book.TotalCopies);
                        cmd.Parameters.AddWithValue("@AvailableCopies", book.AvailableCopies);
                        cmd.Parameters.AddWithValue("@ShelfLocation", book.ShelfLocation ?? (object)DBNull.Value);
                        
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating book: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public bool DeleteBook(int bookId)
        {
            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = "DELETE FROM Books WHERE BookId = @BookId";
                    
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@BookId", bookId);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting book: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public bool UpdateBookAvailability(int bookId, int change)
        {
            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"UPDATE Books SET AvailableCopies = AvailableCopies + @Change 
                                   WHERE BookId = @BookId";
                    
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@BookId", bookId);
                        cmd.Parameters.AddWithValue("@Change", change);
                        
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating book availability: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private Book ReadBookFromReader(SqlDataReader reader)
        {
            return new Book
            {
                BookId = reader.GetInt32(0),
                ISBN = reader.GetString(1),
                Title = reader.GetString(2),
                Author = reader.GetString(3),
                Publisher = reader.IsDBNull(4) ? "" : reader.GetString(4),
                PublicationYear = reader.GetInt32(5),
                Category = reader.IsDBNull(6) ? "" : reader.GetString(6),
                TotalCopies = reader.GetInt32(7),
                AvailableCopies = reader.GetInt32(8),
                ShelfLocation = reader.IsDBNull(9) ? "" : reader.GetString(9),
                AddedDate = reader.GetDateTime(10)
            };
        }
    }
}

