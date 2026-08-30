using System.Reflection;
using Creatoraven.Infrastructure.Execution.Invocation;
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

        services.AddInvocationContext();

        return services;
    }
}
