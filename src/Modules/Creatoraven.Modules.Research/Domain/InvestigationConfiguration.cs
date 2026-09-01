using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Creatoraven.Modules.Research.Domain;

public sealed class InvestigationConfiguration : IEntityTypeConfiguration<Investigation>
{
    public void Configure(EntityTypeBuilder<Investigation> builder)
    {
        builder.ToTable("investigation", "research");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever()
            .HasComment("Uniquely identifies the finite research activity.");

        builder.Property(x => x.KnowledgeNeedId)
            .HasComment("Identifies the knowledge need addressed by the investigation.");

        builder.Property(x => x.Objective)
            .HasComment("Describes the specific research objective pursued by the investigation.");

        builder.Property(x => x.InvestigationStatus)
            .HasConversion<string>()
            .HasComment("Represents the current lifecycle state of the investigation.");

        builder.Property(x => x.KnowledgeNeedOutcome)
            .HasConversion<string>()
            .HasComment("Summarizes how fully the investigation answered its knowledge need.");

        builder.Property(x => x.StartedAt)
            .HasComment("Records when active research began.");

        builder.Property(x => x.CompletedAt)
            .HasComment("Records when the investigation reached a terminal state.");

        builder.HasOne<KnowledgeNeed>()
            .WithMany()
            .HasForeignKey(x => x.KnowledgeNeedId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
