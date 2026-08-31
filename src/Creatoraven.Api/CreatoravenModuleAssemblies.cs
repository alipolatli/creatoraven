using System.Reflection;
using Creatoraven.Modules.Content;
using Creatoraven.Modules.Distribution;
using Creatoraven.Modules.Research;
using Creatoraven.Modules.Ventures;

namespace Creatoraven.Api;

internal static class CreatoravenModuleAssemblies
{
    public static IReadOnlyCollection<Assembly> All { get; } =
    [
        typeof(VenturesRegistration).Assembly,
        typeof(ResearchModule).Assembly,
        typeof(ContentModule).Assembly,
        typeof(DistributionModule).Assembly
    ];
}
