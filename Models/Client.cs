using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AiClientManager.Models
{
    public class Client
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Company { get; set; } = string.Empty;

        public string Notes { get; set; } = string.Empty;
        public string? CV { get; set; }

        // AI-generated fields
        public string Priority { get; set; } = "Medium";
        public string Summary { get; set; } = string.Empty;
        public List<string> Keywords { get; set; } = new();

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
