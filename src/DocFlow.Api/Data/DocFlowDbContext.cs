using DocFlow.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace DocFlow.Api.Data;

public class DocFlowDbContext : DbContext
{
    public DocFlowDbContext(DbContextOptions<DocFlowDbContext> options) : base(options) { }

    public DbSet<Document> Documents => Set<Document>();
}
