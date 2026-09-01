namespace Creatoraven.Modules.Research.Domain;

public sealed class Investigation
{
    public Guid Id { get; set; }

    public Guid KnowledgeNeedId { get; set; }

    public required string Objective { get; set; }

    public InvestigationStatus InvestigationStatus { get; set; } = InvestigationStatus.Planned;

    public KnowledgeNeedOutcome? KnowledgeNeedOutcome { get; set; }

    public DateTimeOffset? StartedAt { get; set; }

    public DateTimeOffset? CompletedAt { get; set; }
}
