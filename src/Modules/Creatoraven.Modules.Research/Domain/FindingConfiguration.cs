using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Creatoraven.Modules.Research.Domain;

public sealed class FindingConfiguration : IEntityTypeConfiguration<Finding>
{
    public void Configure(EntityTypeBuilder<Finding> builder)
    {
        builder.ToTable("finding", "research");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever()
            .HasComment("Uniquely identifies a contextual research conclusion.");

        builder.Property(x => x.KnowledgeNeedId)
            .HasComment("Identifies the business knowledge need interpreted by the finding.");

        builder.Property(x => x.InvestigationId)
            .HasComment("Identifies the investigation that produced the finding.");

        builder.Property(x => x.Statement)
            .HasComment("States the contextual conclusion supported by evaluated evidence.");

        builder.Property(x => x.FindingStatus)
            .HasConversion<string>()
            .HasComment("Indicates whether the finding remains current, challenged, or superseded.");

        builder.Property(x => x.SupersededFindingId)
            .HasComment("Identifies the earlier finding replaced by this conclusion.");

        builder.HasOne<KnowledgeNeed>()
            .WithMany()
            .HasForeignKey(x => x.KnowledgeNeedId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Investigation>()
            .WithMany()
            .HasForeignKey(x => x.InvestigationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Finding>()
            .WithMany()
            .HasForeignKey(x => x.SupersededFindingId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
