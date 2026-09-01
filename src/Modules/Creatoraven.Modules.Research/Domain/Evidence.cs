namespace Creatoraven.Modules.Research.Domain;

public sealed class Evidence
{
    public Guid Id { get; set; }

    public Guid SourceSnapshotId { get; set; }

    public Guid InvestigationId { get; set; }

    public required string Statement { get; set; }

    public required SourceLocation SourceLocation { get; set; }
}
