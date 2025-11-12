namespace MuniServicesApp
{
    partial class ServiceRequestStatusForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.ComboBox cmbFilterCategory;
        private System.Windows.Forms.Button btnFilterByPriority;
        private System.Windows.Forms.Button btnClearFilters;
        private System.Windows.Forms.ListView lstRequests;
        private System.Windows.Forms.Label lblRequestCount;
        private System.Windows.Forms.Label lblTotalRequests;
        private System.Windows.Forms.ListBox lstCategoryStats;
        private System.Windows.Forms.ListBox lstStatusStats;
        private System.Windows.Forms.TextBox txtTreeVisualization;
        private System.Windows.Forms.Label lblDetailTitle;
        private System.Windows.Forms.Label lblDetailId;
        private System.Windows.Forms.Label lblDetailCategory;
        private System.Windows.Forms.Label lblDetailStatus;
        private System.Windows.Forms.Label lblDetailPriority;
        private System.Windows.Forms.Label lblDetailDate;
        private System.Windows.Forms.Label lblDetailDepartment;
        private System.Windows.Forms.Label lblDetailCost;
        private System.Windows.Forms.Label lblDetailDays;
        private System.Windows.Forms.TextBox txtDetailDescription;
        private System.Windows.Forms.ListBox lstDependencies;
        private System.Windows.Forms.Button btnViewDependencies;
        private System.Windows.Forms.Button btnOptimalRoute;
        private System.Windows.Forms.Button btnMST;
        private System.Windows.Forms.Button btnBackToMenu;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.cmbFilterCategory = new System.Windows.Forms.ComboBox();
            this.btnFilterByPriority = new System.Windows.Forms.Button();
            this.btnClearFilters = new System.Windows.Forms.Button();
            this.lstRequests = new System.Windows.Forms.ListView();
            this.lblRequestCount = new System.Windows.Forms.Label();
            this.lblTotalRequests = new System.Windows.Forms.Label();
            this.lstCategoryStats = new System.Windows.Forms.ListBox();
            this.lstStatusStats = new System.Windows.Forms.ListBox();
            this.txtTreeVisualization = new System.Windows.Forms.TextBox();
            this.lblDetailTitle = new System.Windows.Forms.Label();
            this.lblDetailId = new System.Windows.Forms.Label();
            this.lblDetailCategory = new System.Windows.Forms.Label();
            this.lblDetailStatus = new System.Windows.Forms.Label();
            this.lblDetailPriority = new System.Windows.Forms.Label();
            this.lblDetailDate = new System.Windows.Forms.Label();
            this.lblDetailDepartment = new System.Windows.Forms.Label();
            this.lblDetailCost = new System.Windows.Forms.Label();
            this.lblDetailDays = new System.Windows.Forms.Label();
            this.txtDetailDescription = new System.Windows.Forms.TextBox();
            this.lstDependencies = new System.Windows.Forms.ListBox();
            this.btnViewDependencies = new System.Windows.Forms.Button();
            this.btnOptimalRoute = new System.Windows.Forms.Button();
            this.btnMST = new System.Windows.Forms.Button();
            this.btnBackToMenu = new System.Windows.Forms.Button();
            this.SuspendLayout();
            
            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(27, 94, 32);
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(300, 32);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Service Request Status";
            
            // txtSearch
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSearch.Location = new System.Drawing.Point(25, 70);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(250, 25);
            this.txtSearch.TabIndex = 1;
            
            // btnSearch
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(285, 68);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(100, 30);
            this.btnSearch.TabIndex = 2;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            
            // cmbFilterCategory
            this.cmbFilterCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterCategory.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbFilterCategory.FormattingEnabled = true;
            this.cmbFilterCategory.Location = new System.Drawing.Point(400, 70);
            this.cmbFilterCategory.Name = "cmbFilterCategory";
            this.cmbFilterCategory.Size = new System.Drawing.Size(200, 25);
            this.cmbFilterCategory.TabIndex = 3;
            this.cmbFilterCategory.SelectedIndexChanged += new System.EventHandler(this.cmbFilterCategory_SelectedIndexChanged);
            
            // btnFilterByPriority
            this.btnFilterByPriority.BackColor = System.Drawing.Color.FromArgb(67, 160, 71);
            this.btnFilterByPriority.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnFilterByPriority.ForeColor = System.Drawing.Color.White;
            this.btnFilterByPriority.Location = new System.Drawing.Point(615, 68);
            this.btnFilterByPriority.Name = "btnFilterByPriority";
            this.btnFilterByPriority.Size = new System.Drawing.Size(120, 30);
            this.btnFilterByPriority.TabIndex = 4;
            this.btnFilterByPriority.Text = "By Priority";
            this.btnFilterByPriority.UseVisualStyleBackColor = false;
            this.btnFilterByPriority.Click += new System.EventHandler(this.btnFilterByPriority_Click);
            
            // btnClearFilters
            this.btnClearFilters.BackColor = System.Drawing.Color.FromArgb(102, 187, 106);
            this.btnClearFilters.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClearFilters.ForeColor = System.Drawing.Color.White;
            this.btnClearFilters.Location = new System.Drawing.Point(750, 68);
            this.btnClearFilters.Name = "btnClearFilters";
            this.btnClearFilters.Size = new System.Drawing.Size(100, 30);
            this.btnClearFilters.TabIndex = 5;
            this.btnClearFilters.Text = "Clear";
            this.btnClearFilters.UseVisualStyleBackColor = false;
            this.btnClearFilters.Click += new System.EventHandler(this.btnClearFilters_Click);
            
            // lstRequests
            this.lstRequests.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lstRequests.FullRowSelect = true;
            this.lstRequests.GridLines = true;
            this.lstRequests.HideSelection = false;
            this.lstRequests.Location = new System.Drawing.Point(25, 120);
            this.lstRequests.Name = "lstRequests";
            this.lstRequests.Size = new System.Drawing.Size(825, 300);
            this.lstRequests.TabIndex = 6;
            this.lstRequests.UseCompatibleStateImageBehavior = false;
            this.lstRequests.View = System.Windows.Forms.View.Details;
            this.lstRequests.Columns.Add("ID", 50);
            this.lstRequests.Columns.Add("Title", 250);
            this.lstRequests.Columns.Add("Category", 150);
            this.lstRequests.Columns.Add("Status", 120);
            this.lstRequests.Columns.Add("Priority", 80);
            this.lstRequests.Columns.Add("Date", 120);
            this.lstRequests.SelectedIndexChanged += new System.EventHandler(this.lstRequests_SelectedIndexChanged);
            this.lstRequests.DoubleClick += new System.EventHandler(this.lstRequests_DoubleClick);
            
            // lblRequestCount
            this.lblRequestCount.AutoSize = true;
            this.lblRequestCount.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblRequestCount.ForeColor = System.Drawing.Color.FromArgb(56, 142, 60);
            this.lblRequestCount.Location = new System.Drawing.Point(25, 430);
            this.lblRequestCount.Name = "lblRequestCount";
            this.lblRequestCount.Size = new System.Drawing.Size(150, 19);
            this.lblRequestCount.TabIndex = 7;
            this.lblRequestCount.Text = "Showing 0 request(s)";
            
            // lblTotalRequests
            this.lblTotalRequests.AutoSize = true;
            this.lblTotalRequests.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTotalRequests.ForeColor = System.Drawing.Color.FromArgb(27, 94, 32);
            this.lblTotalRequests.Location = new System.Drawing.Point(25, 470);
            this.lblTotalRequests.Name = "lblTotalRequests";
            this.lblTotalRequests.Size = new System.Drawing.Size(130, 20);
            this.lblTotalRequests.TabIndex = 8;
            this.lblTotalRequests.Text = "Total Requests: 0";
            
            // lstCategoryStats
            this.lstCategoryStats.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lstCategoryStats.FormattingEnabled = true;
            this.lstCategoryStats.ItemHeight = 15;
            this.lstCategoryStats.Location = new System.Drawing.Point(25, 510);
            this.lstCategoryStats.Name = "lstCategoryStats";
            this.lstCategoryStats.Size = new System.Drawing.Size(200, 139);
            this.lstCategoryStats.TabIndex = 9;
            
            // lstStatusStats
            this.lstStatusStats.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lstStatusStats.FormattingEnabled = true;
            this.lstStatusStats.ItemHeight = 15;
            this.lstStatusStats.Location = new System.Drawing.Point(240, 510);
            this.lstStatusStats.Name = "lstStatusStats";
            this.lstStatusStats.Size = new System.Drawing.Size(200, 139);
            this.lstStatusStats.TabIndex = 10;
            
            // txtTreeVisualization
            this.txtTreeVisualization.BackColor = System.Drawing.Color.FromArgb(232, 245, 233);
            this.txtTreeVisualization.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtTreeVisualization.Location = new System.Drawing.Point(460, 470);
            this.txtTreeVisualization.Multiline = true;
            this.txtTreeVisualization.Name = "txtTreeVisualization";
            this.txtTreeVisualization.ReadOnly = true;
            this.txtTreeVisualization.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtTreeVisualization.Size = new System.Drawing.Size(390, 180);
            this.txtTreeVisualization.TabIndex = 11;
            this.txtTreeVisualization.Visible = false;
            
            // lblDetailTitle
            this.lblDetailTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblDetailTitle.ForeColor = System.Drawing.Color.FromArgb(27, 94, 32);
            this.lblDetailTitle.Location = new System.Drawing.Point(875, 70);
            this.lblDetailTitle.Name = "lblDetailTitle";
            this.lblDetailTitle.Size = new System.Drawing.Size(370, 25);
            this.lblDetailTitle.TabIndex = 12;
            this.lblDetailTitle.Text = "Select a request";
            
            // lblDetailId
            this.lblDetailId.AutoSize = true;
            this.lblDetailId.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDetailId.ForeColor = System.Drawing.Color.FromArgb(56, 142, 60);
            this.lblDetailId.Location = new System.Drawing.Point(875, 105);
            this.lblDetailId.Name = "lblDetailId";
            this.lblDetailId.Size = new System.Drawing.Size(80, 15);
            this.lblDetailId.TabIndex = 13;
            this.lblDetailId.Text = "Request ID: -";
            
            // lblDetailCategory
            this.lblDetailCategory.AutoSize = true;
            this.lblDetailCategory.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDetailCategory.ForeColor = System.Drawing.Color.FromArgb(56, 142, 60);
            this.lblDetailCategory.Location = new System.Drawing.Point(875, 130);
            this.lblDetailCategory.Name = "lblDetailCategory";
            this.lblDetailCategory.Size = new System.Drawing.Size(70, 15);
            this.lblDetailCategory.TabIndex = 14;
            this.lblDetailCategory.Text = "Category: -";
            
            // lblDetailStatus
            this.lblDetailStatus.AutoSize = true;
            this.lblDetailStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDetailStatus.ForeColor = System.Drawing.Color.FromArgb(56, 142, 60);
            this.lblDetailStatus.Location = new System.Drawing.Point(875, 155);
            this.lblDetailStatus.Name = "lblDetailStatus";
            this.lblDetailStatus.Size = new System.Drawing.Size(55, 15);
            this.lblDetailStatus.TabIndex = 15;
            this.lblDetailStatus.Text = "Status: -";
            
            // lblDetailPriority
            this.lblDetailPriority.AutoSize = true;
            this.lblDetailPriority.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDetailPriority.ForeColor = System.Drawing.Color.FromArgb(56, 142, 60);
            this.lblDetailPriority.Location = new System.Drawing.Point(875, 180);
            this.lblDetailPriority.Name = "lblDetailPriority";
            this.lblDetailPriority.Size = new System.Drawing.Size(60, 15);
            this.lblDetailPriority.TabIndex = 16;
            this.lblDetailPriority.Text = "Priority: -";
            
            // lblDetailDate
            this.lblDetailDate.AutoSize = true;
            this.lblDetailDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDetailDate.ForeColor = System.Drawing.Color.FromArgb(56, 142, 60);
            this.lblDetailDate.Location = new System.Drawing.Point(875, 205);
            this.lblDetailDate.Name = "lblDetailDate";
            this.lblDetailDate.Size = new System.Drawing.Size(80, 15);
            this.lblDetailDate.TabIndex = 17;
            this.lblDetailDate.Text = "Requested: -";
            
            // lblDetailDepartment
            this.lblDetailDepartment.AutoSize = true;
            this.lblDetailDepartment.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDetailDepartment.ForeColor = System.Drawing.Color.FromArgb(56, 142, 60);
            this.lblDetailDepartment.Location = new System.Drawing.Point(875, 230);
            this.lblDetailDepartment.Name = "lblDetailDepartment";
            this.lblDetailDepartment.Size = new System.Drawing.Size(90, 15);
            this.lblDetailDepartment.TabIndex = 18;
            this.lblDetailDepartment.Text = "Department: -";
            
            // lblDetailCost
            this.lblDetailCost.AutoSize = true;
            this.lblDetailCost.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDetailCost.ForeColor = System.Drawing.Color.FromArgb(56, 142, 60);
            this.lblDetailCost.Location = new System.Drawing.Point(875, 255);
            this.lblDetailCost.Name = "lblDetailCost";
            this.lblDetailCost.Size = new System.Drawing.Size(70, 15);
            this.lblDetailCost.TabIndex = 19;
            this.lblDetailCost.Text = "Est. Cost: -";
            
            // lblDetailDays
            this.lblDetailDays.AutoSize = true;
            this.lblDetailDays.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDetailDays.ForeColor = System.Drawing.Color.FromArgb(56, 142, 60);
            this.lblDetailDays.Location = new System.Drawing.Point(875, 280);
            this.lblDetailDays.Name = "lblDetailDays";
            this.lblDetailDays.Size = new System.Drawing.Size(70, 15);
            this.lblDetailDays.TabIndex = 20;
            this.lblDetailDays.Text = "Est. Days: -";
            
            // txtDetailDescription
            this.txtDetailDescription.BackColor = System.Drawing.Color.White;
            this.txtDetailDescription.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtDetailDescription.Location = new System.Drawing.Point(875, 310);
            this.txtDetailDescription.Multiline = true;
            this.txtDetailDescription.Name = "txtDetailDescription";
            this.txtDetailDescription.ReadOnly = true;
            this.txtDetailDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDetailDescription.Size = new System.Drawing.Size(370, 100);
            this.txtDetailDescription.TabIndex = 21;
            
            // lstDependencies
            this.lstDependencies.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lstDependencies.FormattingEnabled = true;
            this.lstDependencies.ItemHeight = 15;
            this.lstDependencies.Location = new System.Drawing.Point(875, 430);
            this.lstDependencies.Name = "lstDependencies";
            this.lstDependencies.Size = new System.Drawing.Size(370, 94);
            this.lstDependencies.TabIndex = 22;
            
            // btnViewDependencies
            this.btnViewDependencies.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.btnViewDependencies.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnViewDependencies.ForeColor = System.Drawing.Color.White;
            this.btnViewDependencies.Location = new System.Drawing.Point(875, 540);
            this.btnViewDependencies.Name = "btnViewDependencies";
            this.btnViewDependencies.Size = new System.Drawing.Size(115, 35);
            this.btnViewDependencies.TabIndex = 23;
            this.btnViewDependencies.Text = "Dependencies";
            this.btnViewDependencies.UseVisualStyleBackColor = false;
            this.btnViewDependencies.Click += new System.EventHandler(this.btnViewDependencies_Click);
            
            // btnOptimalRoute
            this.btnOptimalRoute.BackColor = System.Drawing.Color.FromArgb(67, 160, 71);
            this.btnOptimalRoute.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnOptimalRoute.ForeColor = System.Drawing.Color.White;
            this.btnOptimalRoute.Location = new System.Drawing.Point(1000, 540);
            this.btnOptimalRoute.Name = "btnOptimalRoute";
            this.btnOptimalRoute.Size = new System.Drawing.Size(115, 35);
            this.btnOptimalRoute.TabIndex = 24;
            this.btnOptimalRoute.Text = "Optimal Route";
            this.btnOptimalRoute.UseVisualStyleBackColor = false;
            this.btnOptimalRoute.Click += new System.EventHandler(this.btnOptimalRoute_Click);
            
            // btnMST
            this.btnMST.BackColor = System.Drawing.Color.FromArgb(102, 187, 106);
            this.btnMST.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnMST.ForeColor = System.Drawing.Color.White;
            this.btnMST.Location = new System.Drawing.Point(1130, 540);
            this.btnMST.Name = "btnMST";
            this.btnMST.Size = new System.Drawing.Size(115, 35);
            this.btnMST.TabIndex = 25;
            this.btnMST.Text = "MST Network";
            this.btnMST.UseVisualStyleBackColor = false;
            this.btnMST.Click += new System.EventHandler(this.btnMST_Click);
            
            // btnBackToMenu
            this.btnBackToMenu.BackColor = System.Drawing.Color.FromArgb(129, 199, 132);
            this.btnBackToMenu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnBackToMenu.ForeColor = System.Drawing.Color.White;
            this.btnBackToMenu.Location = new System.Drawing.Point(875, 600);
            this.btnBackToMenu.Name = "btnBackToMenu";
            this.btnBackToMenu.Size = new System.Drawing.Size(370, 40);
            this.btnBackToMenu.TabIndex = 26;
            this.btnBackToMenu.Text = "Back to Main Menu";
            this.btnBackToMenu.UseVisualStyleBackColor = false;
            this.btnBackToMenu.Click += new System.EventHandler(this.btnBackToMenu_Click);
            
            // ServiceRequestStatusForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(232, 245, 233);
            this.ClientSize = new System.Drawing.Size(1280, 680);
            this.Controls.Add(this.btnBackToMenu);
            this.Controls.Add(this.btnMST);
            this.Controls.Add(this.btnOptimalRoute);
            this.Controls.Add(this.btnViewDependencies);
            this.Controls.Add(this.lstDependencies);
            this.Controls.Add(this.txtDetailDescription);
            this.Controls.Add(this.lblDetailDays);
            this.Controls.Add(this.lblDetailCost);
            this.Controls.Add(this.lblDetailDepartment);
            this.Controls.Add(this.lblDetailDate);
            this.Controls.Add(this.lblDetailPriority);
            this.Controls.Add(this.lblDetailStatus);
            this.Controls.Add(this.lblDetailCategory);
            this.Controls.Add(this.lblDetailId);
            this.Controls.Add(this.lblDetailTitle);
            this.Controls.Add(this.txtTreeVisualization);
            this.Controls.Add(this.lstStatusStats);
            this.Controls.Add(this.lstCategoryStats);
            this.Controls.Add(this.lblTotalRequests);
            this.Controls.Add(this.lblRequestCount);
            this.Controls.Add(this.lstRequests);
            this.Controls.Add(this.btnClearFilters);
            this.Controls.Add(this.btnFilterByPriority);
            this.Controls.Add(this.cmbFilterCategory);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "ServiceRequestStatusForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Service Request Status - Municipal Services";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
