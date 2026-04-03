using DocFlow.Api.Data;
using DocFlow.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace DocFlow.Api.Services;

public class DocumentService : IDocumentService
{
    private readonly DocFlowDbContext _db;

    public DocumentService(DocFlowDbContext db)
    {
        _db = db;
    }

    public async Task<Document> SubmitAsync(string fileName, string contentType, long fileSizeBytes)
    {
        var doc = new Document
        {
            FileName = fileName,
            ContentType = contentType,
            FileSizeBytes = fileSizeBytes,
            Status = DocumentStatus.Received,
            SubmittedAt = DateTime.UtcNow
        };

        _db.Documents.Add(doc);
        await _db.SaveChangesAsync();
        return doc;
    }

    public async Task<Document?> GetByIdAsync(int id)
    {
        return await _db.Documents.FindAsync(id);
    }

    public async Task<List<Document>> ListAsync()
    {
        return await _db.Documents
            .OrderByDescending(d => d.SubmittedAt)
            .ToListAsync();
    }

    public async Task<ProcessingSummary> GetSummaryAsync(DateTime from, DateTime to)
    {
        var documents = await _db.Documents
            .Where(d => d.SubmittedAt >= from && d.SubmittedAt <= to)
            .ToListAsync();

        return new ProcessingSummary
        {
            From = from,
            To = to,
            TotalDocuments = documents.Count,
            Completed = documents.Count(d => d.Status == DocumentStatus.Completed),
            Failed = documents.Count(d => d.Status == DocumentStatus.Failed),
            InProgress = documents.Count(d => d.Status == DocumentStatus.Processing || d.Status == DocumentStatus.Received),
            ByClassification = documents
                .Where(d => d.Classification != null)
                .GroupBy(d => d.Classification!)
                .ToDictionary(g => g.Key, g => g.Count())
        };
    }
}
