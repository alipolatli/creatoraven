using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Creatoraven.Infrastructure.Execution;

public static class ExecutionRegistration
{
    public static IServiceCollection AddApplicationExecution(
        this IServiceCollection services,
        IEnumerable<Assembly> moduleAssemblies)
    {
        services.AddValidatorsFromAssemblies(
            moduleAssemblies,
            ServiceLifetime.Scoped,
            includeInternalTypes: true);

        return services;
    }
}
