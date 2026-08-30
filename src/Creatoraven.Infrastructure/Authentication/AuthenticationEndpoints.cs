using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Routing;

namespace Creatoraven.Infrastructure.Authentication;

public static class AuthenticationEndpoints
{
    public static IEndpointRouteBuilder MapAuthenticationEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/auth");

        // Built-in .NET 10 Identity API endpoints (verified): POST register, POST
        // login (?useCookies=true|useSessionCookies=true selects the
        // Identity.Application cookie instead of a bearer AccessTokenResponse),
        // POST refresh, GET confirmEmail, POST resendConfirmationEmail,
        // POST forgotPassword, POST resetPassword, POST manage/2fa,
        // GET/POST manage/info. No custom handler code.
        group.MapIdentityApi<ApplicationUser>();

        // MapIdentityApi does not include a logout endpoint. This is the minimum
        // framework-recommended adapter: it only calls the built-in
        // SignInManager.SignOutAsync(), which clears the Identity.Application
        // cookie. Verified end-to-end: after calling this, the previously issued
        // cookie no longer authenticates subsequent requests.
        group.MapPost("/logout", async (SignInManager<ApplicationUser> signInManager) =>
        {
            await signInManager.SignOutAsync();
            return Results.Ok();
        }).RequireAuthorization();

        return endpoints;
    }
}