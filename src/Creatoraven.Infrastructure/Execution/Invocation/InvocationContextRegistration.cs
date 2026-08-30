using Microsoft.Extensions.DependencyInjection;

namespace Creatoraven.Infrastructure.Execution.Invocation;

public static class InvocationContextRegistration
{
    public static IServiceCollection AddInvocationContext(this IServiceCollection services)
    {
        services.AddScoped<InvocationContextAccessor>();
        
        services.AddScoped<IInvocationContextAccessor>(
            sp => sp.GetRequiredService<InvocationContextAccessor>());

        return services;
    }
}
