using System.Threading.Tasks;
using AiClientManager.Models;
using AiClientManager.Models.ViewModels;
using MongoDB.Driver;

namespace AiClientManager.Services
{
    public class MongoDbService
    {
        private readonly IMongoCollection<ClientTask> _tasks;
        private readonly IMongoCollection<Client> _clientsCollection;

        public MongoDbService(IConfiguration configuration)
        {

            var mongoClient = new MongoClient(
                configuration["MongoDbSettings:ConnectionString"]);

            var database = mongoClient.GetDatabase(
                configuration["MongoDbSettings:DatabaseName"]);

            _tasks = database.GetCollection<ClientTask>("Tasks");
            _clientsCollection = database.GetCollection<Client>(
                configuration["MongoDbSettings:ClientsCollectionName"]);

        }

        // 🔹 Get ALL clients (Dashboard)
        public async Task<List<Client>> GetClientsAsync()
        {
            return await _clientsCollection
                .Find(_ => true)
                .ToListAsync();
        }

        // 🔹 Search & Filter
        public async Task<List<Client>> SearchAsync(string? searchTerm, string? priority)
        {
            var filter = Builders<Client>.Filter.Empty;

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                filter &= Builders<Client>.Filter.Or(
                    Builders<Client>.Filter.Regex(c => c.Name, new MongoDB.Bson.BsonRegularExpression(searchTerm, "i")),
                    Builders<Client>.Filter.Regex(c => c.Company, new MongoDB.Bson.BsonRegularExpression(searchTerm, "i")),
                    Builders<Client>.Filter.Regex(c => c.Notes, new MongoDB.Bson.BsonRegularExpression(searchTerm, "i"))
                );
            }

            if (!string.IsNullOrWhiteSpace(priority))
            {
                filter &= Builders<Client>.Filter.Eq(c => c.Priority, priority);
            }

            return await _clientsCollection.Find(filter).ToListAsync();
        }

        // 🔹 Get by ID
        public async Task<Client?> GetAsync(string id)
        {
            return await _clientsCollection
                .Find(c => c.Id == id)
                .FirstOrDefaultAsync();
        }

        // 🔹 Create
        public async Task CreateAsync(Client client)
        {
            await _clientsCollection.InsertOneAsync(client);
        }

        // 🔹 Update
        public async Task UpdateAsync(string id, Client client)
        {
            await _clientsCollection.ReplaceOneAsync(c => c.Id == id, client);
        }

        // 🔹 Delete
        public async Task DeleteAsync(string id)
        {
            await _clientsCollection.DeleteOneAsync(c => c.Id == id);
        }
        public async Task<List<ClientTask>> GetTasksAsync()
    => await _tasks.Find(_ => true).ToListAsync();

        public async Task CreateTaskAsync(ClientTask task)
            => await _tasks.InsertOneAsync(task);

        public async Task UpdateTaskStatusAsync(string id, string status)
        {
            var update = Builders<ClientTask>.Update
                .Set(t => t.Status, status)
                .Set(t => t.UpdatedAt, DateTime.UtcNow);

            await _tasks.UpdateOneAsync(t => t.Id == id, update);
        }

        public async Task DeleteTaskAsync(string id)
            => await _tasks.DeleteOneAsync(t => t.Id == id);

    }
}