using Creatoraven.Infrastructure;
using Creatoraven.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Creatoraven.Api;

public sealed class AppDbContextFactory
    : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = configuration.GetConnectionString("Creatoraven")
            ?? throw new InvalidOperationException("Connection string 'Creatoraven' was not found.");

        var options = new DbContextOptionsBuilder<AppDbContext>();
        InfrastructureRegistration.ConfigureCreatoravenDatabase(options, connectionString);

        return new AppDbContext(
            options.Options,
            new ModuleAssemblyCatalog(CreatoravenModuleAssemblies.All));
    }
}
