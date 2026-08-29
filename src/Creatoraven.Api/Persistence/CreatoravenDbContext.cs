using Creatoraven.Api.Modules.Ventures;
using Microsoft.EntityFrameworkCore;

namespace Creatoraven.Api.Persistence;

public sealed class CreatoravenDbContext(DbContextOptions<CreatoravenDbContext> options)
    : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new VentureConfiguration());
        modelBuilder.ApplyConfiguration(new ContentProgramConfiguration());
    }
}
