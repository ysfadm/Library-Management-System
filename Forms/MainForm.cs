using Library_Management_System.Utils;

namespace Library_Management_System.Forms
{
    public partial class MainForm : Form
    {
        private Button? currentButton;

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            lblUserInfo.Text = $"Logged in as: {SessionManager.CurrentUser?.FullName} ({SessionManager.CurrentUser?.Role})";
            
            // Set button visibility based on role
            if (SessionManager.IsMember)
            {
                btnUsers.Visible = false;
                btnReports.Visible = false;
            }
            else if (SessionManager.IsLibrarian)
            {
                btnUsers.Visible = false;
            }

            // Show dashboard by default
            LoadUserControl(new DashboardControl());
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            HighlightButton((Button)sender);
            LoadUserControl(new DashboardControl());
        }

        private void btnBooks_Click(object sender, EventArgs e)
        {
            HighlightButton((Button)sender);
            LoadUserControl(new BookManagementControl());
        }

        private void btnIssueReturn_Click(object sender, EventArgs e)
        {
            HighlightButton((Button)sender);
            LoadUserControl(new IssueReturnControl());
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            HighlightButton((Button)sender);
            LoadUserControl(new UserManagementControl());
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            HighlightButton((Button)sender);
            LoadUserControl(new ReportsControl());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to logout?", "Confirm Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                SessionManager.Logout();
                this.Close();
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (SessionManager.IsLoggedIn)
            {
                var result = MessageBox.Show("Are you sure you want to exit?", "Confirm Exit",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.No)
                {
                    e.Cancel = true;
                }
            }
        }

        private void LoadUserControl(UserControl control)
        {
            panelContent.Controls.Clear();
            control.Dock = DockStyle.Fill;
            panelContent.Controls.Add(control);
        }

        private void HighlightButton(Button button)
        {
            if (currentButton != null)
            {
                currentButton.BackColor = Color.FromArgb(44, 62, 80);
            }

            currentButton = button;
            currentButton.BackColor = Color.FromArgb(52, 73, 94);
        }
    }
}

