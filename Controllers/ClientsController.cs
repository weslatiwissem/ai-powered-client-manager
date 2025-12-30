using Microsoft.AspNetCore.Mvc;
using AiClientManager.Models;
using AiClientManager.Services;

namespace AiClientManager.Controllers
{
    public class ClientsController : Controller
    {
        private readonly MongoDbService _mongoService;

        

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

            var inputText = string.IsNullOrWhiteSpace(client.Notes)
                ? client.CV ?? ""
                : client.Notes;

            if (!string.IsNullOrWhiteSpace(inputText))
            {
                var analysis = await _openAiService.AnalyzeClientAsync(inputText);

                client.Priority = analysis.priority;
                client.Summary = analysis.summary;
                client.Keywords = analysis.keywords;
            }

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
        private readonly OpenAiService _openAiService;

        public ClientsController(MongoDbService mongoService, OpenAiService openAiService)
        {
            _mongoService = mongoService;
            _openAiService = openAiService;
        }

    }
}
