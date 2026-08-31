using System.Reflection;
using Creatoraven.Infrastructure.Authentication;
using Creatoraven.Infrastructure.Execution;
using Creatoraven.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Creatoraven.Infrastructure;

public static class InfrastructureRegistration
{
    public static IServiceCollection AddCreatoravenInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        IReadOnlyCollection<Assembly> moduleAssemblies)
    {
        var connectionString = configuration.GetConnectionString("Creatoraven")
            ?? throw new InvalidOperationException("Connection string 'Creatoraven' was not found.");

        services.AddSingleton(new ModuleAssemblyCatalog(moduleAssemblies));
        services.AddApplicationExecution(moduleAssemblies);

        services.AddDbContext<AppDbContext>(x =>
            ConfigureCreatoravenDatabase(x, connectionString));
        services.AddCreatoravenAuthentication(configuration);

        return services;
    }

    public static void ConfigureCreatoravenDatabase(
        DbContextOptionsBuilder options,
        string connectionString)
    {
        options.UseNpgsql(connectionString)
            .UseSnakeCaseNamingConvention();
    }
}
