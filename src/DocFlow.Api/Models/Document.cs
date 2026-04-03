namespace DocFlow.Api.Models;

public class Document
{
    public int Id { get; set; }
    public required string FileName { get; set; }
    public required string ContentType { get; set; }
    public long FileSizeBytes { get; set; }
    public DocumentStatus Status { get; set; } = DocumentStatus.Received;
    public string? Classification { get; set; }
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ProcessedAt { get; set; }
}

public enum DocumentStatus
{
    Received,
    Processing,
    Classified,
    Completed,
    Failed
}
