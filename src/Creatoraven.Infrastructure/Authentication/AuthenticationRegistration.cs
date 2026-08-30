using Creatoraven.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace Creatoraven.Infrastructure.Authentication;

public static class AuthenticationRegistration
{
    public static IServiceCollection AddCreatoravenAuthentication(this IServiceCollection services)
    {
        // Required by MapIdentityApi's own [Authorize]-protected account-management
        // endpoints (/auth/manage/*) and by the thin logout adapter below. This is
        // built-in ASP.NET Core Authorization plumbing, not Creatoraven business
        // authorization (Permission/Role/Boundary remain unimplemented).
        services.AddAuthorization();

        // AddIdentityApiEndpoints already includes SignInManager and the default
        // token providers (Default/Email/Phone/Authenticator) and configures the
        // Identity.Bearer + Identity.Application (cookie) schemes under the
        // composite "Identity.BearerAndApplication" default scheme, so chaining
        // AddDefaultTokenProviders()/AddSignInManager() again would be redundant.
        services
            .AddIdentityApiEndpoints<ApplicationUser>()
            .AddEntityFrameworkStores<AppDbContext>();

        return services;
    }
}
