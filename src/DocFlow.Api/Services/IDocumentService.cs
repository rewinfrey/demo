using DocFlow.Api.Models;

namespace DocFlow.Api.Services;

public interface IDocumentService
{
    Task<Document> SubmitAsync(string fileName, string contentType, long fileSizeBytes);
    Task<Document?> GetByIdAsync(int id);
    Task<List<Document>> ListAsync();
    Task<ProcessingSummary> GetSummaryAsync(DateTime from, DateTime to);
}
