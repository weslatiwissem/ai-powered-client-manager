using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AiClientManager.Models.ViewModels
{

    public class TasksViewModel
    {
        public List<ClientTask> Tasks { get; set; } = new();
        public int TotalTasks { get; set; }
        public int PendingTasks { get; set; }
        public int InProgressTasks { get; set; }
        public int CompletedTasks { get; set; }
    }

    public class ClientTask
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonElement("title")]
        public string Title { get; set; } = string.Empty;

        [BsonElement("description")]
        public string? Description { get; set; }

        [BsonElement("clientId")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? ClientId { get; set; }

        [BsonElement("clientName")]
        public string? ClientName { get; set; }

        [BsonElement("status")]
        public string Status { get; set; } = "Pending"; // Pending, In Progress, Completed

        [BsonElement("priority")]
        public string Priority { get; set; } = "Medium"; // High, Medium, Low

        [BsonElement("dueDate")]
        public DateTime DueDate { get; set; }

        [BsonElement("createdAt")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [BsonElement("updatedAt")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        [BsonElement("assignedTo")]
        public string? AssignedTo { get; set; }

        [BsonElement("tags")]
        public List<string>? Tags { get; set; }

        [BsonElement("notes")]
        public string? Notes { get; set; }
    }

    public class CreateTaskViewModel
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? ClientId { get; set; }
        public string Priority { get; set; } = "Medium";
        public DateTime DueDate { get; set; } = DateTime.Now.AddDays(7);
        public string? AssignedTo { get; set; }
        public List<string>? Tags { get; set; }
    }
}
