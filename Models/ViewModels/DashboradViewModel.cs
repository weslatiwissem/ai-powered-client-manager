using System;
using System.Collections.Generic;


namespace AiClientManager.Models
{
    public class DashboardViewModel
    {
        // Summary Statistics
        public int TotalClients { get; set; }
        public int HighPriorityClients { get; set; }
        public int MediumPriorityClients { get; set; }
        public int LowPriorityClients { get; set; }
        public int ClientsWithAnalysis { get; set; }
        public int ClientsAddedThisMonth { get; set; }

        // Calculated Properties
        public double AnalysisPercentage => TotalClients > 0
            ? Math.Round((double)ClientsWithAnalysis / TotalClients * 100, 2)
            : 0;

        // Lists for Tables
        public List<ClientSummary> RecentClients { get; set; } = new List<ClientSummary>();
        public List<ClientSummary> TopPriorityClients { get; set; } = new List<ClientSummary>();
    }

    public class ClientSummary
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string AiPriority { get; set; }
        public string AiSummary { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}