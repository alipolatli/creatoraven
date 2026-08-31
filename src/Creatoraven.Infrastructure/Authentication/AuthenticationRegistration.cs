using System.Text;
using Creatoraven.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Creatoraven.Infrastructure.Authentication;

public static class AuthenticationRegistration
{
    public static IServiceCollection AddCreatoravenAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetRequiredSection(JwtOptions.SectionName))
            .Validate(x => !string.IsNullOrWhiteSpace(x.Issuer), "JWT issuer is required.")
            .Validate(x => !string.IsNullOrWhiteSpace(x.Audience), "JWT audience is required.")
            .Validate(
                x => !string.IsNullOrWhiteSpace(x.SigningKey)
                    && Encoding.UTF8.GetByteCount(x.SigningKey) >= 32,
                "JWT signing key must be at least 256 bits.")
            .Validate(
                x => x.AccessTokenLifetime > TimeSpan.Zero,
                "JWT access token lifetime must be positive.")
            .ValidateOnStart();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer();

        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>>((options, jwtOptions) =>
            {
                var jwt = jwtOptions.Value;

                options.MapInboundClaims = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwt.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwt.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwt.SigningKey)),
                    ValidateLifetime = true,
                    NameClaimType = System.Security.Claims.ClaimTypes.NameIdentifier
                };
            });

        services.AddAuthorization();

        services.AddIdentityCore<ApplicationUser>(x =>
            {
                x.User.RequireUniqueEmail = true;
            })
            .AddSignInManager()
            .AddEntityFrameworkStores<AppDbContext>();

        services.AddSingleton<JwtTokenIssuer>();

        return services;
    }
}
