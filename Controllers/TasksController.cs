using AiClientManager.Models.ViewModels;
using AiClientManager.Services;
using Microsoft.AspNetCore.Mvc;

namespace AiClientManager.Controllers
{
    public class TasksController : Controller
    {
        private readonly MongoDbService _mongoDbService;

        public TasksController(MongoDbService mongoDbService)
        {
            _mongoDbService = mongoDbService;
        }

        public async Task<IActionResult> Index()
        {
            var tasks = await _mongoDbService.GetTasksAsync();

            var model = new TasksViewModel
            {
                Tasks = tasks,
                TotalTasks = tasks.Count,
                PendingTasks = tasks.Count(t => t.Status == "Pending"),
                InProgressTasks = tasks.Count(t => t.Status == "In Progress"),
                CompletedTasks = tasks.Count(t => t.Status == "Completed")
            };

            return View(model);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new CreateTaskViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTaskViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var task = new ClientTask
            {
                Title = vm.Title,
                Description = vm.Description,
                Priority = vm.Priority,
                DueDate = vm.DueDate,
                AssignedTo = vm.AssignedTo
            };

            await _mongoDbService.CreateTaskAsync(task);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus([FromBody] UpdateTaskStatusDto dto)
        {
            await _mongoDbService.UpdateTaskStatusAsync(dto.Id, dto.Status);
            return Json(new { success = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        
        public async Task<IActionResult> Delete([FromBody] DeleteTaskDto dto)
        {
            try
            {
                await _mongoDbService.DeleteTaskAsync(dto.Id);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = ex.Message });
            }
        }

        public record DeleteTaskDto(string Id);

        public record UpdateTaskStatusDto(string Id, string Status);
    }



}