using System.Security.Claims;
using Creatoraven.Infrastructure.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;

namespace Creatoraven.Infrastructure.Execution.Invocation;

public sealed class HttpInvocationContextMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(
        HttpContext httpContext,
        InvocationContextAccessor invocationContextAccessor,
        UserManager<ApplicationUser> userManager)
    {
        var subject = ResolveSubject(httpContext.User, userManager);

        invocationContextAccessor.Initialize(
            new InvocationContext
            {
                Trigger = InvocationContext.InvocationTrigger.Http,
                Subject = subject
            });

        await next(httpContext);
    }

    private static InvocationContext.AuthorizationSubject? ResolveSubject(
        ClaimsPrincipal principal,
        UserManager<ApplicationUser> userManager)
    {
        if (principal.Identity?.IsAuthenticated != true)
        {
            return null;
        }

        var userId = userManager.GetUserId(principal);

        return Guid.TryParse(userId, out var id) && id != Guid.Empty
            ? new InvocationContext.AuthorizationSubject
            {
                Id = id,
                Kind = InvocationContext.AuthorizationSubjectKind.User
            }
            : null;
    }
}

public static class HttpInvocationContextMiddlewareExtensions
{
    public static IApplicationBuilder UseCreatoravenInvocationContext(
        this IApplicationBuilder app)
    {
        return app.UseMiddleware<HttpInvocationContextMiddleware>();
    }
}
