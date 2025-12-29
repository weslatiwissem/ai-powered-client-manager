using MongoDB.Driver;
using AiClientManager.Models;

namespace AiClientManager.Services
{
    public class MongoDbService
    {
        private readonly IMongoCollection<Client> _clients;

        public MongoDbService(IConfiguration config)
        {
            var client = new MongoClient(
                config["MongoDbSettings:ConnectionString"]);

            var database = client.GetDatabase(
                config["MongoDbSettings:DatabaseName"]);

            _clients = database.GetCollection<Client>(
                config["MongoDbSettings:ClientsCollectionName"]);
        }

        public async Task<List<Client>> GetAsync() =>
            await _clients.Find(_ => true).ToListAsync();

        public async Task<Client?> GetAsync(string id) =>
            await _clients.Find(c => c.Id == id).FirstOrDefaultAsync();

        public async Task CreateAsync(Client client) =>
            await _clients.InsertOneAsync(client);

        public async Task UpdateAsync(string id, Client updatedClient) =>
            await _clients.ReplaceOneAsync(c => c.Id == id, updatedClient);

        public async Task DeleteAsync(string id) =>
            await _clients.DeleteOneAsync(c => c.Id == id);

        public async Task<List<Client>> SearchAsync(string? searchTerm, string? priority)
        {
            var filterBuilder = Builders<Client>.Filter;
            var filter = filterBuilder.Empty;

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                filter &= filterBuilder.Or(
                    filterBuilder.Regex(c => c.Name, new MongoDB.Bson.BsonRegularExpression(searchTerm, "i")),
                    filterBuilder.Regex(c => c.Company, new MongoDB.Bson.BsonRegularExpression(searchTerm, "i")),
                    filterBuilder.Regex(c => c.Notes, new MongoDB.Bson.BsonRegularExpression(searchTerm, "i"))
                );
            }

            if (!string.IsNullOrWhiteSpace(priority))
            {
                filter &= filterBuilder.Eq(c => c.Priority, priority);
            }

            return await _clients.Find(filter).ToListAsync();
        }

    }
    
}
