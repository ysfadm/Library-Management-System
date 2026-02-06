using Library_Management_System.Data;

namespace Library_Management_System.Forms
{
    public partial class DashboardControl : UserControl
    {
        private readonly BookRepository bookRepository;
        private readonly BookIssueRepository issueRepository;
        private readonly UserRepository userRepository;

        public DashboardControl()
        {
            InitializeComponent();
            bookRepository = new BookRepository();
            issueRepository = new BookIssueRepository();
            userRepository = new UserRepository();
        }

        private void DashboardControl_Load(object sender, EventArgs e)
        {
            LoadDashboardData();
        }

        private void LoadDashboardData()
        {
            try
            {
                var books = bookRepository.GetAllBooks();
                var issues = issueRepository.GetActiveIssues();
                var users = userRepository.GetAllUsers();

                lblTotalBooks.Text = books.Count.ToString();
                lblAvailableBooks.Text = books.Sum(b => b.AvailableCopies).ToString();
                lblIssuedBooks.Text = issues.Count(i => i.Status == "Issued").ToString();
                lblOverdueBooks.Text = issues.Count(i => i.Status == "Overdue").ToString();
                lblTotalUsers.Text = users.Count(u => u.Role == "Member").ToString();

                // Update overdue status
                issueRepository.UpdateOverdueStatus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading dashboard: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializeComponent()
        {
            this.lblDashboardTitle = new System.Windows.Forms.Label();
            this.panelStats = new System.Windows.Forms.FlowLayoutPanel();
            this.panelTotalBooks = new System.Windows.Forms.Panel();
            this.lblTotalBooks = new System.Windows.Forms.Label();
            this.lblTotalBooksLabel = new System.Windows.Forms.Label();
            this.panelAvailableBooks = new System.Windows.Forms.Panel();
            this.lblAvailableBooks = new System.Windows.Forms.Label();
            this.lblAvailableBooksLabel = new System.Windows.Forms.Label();
            this.panelIssuedBooks = new System.Windows.Forms.Panel();
            this.lblIssuedBooks = new System.Windows.Forms.Label();
            this.lblIssuedBooksLabel = new System.Windows.Forms.Label();
            this.panelOverdueBooks = new System.Windows.Forms.Panel();
            this.lblOverdueBooks = new System.Windows.Forms.Label();
            this.lblOverdueBooksLabel = new System.Windows.Forms.Label();
            this.panelTotalUsers = new System.Windows.Forms.Panel();
            this.lblTotalUsers = new System.Windows.Forms.Label();
            this.lblTotalUsersLabel = new System.Windows.Forms.Label();
            this.panelStats.SuspendLayout();
            this.panelTotalBooks.SuspendLayout();
            this.panelAvailableBooks.SuspendLayout();
            this.panelIssuedBooks.SuspendLayout();
            this.panelOverdueBooks.SuspendLayout();
            this.panelTotalUsers.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblDashboardTitle
            // 
            this.lblDashboardTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDashboardTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblDashboardTitle.Location = new System.Drawing.Point(0, 0);
            this.lblDashboardTitle.Name = "lblDashboardTitle";
            this.lblDashboardTitle.Padding = new System.Windows.Forms.Padding(0, 10, 0, 10);
            this.lblDashboardTitle.Size = new System.Drawing.Size(940, 60);
            this.lblDashboardTitle.TabIndex = 0;
            this.lblDashboardTitle.Text = "Dashboard";
            // 
            // panelStats
            // 
            this.panelStats.Controls.Add(this.panelTotalBooks);
            this.panelStats.Controls.Add(this.panelAvailableBooks);
            this.panelStats.Controls.Add(this.panelIssuedBooks);
            this.panelStats.Controls.Add(this.panelOverdueBooks);
            this.panelStats.Controls.Add(this.panelTotalUsers);
            this.panelStats.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelStats.Location = new System.Drawing.Point(0, 60);
            this.panelStats.Name = "panelStats";
            this.panelStats.Padding = new System.Windows.Forms.Padding(10);
            this.panelStats.Size = new System.Drawing.Size(940, 530);
            this.panelStats.TabIndex = 1;
            // 
            // panelTotalBooks
            // 
            this.panelTotalBooks.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.panelTotalBooks.Controls.Add(this.lblTotalBooks);
            this.panelTotalBooks.Controls.Add(this.lblTotalBooksLabel);
            this.panelTotalBooks.Location = new System.Drawing.Point(13, 13);
            this.panelTotalBooks.Name = "panelTotalBooks";
            this.panelTotalBooks.Size = new System.Drawing.Size(200, 120);
            this.panelTotalBooks.TabIndex = 0;
            // 
            // lblTotalBooks
            // 
            this.lblTotalBooks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalBooks.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblTotalBooks.ForeColor = System.Drawing.Color.White;
            this.lblTotalBooks.Location = new System.Drawing.Point(0, 40);
            this.lblTotalBooks.Name = "lblTotalBooks";
            this.lblTotalBooks.Size = new System.Drawing.Size(200, 80);
            this.lblTotalBooks.TabIndex = 1;
            this.lblTotalBooks.Text = "0";
            this.lblTotalBooks.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTotalBooksLabel
            // 
            this.lblTotalBooksLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTotalBooksLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotalBooksLabel.ForeColor = System.Drawing.Color.White;
            this.lblTotalBooksLabel.Location = new System.Drawing.Point(0, 0);
            this.lblTotalBooksLabel.Name = "lblTotalBooksLabel";
            this.lblTotalBooksLabel.Size = new System.Drawing.Size(200, 40);
            this.lblTotalBooksLabel.TabIndex = 0;
            this.lblTotalBooksLabel.Text = "Total Books";
            this.lblTotalBooksLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelAvailableBooks
            // 
            this.panelAvailableBooks.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.panelAvailableBooks.Controls.Add(this.lblAvailableBooks);
            this.panelAvailableBooks.Controls.Add(this.lblAvailableBooksLabel);
            this.panelAvailableBooks.Location = new System.Drawing.Point(219, 13);
            this.panelAvailableBooks.Name = "panelAvailableBooks";
            this.panelAvailableBooks.Size = new System.Drawing.Size(200, 120);
            this.panelAvailableBooks.TabIndex = 1;
            // 
            // lblAvailableBooks
            // 
            this.lblAvailableBooks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAvailableBooks.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblAvailableBooks.ForeColor = System.Drawing.Color.White;
            this.lblAvailableBooks.Location = new System.Drawing.Point(0, 40);
            this.lblAvailableBooks.Name = "lblAvailableBooks";
            this.lblAvailableBooks.Size = new System.Drawing.Size(200, 80);
            this.lblAvailableBooks.TabIndex = 1;
            this.lblAvailableBooks.Text = "0";
            this.lblAvailableBooks.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblAvailableBooksLabel
            // 
            this.lblAvailableBooksLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblAvailableBooksLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblAvailableBooksLabel.ForeColor = System.Drawing.Color.White;
            this.lblAvailableBooksLabel.Location = new System.Drawing.Point(0, 0);
            this.lblAvailableBooksLabel.Name = "lblAvailableBooksLabel";
            this.lblAvailableBooksLabel.Size = new System.Drawing.Size(200, 40);
            this.lblAvailableBooksLabel.TabIndex = 0;
            this.lblAvailableBooksLabel.Text = "Available Copies";
            this.lblAvailableBooksLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelIssuedBooks
            // 
            this.panelIssuedBooks.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(89)))), ((int)(((byte)(182)))));
            this.panelIssuedBooks.Controls.Add(this.lblIssuedBooks);
            this.panelIssuedBooks.Controls.Add(this.lblIssuedBooksLabel);
            this.panelIssuedBooks.Location = new System.Drawing.Point(425, 13);
            this.panelIssuedBooks.Name = "panelIssuedBooks";
            this.panelIssuedBooks.Size = new System.Drawing.Size(200, 120);
            this.panelIssuedBooks.TabIndex = 2;
            // 
            // lblIssuedBooks
            // 
            this.lblIssuedBooks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblIssuedBooks.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblIssuedBooks.ForeColor = System.Drawing.Color.White;
            this.lblIssuedBooks.Location = new System.Drawing.Point(0, 40);
            this.lblIssuedBooks.Name = "lblIssuedBooks";
            this.lblIssuedBooks.Size = new System.Drawing.Size(200, 80);
            this.lblIssuedBooks.TabIndex = 1;
            this.lblIssuedBooks.Text = "0";
            this.lblIssuedBooks.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblIssuedBooksLabel
            // 
            this.lblIssuedBooksLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblIssuedBooksLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblIssuedBooksLabel.ForeColor = System.Drawing.Color.White;
            this.lblIssuedBooksLabel.Location = new System.Drawing.Point(0, 0);
            this.lblIssuedBooksLabel.Name = "lblIssuedBooksLabel";
            this.lblIssuedBooksLabel.Size = new System.Drawing.Size(200, 40);
            this.lblIssuedBooksLabel.TabIndex = 0;
            this.lblIssuedBooksLabel.Text = "Issued Books";
            this.lblIssuedBooksLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelOverdueBooks
            // 
            this.panelOverdueBooks.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.panelOverdueBooks.Controls.Add(this.lblOverdueBooks);
            this.panelOverdueBooks.Controls.Add(this.lblOverdueBooksLabel);
            this.panelOverdueBooks.Location = new System.Drawing.Point(631, 13);
            this.panelOverdueBooks.Name = "panelOverdueBooks";
            this.panelOverdueBooks.Size = new System.Drawing.Size(200, 120);
            this.panelOverdueBooks.TabIndex = 3;
            // 
            // lblOverdueBooks
            // 
            this.lblOverdueBooks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblOverdueBooks.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblOverdueBooks.ForeColor = System.Drawing.Color.White;
            this.lblOverdueBooks.Location = new System.Drawing.Point(0, 40);
            this.lblOverdueBooks.Name = "lblOverdueBooks";
            this.lblOverdueBooks.Size = new System.Drawing.Size(200, 80);
            this.lblOverdueBooks.TabIndex = 1;
            this.lblOverdueBooks.Text = "0";
            this.lblOverdueBooks.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblOverdueBooksLabel
            // 
            this.lblOverdueBooksLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblOverdueBooksLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblOverdueBooksLabel.ForeColor = System.Drawing.Color.White;
            this.lblOverdueBooksLabel.Location = new System.Drawing.Point(0, 0);
            this.lblOverdueBooksLabel.Name = "lblOverdueBooksLabel";
            this.lblOverdueBooksLabel.Size = new System.Drawing.Size(200, 40);
            this.lblOverdueBooksLabel.TabIndex = 0;
            this.lblOverdueBooksLabel.Text = "Overdue Books";
            this.lblOverdueBooksLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelTotalUsers
            // 
            this.panelTotalUsers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(196)))), ((int)(((byte)(15)))));
            this.panelTotalUsers.Controls.Add(this.lblTotalUsers);
            this.panelTotalUsers.Controls.Add(this.lblTotalUsersLabel);
            this.panelTotalUsers.Location = new System.Drawing.Point(13, 139);
            this.panelTotalUsers.Name = "panelTotalUsers";
            this.panelTotalUsers.Size = new System.Drawing.Size(200, 120);
            this.panelTotalUsers.TabIndex = 4;
            // 
            // lblTotalUsers
            // 
            this.lblTotalUsers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalUsers.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblTotalUsers.ForeColor = System.Drawing.Color.White;
            this.lblTotalUsers.Location = new System.Drawing.Point(0, 40);
            this.lblTotalUsers.Name = "lblTotalUsers";
            this.lblTotalUsers.Size = new System.Drawing.Size(200, 80);
            this.lblTotalUsers.TabIndex = 1;
            this.lblTotalUsers.Text = "0";
            this.lblTotalUsers.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTotalUsersLabel
            // 
            this.lblTotalUsersLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTotalUsersLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotalUsersLabel.ForeColor = System.Drawing.Color.White;
            this.lblTotalUsersLabel.Location = new System.Drawing.Point(0, 0);
            this.lblTotalUsersLabel.Name = "lblTotalUsersLabel";
            this.lblTotalUsersLabel.Size = new System.Drawing.Size(200, 40);
            this.lblTotalUsersLabel.TabIndex = 0;
            this.lblTotalUsersLabel.Text = "Total Members";
            this.lblTotalUsersLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // DashboardControl
            // 
            this.Controls.Add(this.panelStats);
            this.Controls.Add(this.lblDashboardTitle);
            this.Name = "DashboardControl";
            this.Size = new System.Drawing.Size(940, 590);
            this.Load += new System.EventHandler(this.DashboardControl_Load);
            this.panelStats.ResumeLayout(false);
            this.panelTotalBooks.ResumeLayout(false);
            this.panelAvailableBooks.ResumeLayout(false);
            this.panelIssuedBooks.ResumeLayout(false);
            this.panelOverdueBooks.ResumeLayout(false);
            this.panelTotalUsers.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblDashboardTitle;
        private System.Windows.Forms.FlowLayoutPanel panelStats;
        private System.Windows.Forms.Panel panelTotalBooks;
        private System.Windows.Forms.Label lblTotalBooks;
        private System.Windows.Forms.Label lblTotalBooksLabel;
        private System.Windows.Forms.Panel panelAvailableBooks;
        private System.Windows.Forms.Label lblAvailableBooks;
        private System.Windows.Forms.Label lblAvailableBooksLabel;
        private System.Windows.Forms.Panel panelIssuedBooks;
        private System.Windows.Forms.Label lblIssuedBooks;
        private System.Windows.Forms.Label lblIssuedBooksLabel;
        private System.Windows.Forms.Panel panelOverdueBooks;
        private System.Windows.Forms.Label lblOverdueBooks;
        private System.Windows.Forms.Label lblOverdueBooksLabel;
        private System.Windows.Forms.Panel panelTotalUsers;
        private System.Windows.Forms.Label lblTotalUsers;
        private System.Windows.Forms.Label lblTotalUsersLabel;
    }
}
