using AiClientManager.Services;
using Microsoft.AspNetCore.Mvc;

namespace AiClientManager.Controllers
{
    public class CalendarController : Controller
    {
        private readonly MongoDbService _mongoDbService;

        public CalendarController(MongoDbService mongoDbService)
        {
            _mongoDbService = mongoDbService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetEvents()
        {
            var tasks = await _mongoDbService.GetTasksAsync();

            var events = tasks.Select(t => new
            {
                id = t.Id,
                title = t.Title,
                start = t.DueDate.ToString("yyyy-MM-dd"),
                description = t.Description,
                client = t.ClientName,
                status = t.Status,
                priority = t.Priority,
                assignedTo = t.AssignedTo,
                backgroundColor = GetColorByPriority(t.Priority, t.Status),
                borderColor = GetColorByPriority(t.Priority, t.Status),
                extendedProps = new
                {
                    description = t.Description,
                    client = t.ClientName,
                    status = t.Status,
                    priority = t.Priority,
                    assignedTo = t.AssignedTo
                }
            }).ToList();

            return Json(events);
        }

        private string GetColorByPriority(string priority, string status)
        {
            if (status == "Completed")
                return "#10b981"; // Green for completed

            return priority switch
            {
                "High" => "#ef4444",    // Red
                "Medium" => "#f59e0b",  // Orange
                "Low" => "#3b82f6",     // Blue
                _ => "#6b7280"          // Gray
            };
        }
    }
}