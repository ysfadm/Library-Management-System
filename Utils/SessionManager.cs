using Library_Management_System.Models;

namespace Library_Management_System.Utils
{
    public static class SessionManager
    {
        public static User? CurrentUser { get; set; }

        public static bool IsLoggedIn => CurrentUser != null;

        public static bool IsAdmin => CurrentUser?.Role == "Admin";

        public static bool IsLibrarian => CurrentUser?.Role == "Librarian";

        public static bool IsMember => CurrentUser?.Role == "Member";

        public static void Logout()
        {
            CurrentUser = null;
        }
    }
}
