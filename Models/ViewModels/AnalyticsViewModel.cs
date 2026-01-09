namespace AiClientManager.Models.ViewModels
{
    public class AnalyticsViewModel
    {
        // Client Metrics
        public int TotalClients { get; set; }
        public Dictionary<string, int> PriorityDistribution { get; set; } = new();
        public List<MonthlyData> ClientsPerMonth { get; set; } = new();
        public Dictionary<string, int> KeywordFrequency { get; set; } = new();

        // Task Metrics (NEW - Real Analytics)
        public int TotalTasks { get; set; }
        public int PendingTasks { get; set; }
        public int CompletedTasks { get; set; }
        public int OverdueTasks { get; set; }
        public int HighPriorityClientsWithOpenTasks { get; set; }

        // Performance Metrics (Real, not placeholders)
        public double AvgTaskCompletionHours { get; set; }
        public double TaskCompletionRate { get; set; }

        // Workload Intelligence
        public List<ClientWorkload> TasksPerClient { get; set; } = new();

        // Task Status Distribution
        public Dictionary<string, int> TaskStatusDistribution { get; set; } = new();
    }

    public class MonthlyData
    {
        public string Month { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public class ClientWorkload
    {
        public string ClientName { get; set; } = string.Empty;
        public int TaskCount { get; set; }
        public int OpenTasks { get; set; }
        public string Priority { get; set; } = string.Empty;
    }
}