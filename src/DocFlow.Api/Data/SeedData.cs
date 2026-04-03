using DocFlow.Api.Models;

namespace DocFlow.Api.Data;

public static class SeedData
{
    public static void Initialize(DocFlowDbContext context)
    {
        if (context.Documents.Any())
            return;

        var now = DateTime.UtcNow;
        var classifications = new[] { "Invoice", "Contract", "Report", "Correspondence" };
        var statuses = new[] { DocumentStatus.Completed, DocumentStatus.Failed, DocumentStatus.Processing };
        var random = new Random(42);

        var documents = new List<Document>();

        // Generate 60 days of documents so summary queries have meaningful data
        for (int daysAgo = 0; daysAgo < 60; daysAgo++)
        {
            var date = now.AddDays(-daysAgo);
            int count = random.Next(2, 6);

            for (int i = 0; i < count; i++)
            {
                var status = daysAgo == 0 && i == 0
                    ? DocumentStatus.Processing
                    : statuses[random.Next(statuses.Length)];

                var classification = status == DocumentStatus.Processing
                    ? null
                    : classifications[random.Next(classifications.Length)];

                documents.Add(new Document
                {
                    FileName = $"doc-{daysAgo:D3}-{i}.pdf",
                    ContentType = "application/pdf",
                    FileSizeBytes = random.Next(10_000, 5_000_000),
                    Status = status,
                    Classification = classification,
                    SubmittedAt = date,
                    ProcessedAt = status == DocumentStatus.Processing ? null : date.AddMinutes(random.Next(1, 30))
                });
            }
        }

        context.Documents.AddRange(documents);
        context.SaveChanges();
    }
}
