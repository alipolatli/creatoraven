using Creatoraven.Infrastructure.Authorization;
using Creatoraven.Infrastructure.Execution.Invocation;
using Creatoraven.Infrastructure.Persistence;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;

namespace Creatoraven.Infrastructure.Authentication.Features.Login;

public static class LoginEndpoint
{
    public static RouteGroupBuilder MapLoginEndpoint(this RouteGroupBuilder group)
    {
        group.MapPost("/login", LoginAsync)
            .AllowAnonymous();

        return group;
    }

    private static async Task<IResult> LoginAsync(
        LoginRequest request,
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        AppDbContext dbContext,
        JwtTokenIssuer tokenIssuer,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Email)
            || string.IsNullOrWhiteSpace(request.Password))
        {
            return Results.Unauthorized();
        }

        var user = await userManager.FindByEmailAsync(request.Email);

        if (user is null)
        {
            return Results.Unauthorized();
        }

        var passwordResult = await signInManager.CheckPasswordSignInAsync(
            user,
            request.Password,
            lockoutOnFailure: true);

        if (!passwordResult.Succeeded)
        {
            return Results.Unauthorized();
        }

        var hasActiveUserSubject = await dbContext.Set<Authorization.AuthorizationSubject>()
            .AnyAsync(
                x => x.Id == user.Id
                    && x.SubjectKind == SubjectKind.User
                    && x.AuthorizationSubjectStatus
                    == AuthorizationSubjectStatus.Active,
                cancellationToken);

        if (!hasActiveUserSubject)
        {
            return Results.Unauthorized();
        }

        var token = tokenIssuer.Issue(user);

        return Results.Ok(
            new LoginResponse(token.Value, token.ExpiresAtUtc));
    }
}
