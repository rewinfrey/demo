using DocFlow.Api.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DocFlow.Api.Tests;

public class DocFlowApiFactory : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _connection;

    public DocFlowApiFactory()
    {
        // Keep one connection open for the lifetime of the factory so the
        // in-memory database is shared across all scopes and is not dropped.
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Remove the existing DbContext registration
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<DocFlowDbContext>));
            if (descriptor != null)
                services.Remove(descriptor);

            // Re-register using the shared open connection
            services.AddDbContext<DocFlowDbContext>(options =>
                options.UseSqlite(_connection));
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        _connection.Dispose();
    }
}
