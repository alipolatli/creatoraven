using Creatoraven.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace Creatoraven.Infrastructure.Authentication;

public static class AuthenticationRegistration
{
    public static IServiceCollection AddCreatoravenAuthentication(
        this IServiceCollection services)
    {
        services.AddAuthorization();

        services.AddIdentityApiEndpoints<ApplicationUser>()
            .AddEntityFrameworkStores<AppDbContext>();

        return services;
    }
}
