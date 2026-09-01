namespace Creatoraven.Modules.Research;

public sealed class FindingEvidence
{
    public Guid FindingId { get; set; }

    public Guid EvidenceId { get; set; }

    public FindingEvidenceRole FindingEvidenceRole { get; set; }
}

public enum FindingEvidenceRole
{
    Supports,
    Contradicts
}
