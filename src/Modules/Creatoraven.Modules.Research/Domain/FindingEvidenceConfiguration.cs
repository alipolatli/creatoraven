using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Creatoraven.Modules.Research.Domain;

public sealed class FindingEvidenceConfiguration
    : IEntityTypeConfiguration<FindingEvidence>
{
    public void Configure(EntityTypeBuilder<FindingEvidence> builder)
    {
        builder.ToTable("finding_evidence", "research");

        builder.HasKey(x => new { x.FindingId, x.EvidenceId });

        builder.Property(x => x.FindingId)
            .HasComment("Identifies the contextual finding evaluated against the evidence.");

        builder.Property(x => x.EvidenceId)
            .HasComment("Identifies the source-grounded evidence evaluated for the finding.");

        builder.Property(x => x.FindingEvidenceRole)
            .HasConversion<string>()
            .HasComment("Indicates whether the evidence supports or contradicts the finding.");

        builder.HasOne<Finding>()
            .WithMany(x => x.Evidences)
            .HasForeignKey(x => x.FindingId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Evidence>()
            .WithMany()
            .HasForeignKey(x => x.EvidenceId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
