using Library_Management_System.Data;
using System.Text;

namespace Library_Management_System.Forms
{
    public partial class ReportsControl : UserControl
    {
        private readonly BookRepository bookRepository;
        private readonly BookIssueRepository issueRepository;
        private readonly UserRepository userRepository;

        public ReportsControl()
        {
            InitializeComponent();
            bookRepository = new BookRepository();
            issueRepository = new BookIssueRepository();
            userRepository = new UserRepository();
        }

        private void ReportsControl_Load(object sender, EventArgs e)
        {
            cmbReportType.Items.AddRange(new string[] {
                "Most Borrowed Books",
                "Overdue Books",
                "Active Members",
                "Books by Category",
                "Monthly Statistics"
            });
            cmbReportType.SelectedIndex = 0;
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            if (cmbReportType.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a report type.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            GenerateReport();
        }

        private void GenerateReport()
        {
            dgvReport.DataSource = null;
            txtSummary.Clear();

            switch (cmbReportType.SelectedIndex)
            {
                case 0:
                    GenerateMostBorrowedBooksReport();
                    break;
                case 1:
                    GenerateOverdueBooksReport();
                    break;
                case 2:
                    GenerateActiveMembersReport();
                    break;
                case 3:
                    GenerateBooksByCategoryReport();
                    break;
                case 4:
                    GenerateMonthlyStatisticsReport();
                    break;
            }
        }

        private void GenerateMostBorrowedBooksReport()
        {
            var issues = issueRepository.GetAllIssues();
            var books = bookRepository.GetAllBooks();

            var report = issues
                .GroupBy(i => i.BookId)
                .Select(g => new
                {
                    BookTitle = books.FirstOrDefault(b => b.BookId == g.Key)?.Title ?? "Unknown",
                    ISBN = books.FirstOrDefault(b => b.BookId == g.Key)?.ISBN ?? "N/A",
                    Author = books.FirstOrDefault(b => b.BookId == g.Key)?.Author ?? "N/A",
                    TimesIssued = g.Count(),
                    CurrentlyAvailable = books.FirstOrDefault(b => b.BookId == g.Key)?.AvailableCopies ?? 0
                })
                .OrderByDescending(x => x.TimesIssued)
                .ToList();

            dgvReport.DataSource = report;

            var summary = new StringBuilder();
            summary.AppendLine($"Total Unique Books Borrowed: {report.Count}");
            summary.AppendLine($"Total Borrowing Transactions: {issues.Count}");
            if (report.Any())
            {
                summary.AppendLine($"Most Popular Book: {report.First().BookTitle} ({report.First().TimesIssued} times)");
            }
            txtSummary.Text = summary.ToString();
        }

        private void GenerateOverdueBooksReport()
        {
            issueRepository.UpdateOverdueStatus();
            var overdueIssues = issueRepository.GetAllIssues()
                .Where(i => i.Status == "Overdue")
                .Select(i => new
                {
                    i.IssueId,
                    i.BookTitle,
                    i.ISBN,
                    MemberName = i.MemberName,
                    i.IssueDate,
                    i.DueDate,
                    DaysOverdue = (DateTime.Now - i.DueDate).Days,
                    EstimatedFine = (DateTime.Now - i.DueDate).Days * 1.0m
                })
                .OrderByDescending(x => x.DaysOverdue)
                .ToList();

            dgvReport.DataSource = overdueIssues;

            var summary = new StringBuilder();
            summary.AppendLine($"Total Overdue Books: {overdueIssues.Count}");
            summary.AppendLine($"Total Estimated Fines: ${overdueIssues.Sum(x => x.EstimatedFine):F2}");
            if (overdueIssues.Any())
            {
                summary.AppendLine($"Longest Overdue: {overdueIssues.First().DaysOverdue} days");
            }
            txtSummary.Text = summary.ToString();
        }

        private void GenerateActiveMembersReport()
        {
            var users = userRepository.GetAllUsers()
                .Where(u => u.Role == "Member" && u.IsActive)
                .ToList();

            var issues = issueRepository.GetAllIssues();

            var report = users
                .Select(u => new
                {
                    u.Username,
                    u.FullName,
                    u.Email,
                    CurrentlyBorrowed = issues.Count(i => i.UserId == u.UserId && (i.Status == "Issued" || i.Status == "Overdue")),
                    TotalBorrowed = issues.Count(i => i.UserId == u.UserId),
                    OverdueBooks = issues.Count(i => i.UserId == u.UserId && i.Status == "Overdue"),
                    u.CreatedDate
                })
                .OrderByDescending(x => x.TotalBorrowed)
                .ToList();

            dgvReport.DataSource = report;

            var summary = new StringBuilder();
            summary.AppendLine($"Total Active Members: {users.Count}");
            summary.AppendLine($"Members with Current Borrows: {report.Count(r => r.CurrentlyBorrowed > 0)}");
            summary.AppendLine($"Members with Overdue Books: {report.Count(r => r.OverdueBooks > 0)}");
            if (report.Any())
            {
                summary.AppendLine($"Most Active Member: {report.First().FullName} ({report.First().TotalBorrowed} books)");
            }
            txtSummary.Text = summary.ToString();
        }

        private void GenerateBooksByCategoryReport()
        {
            var books = bookRepository.GetAllBooks();

            var report = books
                .GroupBy(b => string.IsNullOrEmpty(b.Category) ? "Uncategorized" : b.Category)
                .Select(g => new
                {
                    Category = g.Key,
                    TotalBooks = g.Count(),
                    TotalCopies = g.Sum(b => b.TotalCopies),
                    AvailableCopies = g.Sum(b => b.AvailableCopies),
                    IssuedCopies = g.Sum(b => b.TotalCopies - b.AvailableCopies),
                    UtilizationRate = g.Sum(b => b.TotalCopies) > 0 
                        ? $"{((g.Sum(b => b.TotalCopies - b.AvailableCopies) * 100.0) / g.Sum(b => b.TotalCopies)):F1}%" 
                        : "0%"
                })
                .OrderByDescending(x => x.TotalBooks)
                .ToList();

            dgvReport.DataSource = report;

            var summary = new StringBuilder();
            summary.AppendLine($"Total Categories: {report.Count}");
            summary.AppendLine($"Total Books: {report.Sum(r => r.TotalBooks)}");
            summary.AppendLine($"Total Copies: {report.Sum(r => r.TotalCopies)}");
            if (report.Any())
            {
                summary.AppendLine($"Largest Category: {report.First().Category} ({report.First().TotalBooks} books)");
            }
            txtSummary.Text = summary.ToString();
        }

        private void GenerateMonthlyStatisticsReport()
        {
            var issues = issueRepository.GetAllIssues();
            var currentYear = DateTime.Now.Year;

            var report = Enumerable.Range(1, 12)
                .Select(month => new
                {
                    Month = new DateTime(currentYear, month, 1).ToString("MMMM"),
                    BooksIssued = issues.Count(i => i.IssueDate.Month == month && i.IssueDate.Year == currentYear),
                    BooksReturned = issues.Count(i => i.ReturnDate.HasValue && i.ReturnDate.Value.Month == month && i.ReturnDate.Value.Year == currentYear),
                    OverdueBooks = issues.Count(i => i.Status == "Overdue" && i.IssueDate.Month == month && i.IssueDate.Year == currentYear),
                    TotalFines = issues.Where(i => i.ReturnDate.HasValue && i.ReturnDate.Value.Month == month && i.ReturnDate.Value.Year == currentYear).Sum(i => i.FineAmount ?? 0)
                })
                .ToList();

            dgvReport.DataSource = report;

            var currentMonth = DateTime.Now.Month;
            var monthlyIssues = issues.Where(i => i.IssueDate.Month == currentMonth && i.IssueDate.Year == currentYear).ToList();
            var monthlyReturns = issues.Where(i => i.ReturnDate.HasValue && i.ReturnDate.Value.Month == currentMonth && i.ReturnDate.Value.Year == currentYear).ToList();

            var summary = new StringBuilder();
            summary.AppendLine($"Year: {currentYear}");
            summary.AppendLine($"Current Month: {DateTime.Now:MMMM}");
            summary.AppendLine($"Books Issued This Month: {monthlyIssues.Count}");
            summary.AppendLine($"Books Returned This Month: {monthlyReturns.Count}");
            summary.AppendLine($"Total Fines Collected: ${monthlyReturns.Sum(i => i.FineAmount ?? 0):F2}");
            txtSummary.Text = summary.ToString();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (dgvReport.Rows.Count == 0)
            {
                MessageBox.Show("No data to export. Please generate a report first.", "No Data",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SaveFileDialog saveDialog = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv|Text files (*.txt)|*.txt",
                DefaultExt = "csv",
                FileName = $"Report_{DateTime.Now:yyyyMMdd_HHmmss}"
            };

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    ExportToCSV(saveDialog.FileName);
                    MessageBox.Show($"Report exported successfully to:\n{saveDialog.FileName}", "Export Successful",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error exporting report: {ex.Message}", "Export Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ExportToCSV(string filePath)
        {
            var csv = new StringBuilder();

            var headers = string.Join(",", dgvReport.Columns.Cast<DataGridViewColumn>().Select(c => c.HeaderText));
            csv.AppendLine(headers);

            foreach (DataGridViewRow row in dgvReport.Rows)
            {
                var cells = row.Cells.Cast<DataGridViewCell>().Select(c => $"\"{c.Value?.ToString() ?? ""}\"");
                csv.AppendLine(string.Join(",", cells));
            }

            File.WriteAllText(filePath, csv.ToString());
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Print functionality will be implemented with a print dialog.", "Print",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelTop = new System.Windows.Forms.Panel();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.cmbReportType = new System.Windows.Forms.ComboBox();
            this.lblReportType = new System.Windows.Forms.Label();
            this.splitContainer = new System.Windows.Forms.SplitContainer();
            this.dgvReport = new System.Windows.Forms.DataGridView();
            this.panelSummary = new System.Windows.Forms.Panel();
            this.txtSummary = new System.Windows.Forms.TextBox();
            this.lblSummary = new System.Windows.Forms.Label();
            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).BeginInit();
            this.splitContainer.Panel1.SuspendLayout();
            this.splitContainer.Panel2.SuspendLayout();
            this.splitContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
            this.panelSummary.SuspendLayout();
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
            this.lblTitle.Text = "Reports & Analytics";
            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.btnPrint);
            this.panelTop.Controls.Add(this.btnExport);
            this.panelTop.Controls.Add(this.btnGenerate);
            this.panelTop.Controls.Add(this.cmbReportType);
            this.panelTop.Controls.Add(this.lblReportType);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 60);
            this.panelTop.Name = "panelTop";
            this.panelTop.Padding = new System.Windows.Forms.Padding(10);
            this.panelTop.Size = new System.Drawing.Size(940, 60);
            this.panelTop.TabIndex = 1;
            // 
            // btnPrint
            // 
            this.btnPrint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrint.ForeColor = System.Drawing.Color.White;
            this.btnPrint.Location = new System.Drawing.Point(840, 15);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(80, 30);
            this.btnPrint.TabIndex = 4;
            this.btnPrint.Text = "??? Print";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnExport
            // 
            this.btnExport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExport.ForeColor = System.Drawing.Color.White;
            this.btnExport.Location = new System.Drawing.Point(745, 15);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(85, 30);
            this.btnExport.TabIndex = 3;
            this.btnExport.Text = "?? Export";
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // btnGenerate
            // 
            this.btnGenerate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnGenerate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerate.ForeColor = System.Drawing.Color.White;
            this.btnGenerate.Location = new System.Drawing.Point(630, 15);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(105, 30);
            this.btnGenerate.TabIndex = 2;
            this.btnGenerate.Text = "?? Generate";
            this.btnGenerate.UseVisualStyleBackColor = false;
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);
            // 
            // cmbReportType
            // 
            this.cmbReportType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReportType.Font = new Font("Segoe UI", 10F);
            this.cmbReportType.FormattingEnabled = true;
            this.cmbReportType.Location = new System.Drawing.Point(100, 17);
            this.cmbReportType.Name = "cmbReportType";
            this.cmbReportType.Size = new System.Drawing.Size(250, 25);
            this.cmbReportType.TabIndex = 1;
            // 
            // lblReportType
            // 
            this.lblReportType.AutoSize = true;
            this.lblReportType.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblReportType.Location = new System.Drawing.Point(10, 20);
            this.lblReportType.Name = "lblReportType";
            this.lblReportType.Size = new System.Drawing.Size(84, 19);
            this.lblReportType.TabIndex = 0;
            this.lblReportType.Text = "Report Type:";
            // 
            // splitContainer
            // 
            this.splitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer.Location = new System.Drawing.Point(0, 120);
            this.splitContainer.Name = "splitContainer";
            this.splitContainer.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer.Panel1
            // 
            this.splitContainer.Panel1.Controls.Add(this.dgvReport);
            // 
            // splitContainer.Panel2
            // 
            this.splitContainer.Panel2.Controls.Add(this.panelSummary);
            this.splitContainer.Size = new System.Drawing.Size(940, 470);
            this.splitContainer.SplitterDistance = 320;
            this.splitContainer.TabIndex = 2;
            // 
            // dgvReport
            // 
            this.dgvReport.AllowUserToAddRows = false;
            this.dgvReport.AllowUserToDeleteRows = false;
            this.dgvReport.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReport.BackgroundColor = System.Drawing.Color.White;
            this.dgvReport.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvReport.Location = new System.Drawing.Point(0, 0);
            this.dgvReport.Name = "dgvReport";
            this.dgvReport.ReadOnly = true;
            this.dgvReport.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReport.Size = new System.Drawing.Size(940, 320);
            this.dgvReport.TabIndex = 0;
            // 
            // panelSummary
            // 
            this.panelSummary.BackColor = System.Drawing.Color.White;
            this.panelSummary.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelSummary.Controls.Add(this.txtSummary);
            this.panelSummary.Controls.Add(this.lblSummary);
            this.panelSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelSummary.Location = new System.Drawing.Point(0, 0);
            this.panelSummary.Name = "panelSummary";
            this.panelSummary.Padding = new System.Windows.Forms.Padding(10);
            this.panelSummary.Size = new System.Drawing.Size(940, 146);
            this.panelSummary.TabIndex = 0;
            // 
            // txtSummary
            // 
            this.txtSummary.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtSummary.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSummary.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSummary.Location = new System.Drawing.Point(10, 35);
            this.txtSummary.Multiline = true;
            this.txtSummary.Name = "txtSummary";
            this.txtSummary.ReadOnly = true;
            this.txtSummary.Size = new System.Drawing.Size(918, 99);
            this.txtSummary.TabIndex = 1;
            // 
            // lblSummary
            // 
            this.lblSummary.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSummary.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblSummary.Location = new System.Drawing.Point(10, 10);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Size = new System.Drawing.Size(918, 25);
            this.lblSummary.TabIndex = 0;
            this.lblSummary.Text = "Summary";
            // 
            // ReportsControl
            // 
            this.Controls.Add(this.splitContainer);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.lblTitle);
            this.Name = "ReportsControl";
            this.Size = new System.Drawing.Size(940, 590);
            this.Load += new System.EventHandler(this.ReportsControl_Load);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.splitContainer.Panel1.ResumeLayout(false);
            this.splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).EndInit();
            this.splitContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();
            this.panelSummary.ResumeLayout(false);
            this.panelSummary.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.ComboBox cmbReportType;
        private System.Windows.Forms.Label lblReportType;
        private System.Windows.Forms.SplitContainer splitContainer;
        private System.Windows.Forms.DataGridView dgvReport;
        private System.Windows.Forms.Panel panelSummary;
        private System.Windows.Forms.TextBox txtSummary;
        private System.Windows.Forms.Label lblSummary;
    }
}

