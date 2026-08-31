using Creatoraven.Infrastructure.Authentication.Features.Login;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace Creatoraven.Infrastructure.Authentication.Features;

public static class AuthenticationEndpoints
{
    public static IEndpointRouteBuilder MapAuthenticationEndpoints(
        this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/v1/auth");

        group.MapLoginEndpoint();

        return endpoints;
    }
}
