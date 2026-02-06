using Library_Management_System.Data;
using Library_Management_System.Forms;
using Library_Management_System.Utils;

namespace Library_Management_System
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            
            // Initialize database
            DatabaseConnection.InitializeDatabase();

            // Show login form
            LoginForm loginForm = new LoginForm();
            if (loginForm.ShowDialog() == DialogResult.OK && SessionManager.IsLoggedIn)
            {
                // Show main form after successful login
                Application.Run(new MainForm());
            }
        }
    }
}
