using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MuniServicesApp.Models;
using MuniServicesApp.Services;

namespace MuniServicesApp
{
    public partial class ViewReportsForm : Form
    {
        private List<Issue> currentIssues;

        public ViewReportsForm()
        {
            InitializeComponent();
            cmbFilterCategory.SelectedIndex = 0;
            SetupDataGridView();
            LoadReports();
            LoadDashboardStatistics();
        }

        private void SetupDataGridView()
        {
            dgvReports.AutoGenerateColumns = false;
            dgvReports.Columns.Clear();

            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Id",
                HeaderText = "ID",
                DataPropertyName = "Id",
                Width = 50
            });

            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Location",
                HeaderText = "Location",
                DataPropertyName = "Location",
                Width = 150
            });

            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Category",
                HeaderText = "Category",
                DataPropertyName = "Category",
                Width = 180
            });

            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Description",
                HeaderText = "Description",
                DataPropertyName = "Description",
                Width = 250
            });

            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ReportedDate",
                HeaderText = "Reported Date",
                DataPropertyName = "ReportedDate",
                Width = 150
            });

            dgvReports.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Status",
                HeaderText = "Status",
                DataPropertyName = "Status",
                Width = 100
            });
        }

        private void LoadReports()
        {
            try
            {
                currentIssues = IssueManager.Instance.GetAllIssues();
                dgvReports.DataSource = null;
                dgvReports.DataSource = currentIssues;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading reports: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDashboardStatistics()
        {
            try
            {
                int totalIssues = IssueManager.Instance.GetIssueCount();
                lblTotalIssues.Text = $"Total Issues: {totalIssues}";

                Dictionary<string, int> categoryStats = IssueManager.Instance.GetCategoryStatistics();
                
                lstCategoryStats.Items.Clear();
                foreach (var stat in categoryStats.OrderByDescending(x => x.Value))
                {
                    lstCategoryStats.Items.Add($"{stat.Key}: {stat.Value}");
                }

                List<Issue> allIssues = IssueManager.Instance.GetAllIssues();
                List<Issue> recentIssues = allIssues.OrderByDescending(i => i.ReportedDate).Take(5).ToList();
                
                lstRecentReports.Items.Clear();
                foreach (var issue in recentIssues)
                {
                    lstRecentReports.Items.Add($"#{issue.Id} - {issue.Location} ({issue.ReportedDate:g})");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading dashboard: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbFilterCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmbFilterCategory.SelectedIndex == 0)
                {
                    LoadReports();
                }
                else
                {
                    string selectedCategory = cmbFilterCategory.SelectedItem.ToString();
                    currentIssues = IssueManager.Instance.GetIssuesByCategory(selectedCategory);
                    dgvReports.DataSource = null;
                    dgvReports.DataSource = currentIssues;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error filtering reports: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string searchText = txtSearch.Text.Trim();
                
                if (string.IsNullOrEmpty(searchText))
                {
                    LoadReports();
                    return;
                }

                currentIssues = IssueManager.Instance.GetIssuesByLocation(searchText);
                dgvReports.DataSource = null;
                dgvReports.DataSource = currentIssues;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error searching reports: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearFilter_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cmbFilterCategory.SelectedIndex = 0;
            LoadReports();
        }

        private void btnViewDetails_Click(object sender, EventArgs e)
        {
            if (dgvReports.SelectedRows.Count > 0)
            {
                Issue selectedIssue = (Issue)dgvReports.SelectedRows[0].DataBoundItem;
                ShowIssueDetails(selectedIssue);
            }
            else
            {
                MessageBox.Show("Please select an issue to view details.", "No Selection", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void ShowIssueDetails(Issue issue)
        {
            string details = $"Issue ID: #{issue.Id}\n\n" +
                           $"Location: {issue.Location}\n" +
                           $"Category: {issue.Category}\n" +
                           $"Status: {issue.Status}\n" +
                           $"Reported: {issue.ReportedDate:F}\n\n" +
                           $"Description:\n{issue.Description}\n\n" +
                           $"Attached Files: {issue.AttachedFiles.Count}";

            if (issue.AttachedFiles.Count > 0)
            {
                details += "\n";
                foreach (string file in issue.AttachedFiles)
                {
                    details += $"\n- {System.IO.Path.GetFileName(file)}";
                }
            }

            MessageBox.Show(details, "Issue Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadReports();
            LoadDashboardStatistics();
            MessageBox.Show("Reports refreshed successfully!", "Refreshed", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnBackToMenu_Click(object sender, EventArgs e)
        {
            Form1 mainForm = new Form1();
            mainForm.Show();
            this.Close();
        }

        private void dgvReports_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                Issue selectedIssue = (Issue)dgvReports.Rows[e.RowIndex].DataBoundItem;
                ShowIssueDetails(selectedIssue);
            }
        }
    }
}
