using Creatoraven.Api.Modules.Ventures;
using Creatoraven.Api.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Creatoraven.Api;

public static class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        var connectionString = builder.Configuration.GetConnectionString("Creatoraven")
            ?? throw new InvalidOperationException("Connection string 'Creatoraven' was not found.");

        builder.Services.AddOpenApi();

        builder.Services.AddDbContext<CreatoravenDbContext>(x =>
            x.UseNpgsql(connectionString)
                .UseSnakeCaseNamingConvention());

        builder.Services.AddVenturesModule();

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        app.Run();
    }
}