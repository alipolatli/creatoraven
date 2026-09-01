namespace Creatoraven.Modules.Research.Domain;

public sealed class KnowledgeNeed
{
    public Guid Id { get; set; }

    public Guid VentureId { get; set; }

    public Guid? ContentProgramId { get; set; }

    public required string Objective { get; set; }

    public TimeSpan? MaximumKnowledgeAge { get; set; }

    public KnowledgeNeedStatus KnowledgeNeedStatus { get; set; } = KnowledgeNeedStatus.Active;
}