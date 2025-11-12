using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MuniServicesApp.Models;
using MuniServicesApp.Services;

namespace MuniServicesApp
{
    public partial class ServiceRequestStatusForm : Form
    {
        private List<ServiceRequest> currentRequests;

        public ServiceRequestStatusForm()
        {
            InitializeComponent();
            LoadCategories();
            LoadAllRequests();
            LoadStatistics();
            UpdateTreeVisualization();
        }

        private void LoadCategories()
        {
            cmbFilterCategory.Items.Clear();
            cmbFilterCategory.Items.Add("All Categories");
            
            foreach (string category in ServiceRequestManager.Instance.GetAllCategories())
            {
                cmbFilterCategory.Items.Add(category);
            }
            
            cmbFilterCategory.SelectedIndex = 0;
        }

        private void LoadAllRequests()
        {
            currentRequests = ServiceRequestManager.Instance.GetAllRequests();
            DisplayRequests(currentRequests);
            UpdateRequestCount();
        }

        private void DisplayRequests(List<ServiceRequest> requests)
        {
            lstRequests.Items.Clear();
            
            foreach (ServiceRequest request in requests)
            {
                ListViewItem item = new ListViewItem(request.Id.ToString());
                item.SubItems.Add(request.Title);
                item.SubItems.Add(request.Category);
                item.SubItems.Add(request.Status);
                item.SubItems.Add(request.Priority.ToString());
                item.SubItems.Add(request.RequestDate.ToString("dd MMM yyyy"));
                item.Tag = request;
                
                switch (request.Status)
                {
                    case "Urgent":
                        item.BackColor = Color.FromArgb(255, 235, 238);
                        item.ForeColor = Color.FromArgb(198, 40, 40);
                        break;
                    case "In Progress":
                        item.BackColor = Color.FromArgb(232, 245, 233);
                        item.ForeColor = Color.FromArgb(46, 125, 50);
                        break;
                    case "Completed":
                        item.BackColor = Color.FromArgb(237, 247, 237);
                        item.ForeColor = Color.FromArgb(102, 187, 106);
                        break;
                }
                
                lstRequests.Items.Add(item);
            }
        }

        private void UpdateRequestCount()
        {
            lblRequestCount.Text = $"Showing {currentRequests.Count} request(s)";
        }

        private void LoadStatistics()
        {
            lblTotalRequests.Text = $"Total Requests: {ServiceRequestManager.Instance.GetTotalRequestCount()}";
            
            var categoryStats = ServiceRequestManager.Instance.GetCategoryStatistics();
            lstCategoryStats.Items.Clear();
            foreach (var stat in categoryStats.OrderByDescending(x => x.Value))
            {
                lstCategoryStats.Items.Add($"{stat.Key}: {stat.Value}");
            }
            
            var statusStats = ServiceRequestManager.Instance.GetStatusStatistics();
            lstStatusStats.Items.Clear();
            foreach (var stat in statusStats.OrderByDescending(x => x.Value))
            {
                lstStatusStats.Items.Add($"{stat.Key}: {stat.Value}");
            }
        }

        private void UpdateTreeVisualization()
        {
            txtTreeVisualization.Clear();
            txtTreeVisualization.AppendText("=== Binary Search Tree (In-Order Traversal) ===\n\n");
            
            var allRequests = ServiceRequestManager.Instance.GetAllRequests();
            foreach (var request in allRequests)
            {
                txtTreeVisualization.AppendText($"ID: {request.Id} | {request.Title} | Priority: {request.Priority}\n");
            }
            
            txtTreeVisualization.AppendText("\n=== Dependency Graph (Topological Order) ===\n\n");
            var topOrder = ServiceRequestManager.Instance.GetTopologicalOrder();
            foreach (var id in topOrder)
            {
                var request = ServiceRequestManager.Instance.GetRequestById(id);
                if (request != null)
                {
                    txtTreeVisualization.AppendText($"{id}. {request.Title}\n");
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchTerm = txtSearch.Text.Trim();
            
            if (string.IsNullOrEmpty(searchTerm))
            {
                LoadAllRequests();
                return;
            }
            
            currentRequests = ServiceRequestManager.Instance.SearchRequests(searchTerm);
            DisplayRequests(currentRequests);
            UpdateRequestCount();
        }

        private void cmbFilterCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFilterCategory.SelectedIndex == 0)
            {
                LoadAllRequests();
            }
            else
            {
                string category = cmbFilterCategory.SelectedItem.ToString();
                currentRequests = ServiceRequestManager.Instance.GetRequestsByCategory(category);
                DisplayRequests(currentRequests);
                UpdateRequestCount();
            }
        }

        private void btnFilterByPriority_Click(object sender, EventArgs e)
        {
            currentRequests = ServiceRequestManager.Instance.GetRequestsByPriority();
            DisplayRequests(currentRequests);
            UpdateRequestCount();
        }

        private void btnClearFilters_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cmbFilterCategory.SelectedIndex = 0;
            LoadAllRequests();
        }

        private void lstRequests_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstRequests.SelectedItems.Count > 0)
            {
                ServiceRequest selectedRequest = (ServiceRequest)lstRequests.SelectedItems[0].Tag;
                ShowRequestDetails(selectedRequest);
            }
        }

        private void ShowRequestDetails(ServiceRequest request)
        {
            lblDetailTitle.Text = request.Title;
            lblDetailId.Text = $"Request ID: SR-{request.Id}";
            lblDetailCategory.Text = $"Category: {request.Category}";
            lblDetailStatus.Text = $"Status: {request.Status}";
            lblDetailPriority.Text = $"Priority: {request.Priority}/10";
            lblDetailDate.Text = $"Requested: {request.RequestDate:dd MMM yyyy}";
            lblDetailDepartment.Text = $"Department: {request.AssignedDepartment}";
            lblDetailCost.Text = $"Est. Cost: R{request.EstimatedCost:N2}";
            lblDetailDays.Text = $"Est. Days: {request.EstimatedDays}";
            txtDetailDescription.Text = request.Description;
            
            lstDependencies.Items.Clear();
            if (request.Dependencies.Count > 0)
            {
                foreach (int depId in request.Dependencies)
                {
                    var depRequest = ServiceRequestManager.Instance.GetRequestById(depId);
                    if (depRequest != null)
                    {
                        lstDependencies.Items.Add($"SR-{depId}: {depRequest.Title}");
                    }
                }
            }
            else
            {
                lstDependencies.Items.Add("No dependencies");
            }
        }

        private void btnViewDependencies_Click(object sender, EventArgs e)
        {
            if (lstRequests.SelectedItems.Count > 0)
            {
                ServiceRequest selectedRequest = (ServiceRequest)lstRequests.SelectedItems[0].Tag;
                var dependencies = ServiceRequestManager.Instance.GetDependencyOrder(selectedRequest.Id);
                
                string message = $"Dependency Order for SR-{selectedRequest.Id}:\n\n";
                foreach (int id in dependencies)
                {
                    var req = ServiceRequestManager.Instance.GetRequestById(id);
                    if (req != null)
                    {
                        message += $"{id}. {req.Title} ({req.Status})\n";
                    }
                }
                
                MessageBox.Show(message, "Dependency Analysis", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Please select a request first.", "No Selection", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnOptimalRoute_Click(object sender, EventArgs e)
        {
            if (lstRequests.SelectedItems.Count > 0)
            {
                ServiceRequest selectedRequest = (ServiceRequest)lstRequests.SelectedItems[0].Tag;
                var routes = ServiceRequestManager.Instance.GetOptimalServiceRoute(selectedRequest.Id);
                
                string message = $"Optimal Service Routes from SR-{selectedRequest.Id}:\n\n";
                foreach (var route in routes.OrderBy(x => x.Value))
                {
                    var req = ServiceRequestManager.Instance.GetRequestById(route.Key);
                    if (req != null && route.Value < double.MaxValue)
                    {
                        message += $"To SR-{route.Key} ({req.Title}): Distance = {route.Value}\n";
                    }
                }
                
                MessageBox.Show(message, "Optimal Routes (Dijkstra)", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Please select a request first.", "No Selection", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnMST_Click(object sender, EventArgs e)
        {
            var mst = ServiceRequestManager.Instance.GetMinimumSpanningTree();
            
            string message = "Minimum Spanning Tree (Optimal Service Network):\n\n";
            message += $"Total Edges: {mst.Count}\n\n";
            
            foreach (var edge in mst)
            {
                var req = ServiceRequestManager.Instance.GetRequestById(edge.Destination);
                if (req != null)
                {
                    message += $"SR-{edge.Destination}: {req.Title} (Weight: {edge.Weight})\n";
                }
            }
            
            MessageBox.Show(message, "Minimum Spanning Tree", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnBackToMenu_Click(object sender, EventArgs e)
        {
            Form1 mainForm = new Form1();
            mainForm.Show();
            this.Close();
        }

        private void lstRequests_DoubleClick(object sender, EventArgs e)
        {
            if (lstRequests.SelectedItems.Count > 0)
            {
                ServiceRequest selectedRequest = (ServiceRequest)lstRequests.SelectedItems[0].Tag;
                
                string details = $"Service Request: SR-{selectedRequest.Id}\n\n" +
                               $"Title: {selectedRequest.Title}\n" +
                               $"Category: {selectedRequest.Category}\n" +
                               $"Status: {selectedRequest.Status}\n" +
                               $"Priority: {selectedRequest.Priority}/10\n" +
                               $"Location: {selectedRequest.Location}\n" +
                               $"Department: {selectedRequest.AssignedDepartment}\n" +
                               $"Requested: {selectedRequest.RequestDate:F}\n" +
                               $"Estimated Cost: R{selectedRequest.EstimatedCost:N2}\n" +
                               $"Estimated Days: {selectedRequest.EstimatedDays}\n\n" +
                               $"Description:\n{selectedRequest.Description}";
                
                MessageBox.Show(details, "Service Request Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
