namespace MuniServicesApp
{
    partial class ViewReportsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.dgvReports = new System.Windows.Forms.DataGridView();
            this.lblTitle = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.cmbFilterCategory = new System.Windows.Forms.ComboBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.lblFilter = new System.Windows.Forms.Label();
            this.btnClearFilter = new System.Windows.Forms.Button();
            this.btnViewDetails = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnBackToMenu = new System.Windows.Forms.Button();
            this.panelDashboard = new System.Windows.Forms.Panel();
            this.lblDashboardTitle = new System.Windows.Forms.Label();
            this.lblTotalIssues = new System.Windows.Forms.Label();
            this.lblCategoryBreakdown = new System.Windows.Forms.Label();
            this.lstCategoryStats = new System.Windows.Forms.ListBox();
            this.lblRecentReports = new System.Windows.Forms.Label();
            this.lstRecentReports = new System.Windows.Forms.ListBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReports)).BeginInit();
            this.panelDashboard.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvReports
            // 
            this.dgvReports.AllowUserToAddRows = false;
            this.dgvReports.AllowUserToDeleteRows = false;
            this.dgvReports.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReports.BackgroundColor = System.Drawing.Color.White;
            this.dgvReports.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReports.Location = new System.Drawing.Point(16, 150);
            this.dgvReports.Margin = new System.Windows.Forms.Padding(4);
            this.dgvReports.MultiSelect = false;
            this.dgvReports.Name = "dgvReports";
            this.dgvReports.ReadOnly = true;
            this.dgvReports.RowHeadersWidth = 51;
            this.dgvReports.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReports.Size = new System.Drawing.Size(760, 400);
            this.dgvReports.TabIndex = 0;
            this.dgvReports.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvReports_CellDoubleClick);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(27, 94, 32);
            this.lblTitle.Location = new System.Drawing.Point(16, 15);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(180, 32);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "View Reports";
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSearch.Location = new System.Drawing.Point(100, 70);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(4);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(200, 25);
            this.txtSearch.TabIndex = 2;
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(310, 68);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(4);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(100, 30);
            this.btnSearch.TabIndex = 3;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // cmbFilterCategory
            // 
            this.cmbFilterCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterCategory.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbFilterCategory.FormattingEnabled = true;
            this.cmbFilterCategory.Items.AddRange(new object[] {
            "All Categories",
            "Potholes & Road Issues",
            "Water Problems",
            "Electricity Issues",
            "Garbage Collection",
            "Street Lights",
            "Parks & Recreation",
            "Noise Complaints",
            "Other"});
            this.cmbFilterCategory.Location = new System.Drawing.Point(100, 110);
            this.cmbFilterCategory.Margin = new System.Windows.Forms.Padding(4);
            this.cmbFilterCategory.Name = "cmbFilterCategory";
            this.cmbFilterCategory.Size = new System.Drawing.Size(200, 25);
            this.cmbFilterCategory.TabIndex = 4;
            this.cmbFilterCategory.SelectedIndexChanged += new System.EventHandler(this.cmbFilterCategory_SelectedIndexChanged);
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSearch.ForeColor = System.Drawing.Color.FromArgb(56, 142, 60);
            this.lblSearch.Location = new System.Drawing.Point(16, 73);
            this.lblSearch.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(60, 15);
            this.lblSearch.TabIndex = 5;
            this.lblSearch.Text = "Location:";
            // 
            // lblFilter
            // 
            this.lblFilter.AutoSize = true;
            this.lblFilter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFilter.ForeColor = System.Drawing.Color.FromArgb(56, 142, 60);
            this.lblFilter.Location = new System.Drawing.Point(16, 113);
            this.lblFilter.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFilter.Name = "lblFilter";
            this.lblFilter.Size = new System.Drawing.Size(60, 15);
            this.lblFilter.TabIndex = 6;
            this.lblFilter.Text = "Category:";
            // 
            // btnClearFilter
            // 
            this.btnClearFilter.BackColor = System.Drawing.Color.FromArgb(102, 187, 106);
            this.btnClearFilter.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClearFilter.ForeColor = System.Drawing.Color.White;
            this.btnClearFilter.Location = new System.Drawing.Point(420, 68);
            this.btnClearFilter.Margin = new System.Windows.Forms.Padding(4);
            this.btnClearFilter.Name = "btnClearFilter";
            this.btnClearFilter.Size = new System.Drawing.Size(100, 30);
            this.btnClearFilter.TabIndex = 7;
            this.btnClearFilter.Text = "Clear";
            this.btnClearFilter.UseVisualStyleBackColor = false;
            this.btnClearFilter.Click += new System.EventHandler(this.btnClearFilter_Click);
            // 
            // btnViewDetails
            // 
            this.btnViewDetails.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.btnViewDetails.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnViewDetails.ForeColor = System.Drawing.Color.White;
            this.btnViewDetails.Location = new System.Drawing.Point(16, 560);
            this.btnViewDetails.Margin = new System.Windows.Forms.Padding(4);
            this.btnViewDetails.Name = "btnViewDetails";
            this.btnViewDetails.Size = new System.Drawing.Size(150, 40);
            this.btnViewDetails.TabIndex = 8;
            this.btnViewDetails.Text = "View Details";
            this.btnViewDetails.UseVisualStyleBackColor = false;
            this.btnViewDetails.Click += new System.EventHandler(this.btnViewDetails_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(67, 160, 71);
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(175, 560);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(4);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(150, 40);
            this.btnRefresh.TabIndex = 9;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnBackToMenu
            // 
            this.btnBackToMenu.BackColor = System.Drawing.Color.FromArgb(129, 199, 132);
            this.btnBackToMenu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnBackToMenu.ForeColor = System.Drawing.Color.White;
            this.btnBackToMenu.Location = new System.Drawing.Point(626, 560);
            this.btnBackToMenu.Margin = new System.Windows.Forms.Padding(4);
            this.btnBackToMenu.Name = "btnBackToMenu";
            this.btnBackToMenu.Size = new System.Drawing.Size(150, 40);
            this.btnBackToMenu.TabIndex = 10;
            this.btnBackToMenu.Text = "Back to Menu";
            this.btnBackToMenu.UseVisualStyleBackColor = false;
            this.btnBackToMenu.Click += new System.EventHandler(this.btnBackToMenu_Click);
            // 
            // panelDashboard
            // 
            this.panelDashboard.BackColor = System.Drawing.Color.White;
            this.panelDashboard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelDashboard.Controls.Add(this.lstRecentReports);
            this.panelDashboard.Controls.Add(this.lblRecentReports);
            this.panelDashboard.Controls.Add(this.lstCategoryStats);
            this.panelDashboard.Controls.Add(this.lblCategoryBreakdown);
            this.panelDashboard.Controls.Add(this.lblTotalIssues);
            this.panelDashboard.Controls.Add(this.lblDashboardTitle);
            this.panelDashboard.Location = new System.Drawing.Point(785, 15);
            this.panelDashboard.Margin = new System.Windows.Forms.Padding(4);
            this.panelDashboard.Name = "panelDashboard";
            this.panelDashboard.Size = new System.Drawing.Size(300, 585);
            this.panelDashboard.TabIndex = 11;
            // 
            // lblDashboardTitle
            // 
            this.lblDashboardTitle.AutoSize = true;
            this.lblDashboardTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblDashboardTitle.ForeColor = System.Drawing.Color.FromArgb(27, 94, 32);
            this.lblDashboardTitle.Location = new System.Drawing.Point(15, 15);
            this.lblDashboardTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDashboardTitle.Name = "lblDashboardTitle";
            this.lblDashboardTitle.Size = new System.Drawing.Size(100, 21);
            this.lblDashboardTitle.TabIndex = 0;
            this.lblDashboardTitle.Text = "Dashboard";
            // 
            // lblTotalIssues
            // 
            this.lblTotalIssues.AutoSize = true;
            this.lblTotalIssues.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTotalIssues.ForeColor = System.Drawing.Color.FromArgb(27, 94, 32);
            this.lblTotalIssues.Location = new System.Drawing.Point(15, 55);
            this.lblTotalIssues.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalIssues.Name = "lblTotalIssues";
            this.lblTotalIssues.Size = new System.Drawing.Size(120, 20);
            this.lblTotalIssues.TabIndex = 1;
            this.lblTotalIssues.Text = "Total Issues: 0";
            // 
            // lblCategoryBreakdown
            // 
            this.lblCategoryBreakdown.AutoSize = true;
            this.lblCategoryBreakdown.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCategoryBreakdown.ForeColor = System.Drawing.Color.FromArgb(56, 142, 60);
            this.lblCategoryBreakdown.Location = new System.Drawing.Point(15, 95);
            this.lblCategoryBreakdown.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCategoryBreakdown.Name = "lblCategoryBreakdown";
            this.lblCategoryBreakdown.Size = new System.Drawing.Size(160, 19);
            this.lblCategoryBreakdown.TabIndex = 2;
            this.lblCategoryBreakdown.Text = "Category Breakdown:";
            // 
            // lstCategoryStats
            // 
            this.lstCategoryStats.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lstCategoryStats.FormattingEnabled = true;
            this.lstCategoryStats.ItemHeight = 18;
            this.lstCategoryStats.Location = new System.Drawing.Point(20, 125);
            this.lstCategoryStats.Margin = new System.Windows.Forms.Padding(4);
            this.lstCategoryStats.Name = "lstCategoryStats";
            this.lstCategoryStats.Size = new System.Drawing.Size(260, 166);
            this.lstCategoryStats.TabIndex = 3;
            // 
            // lblRecentReports
            // 
            this.lblRecentReports.AutoSize = true;
            this.lblRecentReports.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblRecentReports.ForeColor = System.Drawing.Color.FromArgb(56, 142, 60);
            this.lblRecentReports.Location = new System.Drawing.Point(15, 310);
            this.lblRecentReports.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRecentReports.Name = "lblRecentReports";
            this.lblRecentReports.Size = new System.Drawing.Size(120, 19);
            this.lblRecentReports.TabIndex = 4;
            this.lblRecentReports.Text = "Recent Reports:";
            // 
            // lstRecentReports
            // 
            this.lstRecentReports.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lstRecentReports.FormattingEnabled = true;
            this.lstRecentReports.ItemHeight = 16;
            this.lstRecentReports.Location = new System.Drawing.Point(20, 340);
            this.lstRecentReports.Margin = new System.Windows.Forms.Padding(4);
            this.lstRecentReports.Name = "lstRecentReports";
            this.lstRecentReports.Size = new System.Drawing.Size(260, 212);
            this.lstRecentReports.TabIndex = 5;
            // 
            // ViewReportsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(232, 245, 233);
            this.ClientSize = new System.Drawing.Size(1100, 615);
            this.Controls.Add(this.panelDashboard);
            this.Controls.Add(this.btnBackToMenu);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnViewDetails);
            this.Controls.Add(this.btnClearFilter);
            this.Controls.Add(this.lblFilter);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.cmbFilterCategory);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.dgvReports);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "ViewReportsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "View Reports - Municipal Services";
            ((System.ComponentModel.ISupportInitialize)(this.dgvReports)).EndInit();
            this.panelDashboard.ResumeLayout(false);
            this.panelDashboard.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvReports;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.ComboBox cmbFilterCategory;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.Label lblFilter;
        private System.Windows.Forms.Button btnClearFilter;
        private System.Windows.Forms.Button btnViewDetails;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnBackToMenu;
        private System.Windows.Forms.Panel panelDashboard;
        private System.Windows.Forms.Label lblDashboardTitle;
        private System.Windows.Forms.Label lblTotalIssues;
        private System.Windows.Forms.Label lblCategoryBreakdown;
        private System.Windows.Forms.ListBox lstCategoryStats;
        private System.Windows.Forms.Label lblRecentReports;
        private System.Windows.Forms.ListBox lstRecentReports;
    }
}
