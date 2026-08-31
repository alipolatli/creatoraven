namespace Creatoraven.Infrastructure.Authorization;

public sealed class Workload
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public required string Name { get; set; }
}
