using System.Net;
using System.Net.Http.Json;
using DocFlow.Api.Models;

namespace DocFlow.Api.Tests;

public class SummaryEndpointTests : IClassFixture<DocFlowApiFactory>
{
    private readonly HttpClient _client;

    public SummaryEndpointTests(DocFlowApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetSummary_WithValidDateRange_ReturnsSummary()
    {
        var from = DateTime.UtcNow.AddDays(-30).ToString("O");
        var to = DateTime.UtcNow.ToString("O");

        var response = await _client.GetAsync($"/api/summary?from={from}&to={to}");

        response.EnsureSuccessStatusCode();
        var summary = await response.Content.ReadFromJsonAsync<ProcessingSummary>();
        Assert.NotNull(summary);
        Assert.True(summary.TotalDocuments > 0);
    }

    [Fact]
    public async Task GetSummary_WithMissingDates_Returns400()
    {
        var response = await _client.GetAsync("/api/summary");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetSummary_WithInvertedRange_Returns400()
    {
        var from = DateTime.UtcNow.ToString("O");
        var to = DateTime.UtcNow.AddDays(-30).ToString("O");

        var response = await _client.GetAsync($"/api/summary?from={from}&to={to}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
