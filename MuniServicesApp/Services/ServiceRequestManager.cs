using System;
using System.Collections.Generic;
using System.Linq;
using MuniServicesApp.Models;
using MuniServicesApp.DataStructures;

namespace MuniServicesApp.Services
{
    public class ServiceRequestManager
    {
        private static ServiceRequestManager _instance;
        private static readonly object _lock = new object();

        private int _nextId;
        
        private BinarySearchTree<ServiceRequest> _bstRequests;
        private AVLTree<ServiceRequest> _avlRequests;
        private RedBlackTree<ServiceRequest> _rbTreeByCategory;
        private MinHeap<ServiceRequest> _priorityQueue;
        private Graph<int> _dependencyGraph;
        private Dictionary<int, ServiceRequest> _requestLookup;
        private Dictionary<string, List<ServiceRequest>> _categoryIndex;

        private ServiceRequestManager()
        {
            _nextId = 1;
            _bstRequests = new BinarySearchTree<ServiceRequest>();
            _avlRequests = new AVLTree<ServiceRequest>();
            _rbTreeByCategory = new RedBlackTree<ServiceRequest>();
            _priorityQueue = new MinHeap<ServiceRequest>();
            _dependencyGraph = new Graph<int>(true);
            _requestLookup = new Dictionary<int, ServiceRequest>();
            _categoryIndex = new Dictionary<string, List<ServiceRequest>>();
            
            InitializeSampleData();
        }

        public static ServiceRequestManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                            _instance = new ServiceRequestManager();
                    }
                }
                return _instance;
            }
        }

        public void AddServiceRequest(ServiceRequest request)
        {
            request.Id = _nextId++;
            
            _bstRequests.Insert(request);
            _avlRequests.Insert(request);
            _rbTreeByCategory.Insert(request);
            _priorityQueue.Insert(request);
            _requestLookup[request.Id] = request;
            
            if (!_categoryIndex.ContainsKey(request.Category))
            {
                _categoryIndex[request.Category] = new List<ServiceRequest>();
            }
            _categoryIndex[request.Category].Add(request);
            
            _dependencyGraph.AddVertex(request.Id);
            
            foreach (int depId in request.Dependencies)
            {
                _dependencyGraph.AddEdge(depId, request.Id);
            }
        }

        public ServiceRequest GetRequestById(int id)
        {
            if (_requestLookup.ContainsKey(id))
            {
                return _requestLookup[id];
            }
            return null;
        }

        public List<ServiceRequest> GetAllRequests()
        {
            return _avlRequests.InOrderTraversal();
        }

        public List<ServiceRequest> GetRequestsByCategory(string category)
        {
            if (_categoryIndex.ContainsKey(category))
            {
                return new List<ServiceRequest>(_categoryIndex[category]);
            }
            return new List<ServiceRequest>();
        }

        public List<ServiceRequest> GetRequestsByPriority()
        {
            List<ServiceRequest> sorted = new List<ServiceRequest>(_requestLookup.Values);
            sorted.Sort((a, b) => b.Priority.CompareTo(a.Priority));
            return sorted;
        }

        public ServiceRequest GetHighestPriorityRequest()
        {
            if (_priorityQueue.Count > 0)
            {
                return _priorityQueue.Peek();
            }
            return null;
        }

        public List<int> GetDependencyOrder(int requestId)
        {
            if (!_dependencyGraph.GetAllVertices().Contains(requestId))
            {
                return new List<int>();
            }
            
            return _dependencyGraph.BreadthFirstSearch(requestId);
        }

        public List<int> GetTopologicalOrder()
        {
            return _dependencyGraph.TopologicalSort();
        }

        public Dictionary<int, double> GetOptimalServiceRoute(int startRequestId)
        {
            return _dependencyGraph.DijkstraShortestPath(startRequestId);
        }

        public List<GraphEdge<int>> GetMinimumSpanningTree()
        {
            return _dependencyGraph.MinimumSpanningTree();
        }

        public List<ServiceRequest> SearchRequests(string keyword)
        {
            List<ServiceRequest> results = new List<ServiceRequest>();
            
            foreach (var request in _requestLookup.Values)
            {
                if (request.Title.ToLower().Contains(keyword.ToLower()) ||
                    request.Description.ToLower().Contains(keyword.ToLower()) ||
                    request.Category.ToLower().Contains(keyword.ToLower()) ||
                    request.Location.ToLower().Contains(keyword.ToLower()))
                {
                    results.Add(request);
                }
            }
            
            return results;
        }

        public Dictionary<string, int> GetCategoryStatistics()
        {
            Dictionary<string, int> stats = new Dictionary<string, int>();
            
            foreach (var category in _categoryIndex.Keys)
            {
                stats[category] = _categoryIndex[category].Count;
            }
            
            return stats;
        }

        public Dictionary<string, int> GetStatusStatistics()
        {
            Dictionary<string, int> stats = new Dictionary<string, int>();
            
            foreach (var request in _requestLookup.Values)
            {
                if (!stats.ContainsKey(request.Status))
                {
                    stats[request.Status] = 0;
                }
                stats[request.Status]++;
            }
            
            return stats;
        }

        public List<string> GetAllCategories()
        {
            return new List<string>(_categoryIndex.Keys);
        }

        public int GetTotalRequestCount()
        {
            return _requestLookup.Count;
        }

        public void UpdateRequestStatus(int id, string newStatus)
        {
            if (_requestLookup.ContainsKey(id))
            {
                _requestLookup[id].Status = newStatus;
                
                if (newStatus == "Completed")
                {
                    _requestLookup[id].CompletionDate = DateTime.Now;
                }
            }
        }

        private void InitializeSampleData()
        {
            AddServiceRequest(new ServiceRequest
            {
                Title = "Road Repair - Main Street",
                Description = "Major potholes on Main Street requiring immediate attention",
                Category = "Infrastructure",
                Location = "Main Street, Downtown",
                Status = "In Progress",
                Priority = 9,
                AssignedDepartment = "Public Works",
                EstimatedCost = 15000,
                EstimatedDays = 7,
                Dependencies = new List<int>()
            });

            AddServiceRequest(new ServiceRequest
            {
                Title = "Water Pipe Replacement",
                Description = "Replace aging water pipes in residential area",
                Category = "Utilities",
                Location = "Oak Avenue",
                Status = "Pending",
                Priority = 8,
                AssignedDepartment = "Water Department",
                EstimatedCost = 25000,
                EstimatedDays = 14,
                Dependencies = new List<int> { 1 }
            });

            AddServiceRequest(new ServiceRequest
            {
                Title = "Street Light Installation",
                Description = "Install new LED street lights in park area",
                Category = "Infrastructure",
                Location = "Central Park",
                Status = "Pending",
                Priority = 6,
                AssignedDepartment = "Electrical Services",
                EstimatedCost = 8000,
                EstimatedDays = 5,
                Dependencies = new List<int>()
            });

            AddServiceRequest(new ServiceRequest
            {
                Title = "Garbage Collection Route Optimization",
                Description = "Optimize garbage collection routes for efficiency",
                Category = "Sanitation",
                Location = "City-wide",
                Status = "Completed",
                Priority = 5,
                AssignedDepartment = "Sanitation Department",
                EstimatedCost = 3000,
                EstimatedDays = 3,
                CompletionDate = DateTime.Now.AddDays(-5),
                Dependencies = new List<int>()
            });

            AddServiceRequest(new ServiceRequest
            {
                Title = "Park Maintenance",
                Description = "Regular maintenance and landscaping of city parks",
                Category = "Parks & Recreation",
                Location = "Multiple Parks",
                Status = "In Progress",
                Priority = 4,
                AssignedDepartment = "Parks Department",
                EstimatedCost = 5000,
                EstimatedDays = 10,
                Dependencies = new List<int>()
            });

            AddServiceRequest(new ServiceRequest
            {
                Title = "Traffic Signal Repair",
                Description = "Repair malfunctioning traffic signals at intersection",
                Category = "Infrastructure",
                Location = "Main & 5th Intersection",
                Status = "Urgent",
                Priority = 10,
                AssignedDepartment = "Traffic Management",
                EstimatedCost = 2000,
                EstimatedDays = 1,
                Dependencies = new List<int>()
            });

            AddServiceRequest(new ServiceRequest
            {
                Title = "Community Center Renovation",
                Description = "Renovate community center facilities",
                Category = "Community Services",
                Location = "Community Center",
                Status = "Pending",
                Priority = 7,
                AssignedDepartment = "Community Services",
                EstimatedCost = 50000,
                EstimatedDays = 30,
                Dependencies = new List<int> { 1, 2 }
            });

            AddServiceRequest(new ServiceRequest
            {
                Title = "Emergency Response System Upgrade",
                Description = "Upgrade emergency response communication system",
                Category = "Public Safety",
                Location = "City Hall",
                Status = "In Progress",
                Priority = 9,
                AssignedDepartment = "Emergency Services",
                EstimatedCost = 35000,
                EstimatedDays = 20,
                Dependencies = new List<int>()
            });

            AddServiceRequest(new ServiceRequest
            {
                Title = "Sidewalk Repair - Elm Street",
                Description = "Repair damaged sidewalks along Elm Street",
                Category = "Infrastructure",
                Location = "Elm Street",
                Status = "Pending",
                Priority = 6,
                AssignedDepartment = "Public Works",
                EstimatedCost = 12000,
                EstimatedDays = 10,
                Dependencies = new List<int>()
            });

            AddServiceRequest(new ServiceRequest
            {
                Title = "Storm Drain Cleaning",
                Description = "Clean and maintain storm drains throughout the city",
                Category = "Infrastructure",
                Location = "City-wide",
                Status = "In Progress",
                Priority = 7,
                AssignedDepartment = "Public Works",
                EstimatedCost = 8500,
                EstimatedDays = 14,
                Dependencies = new List<int>()
            });

            AddServiceRequest(new ServiceRequest
            {
                Title = "Public Library WiFi Installation",
                Description = "Install high-speed WiFi in all public libraries",
                Category = "Community Services",
                Location = "All Libraries",
                Status = "Pending",
                Priority = 5,
                AssignedDepartment = "IT Services",
                EstimatedCost = 18000,
                EstimatedDays = 21,
                Dependencies = new List<int>()
            });

            AddServiceRequest(new ServiceRequest
            {
                Title = "Fire Hydrant Inspection",
                Description = "Annual inspection and maintenance of all fire hydrants",
                Category = "Public Safety",
                Location = "City-wide",
                Status = "In Progress",
                Priority = 8,
                AssignedDepartment = "Fire Department",
                EstimatedCost = 6000,
                EstimatedDays = 12,
                Dependencies = new List<int>()
            });

            AddServiceRequest(new ServiceRequest
            {
                Title = "Playground Equipment Upgrade",
                Description = "Replace old playground equipment in neighborhood parks",
                Category = "Parks & Recreation",
                Location = "Neighborhood Parks",
                Status = "Pending",
                Priority = 6,
                AssignedDepartment = "Parks Department",
                EstimatedCost = 45000,
                EstimatedDays = 25,
                Dependencies = new List<int> { 5 }
            });

            AddServiceRequest(new ServiceRequest
            {
                Title = "Sewer Line Maintenance",
                Description = "Routine maintenance of main sewer lines",
                Category = "Utilities",
                Location = "Downtown Area",
                Status = "Pending",
                Priority = 7,
                AssignedDepartment = "Water & Sanitation",
                EstimatedCost = 22000,
                EstimatedDays = 18,
                Dependencies = new List<int> { 1 }
            });

            AddServiceRequest(new ServiceRequest
            {
                Title = "Graffiti Removal Program",
                Description = "Remove graffiti from public buildings and infrastructure",
                Category = "Sanitation",
                Location = "Various Locations",
                Status = "Completed",
                Priority = 4,
                AssignedDepartment = "Sanitation Department",
                EstimatedCost = 4500,
                EstimatedDays = 7,
                CompletionDate = DateTime.Now.AddDays(-3),
                Dependencies = new List<int>()
            });

            AddServiceRequest(new ServiceRequest
            {
                Title = "Bus Shelter Installation",
                Description = "Install new bus shelters at major stops",
                Category = "Infrastructure",
                Location = "Main Routes",
                Status = "Pending",
                Priority = 5,
                AssignedDepartment = "Transportation",
                EstimatedCost = 32000,
                EstimatedDays = 28,
                Dependencies = new List<int>()
            });
        }
    }
}
