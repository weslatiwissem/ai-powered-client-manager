using AiClientManager.Models;
using AiClientManager.Services;
using Microsoft.AspNetCore.Mvc;

namespace AiClientManager.Controllers
{
    public class HomeController : Controller
    {
        private readonly MongoDbService _mongoDbService;

        public HomeController(MongoDbService mongoDbService)
        {
            _mongoDbService = mongoDbService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Dashboard()
        {
            var clients = await _mongoDbService.GetClientsAsync();

            var model = new DashboardViewModel
            {
                TotalClients = clients.Count,
                HighPriorityClients = clients.Count(c => c.Priority == "High"),
                MediumPriorityClients = clients.Count(c => c.Priority == "Medium"),
                LowPriorityClients = clients.Count(c => c.Priority == "Low"),
                ClientsWithAnalysis = clients.Count(c =>
                    !string.IsNullOrEmpty(c.Summary) ||
                    !string.IsNullOrEmpty(c.Priority)),
                ClientsAddedThisMonth = clients.Count(c =>
                    c.CreatedAt >= new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1)),
                RecentClients = clients
                    .OrderByDescending(c => c.CreatedAt)
                    .Take(10)
                    .Select(c => new ClientSummary
                    {
                        Id = c.Id,
                        Name = c.Name,
                        Email = c.Email,
                        Phone = c.Phone,
                        AiPriority = c.Priority,
                        AiSummary = c.Summary,
                        CreatedAt = c.CreatedAt
                    }).ToList(),
                TopPriorityClients = clients
                    .Where(c => c.Priority == "High")
                    .Take(5)
                    .Select(c => new ClientSummary
                    {
                        Id = c.Id,
                        Name = c.Name,
                        Email = c.Email,
                        Phone = c.Phone,
                        AiPriority = c.Priority,
                        AiSummary = c.Summary,
                        CreatedAt = c.CreatedAt
                    }).ToList()
            };

            return View(model);
        }
    }
}
