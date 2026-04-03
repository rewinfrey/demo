using System.Net;
using System.Net.Http.Json;
using DocFlow.Api.Models;

namespace DocFlow.Api.Tests;

public class DocumentEndpointTests : IClassFixture<DocFlowApiFactory>
{
    private readonly HttpClient _client;

    public DocumentEndpointTests(DocFlowApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task ListDocuments_ReturnsSeededData()
    {
        var response = await _client.GetAsync("/api/documents");

        response.EnsureSuccessStatusCode();
        var docs = await response.Content.ReadFromJsonAsync<List<Document>>();
        Assert.NotNull(docs);
        Assert.NotEmpty(docs);
    }

    [Fact]
    public async Task GetDocument_WithValidId_ReturnsDocument()
    {
        var response = await _client.GetAsync("/api/documents/1");

        response.EnsureSuccessStatusCode();
        var doc = await response.Content.ReadFromJsonAsync<Document>();
        Assert.NotNull(doc);
        Assert.Equal(1, doc.Id);
    }

    [Fact]
    public async Task GetDocument_WithInvalidId_Returns404()
    {
        var response = await _client.GetAsync("/api/documents/99999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task SubmitDocument_WithValidRequest_Returns201()
    {
        var request = new { FileName = "test.pdf", ContentType = "application/pdf", FileSizeBytes = 1024 };

        var response = await _client.PostAsJsonAsync("/api/documents", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var doc = await response.Content.ReadFromJsonAsync<Document>();
        Assert.NotNull(doc);
        Assert.Equal("test.pdf", doc.FileName);
        Assert.Equal(DocumentStatus.Received, doc.Status);
    }

    [Fact]
    public async Task SubmitDocument_WithEmptyFileName_Returns400()
    {
        var request = new { FileName = "", ContentType = "application/pdf", FileSizeBytes = 1024 };

        var response = await _client.PostAsJsonAsync("/api/documents", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
