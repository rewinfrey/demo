using DocFlow.Api.Models;
using DocFlow.Api.Services;

namespace DocFlow.Api.Endpoints;

public static class SummaryEndpoints
{
    public static void MapSummaryEndpoints(this WebApplication app)
    {
        app.MapGet("/api/summary", async (DateTime? from, DateTime? to, IDocumentService service) =>
        {
            if (from is null || to is null)
            {
                return Results.BadRequest(new ApiError
                {
                    Code = "INVALID_DATE_RANGE",
                    Message = "Both 'from' and 'to' query parameters are required.",
                    Details = "Provide dates in ISO 8601 format, e.g. ?from=2026-01-01&to=2026-01-31"
                });
            }

            if (from > to)
            {
                return Results.BadRequest(new ApiError
                {
                    Code = "INVALID_DATE_RANGE",
                    Message = "'from' must be before or equal to 'to'."
                });
            }

            var summary = await service.GetSummaryAsync(from.Value, to.Value);
            return Results.Ok(summary);
        });
    }
}
