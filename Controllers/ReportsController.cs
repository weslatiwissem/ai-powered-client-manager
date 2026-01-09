using AiClientManager.Models.ViewModels;
using AiClientManager.Services;
using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace AiClientManager.Controllers
{
    public class ReportsController : Controller
    {
        private readonly MongoDbService _mongoDbService;

        public ReportsController(MongoDbService mongoDbService)
        {
            _mongoDbService = mongoDbService;
        }

        public IActionResult Index()
        {
            var model = new ReportsViewModel
            {
                AvailableReports = new List<ReportTemplate>
                {
                    new ReportTemplate
                    {
                        Id = "client-csv",
                        Title = "Client List Export",
                        Description = "Download all clients as CSV file",
                        Icon = "file-csv",
                        Category = "Exports"
                    },
                    new ReportTemplate
                    {
                        Id = "tasks-csv",
                        Title = "Tasks Export",
                        Description = "Download all tasks with status as CSV file",
                        Icon = "tasks",
                        Category = "Exports"
                    }
                },
                RecentReports = new List<GeneratedReport>()
            };

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> ExportClientsCSV()
        {
            var clients = await _mongoDbService.GetClientsAsync();

            var csv = new StringBuilder();
            csv.AppendLine("Name,Email,Phone,Company,Priority,Status,Created Date,Notes");

            foreach (var client in clients)
            {
                csv.AppendLine($"\"{client.Name}\",\"{client.Email}\",\"{client.Phone}\",\"{client.Company}\",\"{client.Priority}\",\"{client.Notes}\",\"{client.CreatedAt:yyyy-MM-dd}\",\"{client.Notes?.Replace("\"", "\"\"")}\"");
            }

            var bytes = Encoding.UTF8.GetBytes(csv.ToString());
            return File(bytes, "text/csv", $"Clients_Export_{DateTime.Now:yyyyMMdd}.csv");
        }

        [HttpGet]
        public async Task<IActionResult> ExportTasksCSV()
        {
            var tasks = await _mongoDbService.GetTasksAsync();

            var csv = new StringBuilder();
            csv.AppendLine("Title,Description,Client,Status,Priority,Due Date,Assigned To,Created Date");

            foreach (var task in tasks)
            {
                csv.AppendLine($"\"{task.Title}\",\"{task.Description?.Replace("\"", "\"\"")}\" ,\"{task.ClientName}\",\"{task.Status}\",\"{task.Priority}\",\"{task.DueDate:yyyy-MM-dd}\",\"{task.AssignedTo}\",\"{task.CreatedAt:yyyy-MM-dd}\"");
            }

            var bytes = Encoding.UTF8.GetBytes(csv.ToString());
            return File(bytes, "text/csv", $"Tasks_Export_{DateTime.Now:yyyyMMdd}.csv");
        }
    }
}