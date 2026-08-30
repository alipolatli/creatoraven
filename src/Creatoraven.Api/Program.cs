using Creatoraven.Infrastructure;
using Creatoraven.Infrastructure.Authentication;
using Creatoraven.Infrastructure.Execution.Behaviors;
using Creatoraven.Infrastructure.Execution.Invocation;
using Creatoraven.Modules.Content;
using Creatoraven.Modules.Distribution;
using Creatoraven.Modules.Research;
using Creatoraven.Modules.Ventures;
using Mediator;

namespace Creatoraven.Api;

public static class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddOpenApi();

        builder.Services.AddCreatoravenInfrastructure(
            builder.Configuration,
            CreatoravenModuleAssemblies.All);

        builder.Services.AddMediator(options =>
        {
            options.ServiceLifetime = ServiceLifetime.Scoped;
            options.CachingMode = CachingMode.Eager;
            options.PipelineBehaviors = [typeof(ValidationBehavior<,>)];
            options.Telemetry.EnableTracing = true;
            options.Telemetry.EnableMetrics = true;
        });

        builder.Services.AddVenturesModule();
        builder.Services.AddResearchModule();
        builder.Services.AddContentModule();
        builder.Services.AddDistributionModule();

        var app = builder.Build();

        app.UseAuthentication();

        app.UseCreatoravenInvocationContext();

        app.UseAuthorization();

        app.MapOpenApi();
        
        app.MapCreatoravenAuthenticationEndpoints();

        app.Run();
    }
}
