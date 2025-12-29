using Microsoft.AspNetCore.Mvc;
using AiClientManager.Models;
using AiClientManager.Services;

namespace AiClientManager.Controllers
{
    public class ClientsController : Controller
    {
        private readonly MongoDbService _mongoService;

        public ClientsController(MongoDbService mongoService)
        {
            _mongoService = mongoService;
        }

        // GET: /Clients
        public async Task<IActionResult> Index(string? searchTerm, string? priority)
        {
            var clients = await _mongoService.SearchAsync(searchTerm, priority);

            ViewBag.SearchTerm = searchTerm;
            ViewBag.Priority = priority;

            return View(clients);
        }
        // GET: /Clients/Details/5
        public async Task<IActionResult> Details(string id)
        {
            var client = await _mongoService.GetAsync(id);
            if (client == null)
                return NotFound();

            return View(client);
        }

        // GET: /Clients/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Clients/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Client client)
        {
            if (!ModelState.IsValid)
                return View(client);

            await _mongoService.CreateAsync(client);
            return RedirectToAction(nameof(Index));
        }

        // GET: /Clients/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            var client = await _mongoService.GetAsync(id);
            if (client == null)
                return NotFound();

            return View(client);
        }

        // POST: /Clients/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, Client client)
        {
            if (!ModelState.IsValid)
                return View(client);

            client.Id = id;
            await _mongoService.UpdateAsync(id, client);
            return RedirectToAction(nameof(Index));
        }

        // GET: /Clients/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            var client = await _mongoService.GetAsync(id);
            if (client == null)
                return NotFound();

            return View(client);
        }

        // POST: /Clients/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            await _mongoService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
