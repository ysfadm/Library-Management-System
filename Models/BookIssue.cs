namespace Library_Management_System.Models
{
    public class BookIssue
    {
        public int IssueId { get; set; }
        public int BookId { get; set; }
        public int UserId { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public string Status { get; set; } // Issued, Returned, Overdue
        public decimal? FineAmount { get; set; }
        public int IssuedBy { get; set; } // Librarian/Admin UserId
        
        // Navigation properties
        public string BookTitle { get; set; }
        public string MemberName { get; set; }
        public string ISBN { get; set; }
    }
}
