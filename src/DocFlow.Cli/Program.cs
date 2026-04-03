using System.Net.Http.Json;
using System.Text.Json;

var baseUrl = Environment.GetEnvironmentVariable("DOCFLOW_URL") ?? "http://localhost:5035";
var client = new HttpClient { BaseAddress = new Uri(baseUrl) };
var jsonOptions = new JsonSerializerOptions { WriteIndented = true };

if (args.Length == 0)
{
    PrintUsage();
    return;
}

switch (args[0].ToLower())
{
    case "list":
        await ListDocuments();
        break;

    case "get":
        if (args.Length < 2 || !int.TryParse(args[1], out var id))
        {
            Console.Error.WriteLine("Usage: docflow get <id>");
            return;
        }
        await GetDocument(id);
        break;

    case "submit":
        if (args.Length < 2)
        {
            Console.Error.WriteLine("Usage: docflow submit <filename> [content-type] [size-bytes]");
            return;
        }
        var fileName = args[1];
        var contentType = args.Length > 2 ? args[2] : "application/pdf";
        var sizeBytes = args.Length > 3 && long.TryParse(args[3], out var s) ? s : 1024L;
        await SubmitDocument(fileName, contentType, sizeBytes);
        break;

    case "summary":
        await GetSummary(args.Skip(1).ToArray());
        break;

    default:
        Console.Error.WriteLine($"Unknown command: {args[0]}");
        PrintUsage();
        break;
}

async Task ListDocuments()
{
    var response = await client.GetAsync("/api/documents");
    await PrintResponse(response);
}

async Task GetDocument(int id)
{
    var response = await client.GetAsync($"/api/documents/{id}");
    await PrintResponse(response);
}

async Task SubmitDocument(string fileName, string contentType, long sizeBytes)
{
    var body = new { FileName = fileName, ContentType = contentType, FileSizeBytes = sizeBytes };
    var response = await client.PostAsJsonAsync("/api/documents", body);
    await PrintResponse(response);
}

async Task GetSummary(string[] summaryArgs)
{
    string? from = null;
    string? to = null;

    for (int i = 0; i < summaryArgs.Length; i++)
    {
        switch (summaryArgs[i])
        {
            case "--from" when i + 1 < summaryArgs.Length:
                from = summaryArgs[++i];
                break;
            case "--to" when i + 1 < summaryArgs.Length:
                to = summaryArgs[++i];
                break;
        }
    }

    var query = "";
    if (from != null && to != null)
        query = $"?from={from}&to={to}";
    else
    {
        Console.Error.WriteLine("Usage: docflow summary --from <date> --to <date>");
        return;
    }

    var response = await client.GetAsync($"/api/summary{query}");
    await PrintResponse(response);
}

async Task PrintResponse(HttpResponseMessage response)
{
    var json = await response.Content.ReadFromJsonAsync<JsonElement>();
    Console.WriteLine(JsonSerializer.Serialize(json, jsonOptions));
}

void PrintUsage()
{
    Console.WriteLine("""
    DocFlow CLI

    Usage: docflow <command> [options]

    Commands:
      list                                   List all documents
      get <id>                               Get a document by ID
      submit <filename> [type] [size]        Submit a new document
      summary --from <date> --to <date>      Get processing summary

    Examples:
      docflow list
      docflow get 1
      docflow submit invoice-042.pdf
      docflow summary --from 2026-03-01 --to 2026-04-02
    """);
}
