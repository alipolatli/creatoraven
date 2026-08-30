using System.Reflection;

namespace Creatoraven.Infrastructure.Persistence;

public sealed class ModuleAssemblyCatalog(IEnumerable<Assembly> assemblies)
{
    public IReadOnlyList<Assembly> Assemblies { get; } = assemblies
        .Distinct()
        .ToArray();
}
