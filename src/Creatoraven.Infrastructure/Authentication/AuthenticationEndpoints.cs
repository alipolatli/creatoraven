using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Routing;

namespace Creatoraven.Infrastructure.Authentication;

public static class AuthenticationEndpoints
{
    public static IEndpointRouteBuilder MapCreatoravenAuthenticationEndpoints(
        this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/auth");

        group.MapIdentityApi<ApplicationUser>();

        group.MapPost(
                "/logout",
                async (SignInManager<ApplicationUser> signInManager) =>
                {
                    await signInManager.SignOutAsync();
                    return Results.NoContent();
                })
            .RequireAuthorization();

        return endpoints;
    }
}
