using DocFlow.Api.Models;
using DocFlow.Api.Services;

namespace DocFlow.Api.Endpoints;

public static class DocumentEndpoints
{
    public static void MapDocumentEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/documents");

        group.MapPost("/", async (SubmitDocumentRequest request, IDocumentService service) =>
        {
            if (string.IsNullOrWhiteSpace(request.FileName))
                return Results.BadRequest(new ApiError
                {
                    Code = "INVALID_REQUEST",
                    Message = "FileName is required.",
                    Details = "Provide a non-empty file name."
                });

            var doc = await service.SubmitAsync(request.FileName, request.ContentType ?? "application/octet-stream", request.FileSizeBytes);
            return Results.Created($"/api/documents/{doc.Id}", doc);
        });

        group.MapGet("/", async (IDocumentService service) =>
        {
            var docs = await service.ListAsync();
            return Results.Ok(docs);
        });

        group.MapGet("/{id:int}", async (int id, IDocumentService service) =>
        {
            var doc = await service.GetByIdAsync(id);
            return doc is not null
                ? Results.Ok(doc)
                : Results.NotFound(new ApiError
                {
                    Code = "NOT_FOUND",
                    Message = $"Document {id} not found."
                });
        });
    }
}

public record SubmitDocumentRequest(string FileName, string? ContentType, long FileSizeBytes);
