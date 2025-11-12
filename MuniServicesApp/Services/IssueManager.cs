using System;
using System.Collections.Generic;
using System.Linq;
using MuniServicesApp.Models;
using MuniServicesApp.DataStructures;

namespace MuniServicesApp.Services
{
    public class IssueManager
    {
        private static IssueManager _instance;
        private static readonly object _lock = new object();
        private CustomLinkedList<Issue> _issues;
        private int _nextId;

        private IssueManager()
        {
            _issues = new CustomLinkedList<Issue>();
            _nextId = 1;
        }

        public static IssueManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                            _instance = new IssueManager();
                    }
                }
                return _instance;
            }
        }

        public void AddIssue(Issue issue)
        {
            issue.Id = _nextId++;
            _issues.Add(issue);
        }

        public List<Issue> GetAllIssues()
        {
            return _issues.ToList();
        }

        public Issue GetIssueById(int id)
        {
            return _issues.Find(i => i.Id == id);
        }

        public int GetIssueCount()
        {
            return _issues.Count;
        }

        public List<Issue> GetIssuesByCategory(string category)
        {
            return _issues.FindAll(i => i.Category == category);
        }

        public List<Issue> GetIssuesByLocation(string location)
        {
            return _issues.FindAll(i => i.Location.Contains(location));
        }

        public bool RemoveIssue(int id)
        {
            Issue issue = _issues.Find(i => i.Id == id);
            if (issue != null)
            {
                return _issues.Remove(issue);
            }
            return false;
        }

        public Dictionary<string, int> GetCategoryStatistics()
        {
            Dictionary<string, int> stats = new Dictionary<string, int>();
            
            foreach (Issue issue in _issues)
            {
                string category = issue.Category;
                if (stats.ContainsKey(category))
                {
                    stats[category]++;
                }
                else
                {
                    stats[category] = 1;
                }
            }

            return stats;
        }

        public void ClearAllIssues()
        {
            _issues.Clear();
            _nextId = 1;
        }
    }
}
