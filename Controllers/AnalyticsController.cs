using AiClientManager.Models.ViewModels;
using AiClientManager.Services;
using Microsoft.AspNetCore.Mvc;

namespace AiClientManager.Controllers
{
    public class AnalyticsController : Controller
    {
        private readonly MongoDbService _mongoDbService;

        public AnalyticsController(MongoDbService mongoDbService)
        {
            _mongoDbService = mongoDbService;
        }

        public async Task<IActionResult> Index()
        {
            var clients = await _mongoDbService.GetClientsAsync();
            var tasks = await _mongoDbService.GetTasksAsync();

            // Calculate real metrics
            var completedTasks = tasks.Where(t => t.Status == "Completed").ToList();

            // Handle case where tasks might not have UpdatedAt set
            var avgCompletionHours = completedTasks.Any()
                ? completedTasks
                    .Where(t => t.UpdatedAt > t.CreatedAt)
                    .Select(t => (t.UpdatedAt - t.CreatedAt).TotalHours)
                    .DefaultIfEmpty(0)
                    .Average()
                : 0;

            var taskCompletionRate = tasks.Count > 0
                ? (completedTasks.Count * 100.0 / tasks.Count)
                : 0;

            var model = new AnalyticsViewModel
            {
                // Client Metrics
                TotalClients = clients.Count,
                PriorityDistribution = new Dictionary<string, int>
                {
                    { "High", clients.Count(c => c.Priority == "High") },
                    { "Medium", clients.Count(c => c.Priority == "Medium") },
                    { "Low", clients.Count(c => c.Priority == "Low") }
                },
                ClientsPerMonth = clients
                    .GroupBy(c => new { c.CreatedAt.Year, c.CreatedAt.Month })
                    .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
                    .Select(g => new MonthlyData
                    {
                        Month = $"{g.Key.Year}-{g.Key.Month:D2}",
                        Count = g.Count()
                    }).ToList(),
                KeywordFrequency = clients
                    .Where(c => c.Keywords != null)
                    .SelectMany(c => c.Keywords)
                    .GroupBy(k => k)
                    .OrderByDescending(g => g.Count())
                    .Take(10)
                    .ToDictionary(g => g.Key, g => g.Count()),

                // Task Metrics (REAL ANALYTICS)
                TotalTasks = tasks.Count,
                PendingTasks = tasks.Count(t => t.Status == "Pending"),
                CompletedTasks = completedTasks.Count,
                OverdueTasks = tasks.Count(t =>
                    t.Status != "Completed" && t.DueDate < DateTime.Now),
                HighPriorityClientsWithOpenTasks = clients.Count(c =>
                    c.Priority == "High" &&
                    tasks.Any(t => t.ClientId == c.Id && t.Status != "Completed")),

                // Performance Metrics
                AvgTaskCompletionHours = avgCompletionHours,
                TaskCompletionRate = taskCompletionRate,

                // Workload Intelligence
                TasksPerClient = clients.Select(c => new ClientWorkload
                {
                    ClientName = c.Name,
                    TaskCount = tasks.Count(t => t.ClientId == c.Id),
                    OpenTasks = tasks.Count(t => t.ClientId == c.Id && t.Status != "Completed"),
                    Priority = c.Priority
                })
                .Where(w => w.TaskCount > 0)
                .OrderByDescending(x => x.TaskCount)
                .Take(5)
                .ToList(),

                // Task Status Distribution
                TaskStatusDistribution = tasks
                    .GroupBy(t => t.Status)
                    .ToDictionary(g => g.Key, g => g.Count())
            };

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> GetPriorityData()
        {
            var clients = await _mongoDbService.GetClientsAsync();
            var data = new
            {
                labels = new[] { "High", "Medium", "Low" },
                values = new[]
                {
                    clients.Count(c => c.Priority == "High"),
                    clients.Count(c => c.Priority == "Medium"),
                    clients.Count(c => c.Priority == "Low")
                }
            };
            return Json(data);
        }

        [HttpGet]
        public async Task<IActionResult> GetMonthlyTrends()
        {
            var clients = await _mongoDbService.GetClientsAsync();
            var monthlyData = clients
                .GroupBy(c => new { c.CreatedAt.Year, c.CreatedAt.Month })
                .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
                .Select(g => new
                {
                    month = $"{g.Key.Year}-{g.Key.Month:D2}",
                    count = g.Count()
                }).ToList();
            return Json(monthlyData);
        }
    }
}