using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AiClientManager.Models.ViewModels
{
    public class ReportsViewModel
    {
        public List<ReportTemplate> AvailableReports { get; set; } = new();
        public List<GeneratedReport> RecentReports { get; set; } = new();
    }

    public class ReportTemplate
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Icon { get; set; } = "file-alt";
        public string Category { get; set; } = string.Empty;
    }

    public class GeneratedReport
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonElement("reportId")]
        public string ReportId { get; set; } = string.Empty;

        [BsonElement("title")]
        public string Title { get; set; } = string.Empty;

        [BsonElement("generatedAt")]
        public DateTime GeneratedAt { get; set; } = DateTime.Now;

        [BsonElement("status")]
        public string Status { get; set; } = "Completed"; // Pending, Processing, Completed, Failed

        [BsonElement("generatedBy")]
        public string? GeneratedBy { get; set; }

        [BsonElement("fileUrl")]
        public string? FileUrl { get; set; }

        [BsonElement("parameters")]
        public Dictionary<string, string>? Parameters { get; set; }
    }

    public class ReportData
    {
        public string ReportId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public DateTime GeneratedAt { get; set; }
        public Dictionary<string, object> Data { get; set; } = new();
        public List<ChartData> Charts { get; set; } = new();
        public List<TableData> Tables { get; set; } = new();
    }

    public class ChartData
    {
        public string Title { get; set; } = string.Empty;
        public string Type { get; set; } = "line"; // line, bar, pie, doughnut
        public List<string> Labels { get; set; } = new();
        public List<DatasetInfo> Datasets { get; set; } = new();
    }

    public class DatasetInfo
    {
        public string Label { get; set; } = string.Empty;
        public List<double> Data { get; set; } = new();
        public string BackgroundColor { get; set; } = "#2563eb";
        public string BorderColor { get; set; } = "#2563eb";
    }

    public class TableData
    {
        public string Title { get; set; } = string.Empty;
        public List<string> Headers { get; set; } = new();
        public List<List<string>> Rows { get; set; } = new();
    }
}
