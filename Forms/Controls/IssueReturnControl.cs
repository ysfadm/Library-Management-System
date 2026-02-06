using Library_Management_System.Data;
using Library_Management_System.Models;
using Library_Management_System.Utils;

namespace Library_Management_System.Forms
{
    public partial class IssueReturnControl : UserControl
    {
        private readonly BookIssueRepository issueRepository;
        private readonly BookRepository bookRepository;
        private readonly UserRepository userRepository;

        public IssueReturnControl()
        {
            InitializeComponent();
            issueRepository = new BookIssueRepository();
            bookRepository = new BookRepository();
            userRepository = new UserRepository();
        }

        private void IssueReturnControl_Load(object sender, EventArgs e)
        {
            LoadActiveIssues();
            LoadBooks();
            LoadMembers();
        }

        private void LoadActiveIssues()
        {
            dgvIssues.DataSource = null;
            var issues = issueRepository.GetActiveIssues();
            dgvIssues.DataSource = issues;
            
            if (dgvIssues.Columns.Count > 0)
            {
                dgvIssues.Columns["IssueId"].Visible = false;
                dgvIssues.Columns["BookId"].Visible = false;
                dgvIssues.Columns["UserId"].Visible = false;
                dgvIssues.Columns["IssuedBy"].Visible = false;
            }
        }

        private void LoadBooks()
        {
            var books = bookRepository.GetAllBooks().Where(b => b.AvailableCopies > 0).ToList();
            cmbBooks.DataSource = books;
            cmbBooks.DisplayMember = "Title";
            cmbBooks.ValueMember = "BookId";
        }

        private void LoadMembers()
        {
            var members = userRepository.GetAllUsers().Where(u => u.Role == "Member" && u.IsActive).ToList();
            cmbMembers.DataSource = members;
            cmbMembers.DisplayMember = "FullName";
            cmbMembers.ValueMember = "UserId";
        }

        private void btnIssue_Click(object sender, EventArgs e)
        {
            if (cmbBooks.SelectedValue == null || cmbMembers.SelectedValue == null)
            {
                MessageBox.Show("Please select both a book and a member.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var issue = new BookIssue
            {
                BookId = (int)cmbBooks.SelectedValue,
                UserId = (int)cmbMembers.SelectedValue,
                IssueDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays((int)numDays.Value),
                IssuedBy = SessionManager.CurrentUser!.UserId
            };

            if (issueRepository.IssueBook(issue))
            {
                MessageBox.Show("Book issued successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadActiveIssues();
                LoadBooks();
            }
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (dgvIssues.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an issue to return.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var issue = (BookIssue)dgvIssues.SelectedRows[0].DataBoundItem;
            decimal fineAmount = 0;

            if (issue.Status == "Overdue")
            {
                int overdueDays = (DateTime.Now - issue.DueDate).Days;
                fineAmount = overdueDays * 1; // $1 per day fine
                
                var result = MessageBox.Show($"This book is overdue by {overdueDays} days.\nFine amount: ${fineAmount}\n\nProceed with return?",
                    "Overdue Book", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                
                if (result == DialogResult.No) return;
            }

            if (issueRepository.ReturnBook(issue.IssueId, fineAmount))
            {
                MessageBox.Show($"Book returned successfully!\n{(fineAmount > 0 ? $"Fine: ${fineAmount}" : "")}", 
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadActiveIssues();
                LoadBooks();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadActiveIssues();
            LoadBooks();
            LoadMembers();
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelIssue = new System.Windows.Forms.Panel();
            this.btnIssue = new System.Windows.Forms.Button();
            this.numDays = new System.Windows.Forms.NumericUpDown();
            this.lblDays = new System.Windows.Forms.Label();
            this.cmbMembers = new System.Windows.Forms.ComboBox();
            this.lblMember = new System.Windows.Forms.Label();
            this.cmbBooks = new System.Windows.Forms.ComboBox();
            this.lblBook = new System.Windows.Forms.Label();
            this.lblIssueTitle = new System.Windows.Forms.Label();
            this.panelReturn = new System.Windows.Forms.Panel();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnReturn = new System.Windows.Forms.Button();
            this.dgvIssues = new System.Windows.Forms.DataGridView();
            this.lblReturnTitle = new System.Windows.Forms.Label();
            this.panelIssue.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDays)).BeginInit();
            this.panelReturn.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIssues)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Padding = new System.Windows.Forms.Padding(0, 10, 0, 10);
            this.lblTitle.Size = new System.Drawing.Size(940, 60);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Issue / Return Books";
            // 
            // panelIssue
            // 
            this.panelIssue.BackColor = System.Drawing.Color.White;
            this.panelIssue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelIssue.Controls.Add(this.btnIssue);
            this.panelIssue.Controls.Add(this.numDays);
            this.panelIssue.Controls.Add(this.lblDays);
            this.panelIssue.Controls.Add(this.cmbMembers);
            this.panelIssue.Controls.Add(this.lblMember);
            this.panelIssue.Controls.Add(this.cmbBooks);
            this.panelIssue.Controls.Add(this.lblBook);
            this.panelIssue.Controls.Add(this.lblIssueTitle);
            this.panelIssue.Location = new System.Drawing.Point(10, 70);
            this.panelIssue.Name = "panelIssue";
            this.panelIssue.Padding = new System.Windows.Forms.Padding(10);
            this.panelIssue.Size = new System.Drawing.Size(920, 180);
            this.panelIssue.TabIndex = 1;
            // 
            // lblIssueTitle
            // 
            this.lblIssueTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblIssueTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblIssueTitle.Location = new System.Drawing.Point(10, 10);
            this.lblIssueTitle.Name = "lblIssueTitle";
            this.lblIssueTitle.Size = new System.Drawing.Size(898, 30);
            this.lblIssueTitle.TabIndex = 0;
            this.lblIssueTitle.Text = "Issue New Book";
            // 
            // lblBook
            // 
            this.lblBook.AutoSize = true;
            this.lblBook.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblBook.Location = new System.Drawing.Point(20, 55);
            this.lblBook.Name = "lblBook";
            this.lblBook.Size = new System.Drawing.Size(43, 19);
            this.lblBook.TabIndex = 1;
            this.lblBook.Text = "Book:";
            // 
            // cmbBooks
            // 
            this.cmbBooks.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBooks.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbBooks.FormattingEnabled = true;
            this.cmbBooks.Location = new System.Drawing.Point(120, 52);
            this.cmbBooks.Name = "cmbBooks";
            this.cmbBooks.Size = new System.Drawing.Size(400, 25);
            this.cmbBooks.TabIndex = 0;
            // 
            // lblMember
            // 
            this.lblMember.AutoSize = true;
            this.lblMember.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblMember.Location = new System.Drawing.Point(20, 90);
            this.lblMember.Name = "lblMember";
            this.lblMember.Size = new System.Drawing.Size(64, 19);
            this.lblMember.TabIndex = 3;
            this.lblMember.Text = "Member:";
            // 
            // cmbMembers
            // 
            this.cmbMembers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMembers.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbMembers.FormattingEnabled = true;
            this.cmbMembers.Location = new System.Drawing.Point(120, 87);
            this.cmbMembers.Name = "cmbMembers";
            this.cmbMembers.Size = new System.Drawing.Size(400, 25);
            this.cmbMembers.TabIndex = 1;
            // 
            // lblDays
            // 
            this.lblDays.AutoSize = true;
            this.lblDays.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDays.Location = new System.Drawing.Point(20, 125);
            this.lblDays.Name = "lblDays";
            this.lblDays.Size = new System.Drawing.Size(92, 19);
            this.lblDays.TabIndex = 5;
            this.lblDays.Text = "Days to Issue:";
            // 
            // numDays
            // 
            this.numDays.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numDays.Location = new System.Drawing.Point(120, 122);
            this.numDays.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
            this.numDays.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numDays.Name = "numDays";
            this.numDays.Size = new System.Drawing.Size(120, 25);
            this.numDays.TabIndex = 2;
            this.numDays.Value = new decimal(new int[] { 14, 0, 0, 0 });
            // 
            // btnIssue
            // 
            this.btnIssue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnIssue.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIssue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnIssue.ForeColor = System.Drawing.Color.White;
            this.btnIssue.Location = new System.Drawing.Point(550, 87);
            this.btnIssue.Name = "btnIssue";
            this.btnIssue.Size = new System.Drawing.Size(120, 35);
            this.btnIssue.TabIndex = 3;
            this.btnIssue.Text = "Issue Book";
            this.btnIssue.UseVisualStyleBackColor = false;
            this.btnIssue.Click += new System.EventHandler(this.btnIssue_Click);
            // 
            // panelReturn
            // 
            this.panelReturn.BackColor = System.Drawing.Color.White;
            this.panelReturn.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelReturn.Controls.Add(this.dgvIssues);
            this.panelReturn.Controls.Add(this.btnRefresh);
            this.panelReturn.Controls.Add(this.btnReturn);
            this.panelReturn.Controls.Add(this.lblReturnTitle);
            this.panelReturn.Location = new System.Drawing.Point(10, 260);
            this.panelReturn.Name = "panelReturn";
            this.panelReturn.Padding = new System.Windows.Forms.Padding(10);
            this.panelReturn.Size = new System.Drawing.Size(920, 320);
            this.panelReturn.TabIndex = 2;
            // 
            // lblReturnTitle
            // 
            this.lblReturnTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblReturnTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblReturnTitle.Location = new System.Drawing.Point(10, 10);
            this.lblReturnTitle.Name = "lblReturnTitle";
            this.lblReturnTitle.Size = new System.Drawing.Size(898, 30);
            this.lblReturnTitle.TabIndex = 0;
            this.lblReturnTitle.Text = "Active Issues";
            // 
            // btnReturn
            // 
            this.btnReturn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnReturn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReturn.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnReturn.ForeColor = System.Drawing.Color.White;
            this.btnReturn.Location = new System.Drawing.Point(690, 45);
            this.btnReturn.Name = "btnReturn";
            this.btnReturn.Size = new System.Drawing.Size(100, 30);
            this.btnReturn.TabIndex = 1;
            this.btnReturn.Text = "Return Book";
            this.btnReturn.UseVisualStyleBackColor = false;
            this.btnReturn.Click += new System.EventHandler(this.btnReturn_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(800, 45);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(100, 30);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "?? Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // dgvIssues
            // 
            this.dgvIssues.AllowUserToAddRows = false;
            this.dgvIssues.AllowUserToDeleteRows = false;
            this.dgvIssues.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvIssues.BackgroundColor = System.Drawing.Color.White;
            this.dgvIssues.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvIssues.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvIssues.Location = new System.Drawing.Point(13, 85);
            this.dgvIssues.MultiSelect = false;
            this.dgvIssues.Name = "dgvIssues";
            this.dgvIssues.ReadOnly = true;
            this.dgvIssues.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvIssues.Size = new System.Drawing.Size(892, 220);
            this.dgvIssues.TabIndex = 3;
            // 
            // IssueReturnControl
            // 
            this.Controls.Add(this.panelReturn);
            this.Controls.Add(this.panelIssue);
            this.Controls.Add(this.lblTitle);
            this.Name = "IssueReturnControl";
            this.Size = new System.Drawing.Size(940, 590);
            this.Load += new System.EventHandler(this.IssueReturnControl_Load);
            this.panelIssue.ResumeLayout(false);
            this.panelIssue.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDays)).EndInit();
            this.panelReturn.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvIssues)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelIssue;
        private System.Windows.Forms.Label lblIssueTitle;
        private System.Windows.Forms.Label lblBook;
        private System.Windows.Forms.ComboBox cmbBooks;
        private System.Windows.Forms.Label lblMember;
        private System.Windows.Forms.ComboBox cmbMembers;
        private System.Windows.Forms.Label lblDays;
        private System.Windows.Forms.NumericUpDown numDays;
        private System.Windows.Forms.Button btnIssue;
        private System.Windows.Forms.Panel panelReturn;
        private System.Windows.Forms.Label lblReturnTitle;
        private System.Windows.Forms.Button btnReturn;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView dgvIssues;
    }
}
