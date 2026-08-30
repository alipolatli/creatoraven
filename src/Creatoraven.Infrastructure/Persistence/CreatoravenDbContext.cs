using Microsoft.EntityFrameworkCore;

namespace Creatoraven.Infrastructure.Persistence;

public sealed class CreatoravenDbContext(
    DbContextOptions<CreatoravenDbContext> options,
    ModuleAssemblyCatalog moduleAssemblies)
    : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        foreach (var assembly in moduleAssemblies.Assemblies)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(assembly);
        }
    }
}
