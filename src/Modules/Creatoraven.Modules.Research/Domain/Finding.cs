namespace Creatoraven.Modules.Research.Domain;

public sealed class Finding
{
    public Guid Id { get; set; }

    public Guid KnowledgeNeedId { get; set; }

    public Guid InvestigationId { get; set; }

    public required string Statement { get; set; }

    public FindingStatus FindingStatus { get; set; } = FindingStatus.Current;

    public Guid? SupersededFindingId { get; set; }

    public List<FindingEvidence> Evidences { get; set; } = [];
}
