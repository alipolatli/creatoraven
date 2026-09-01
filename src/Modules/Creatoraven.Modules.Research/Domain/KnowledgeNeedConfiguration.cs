using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Creatoraven.Modules.Research.Domain;

public sealed class KnowledgeNeedConfiguration : IEntityTypeConfiguration<KnowledgeNeed>
{
    public void Configure(EntityTypeBuilder<KnowledgeNeed> builder)
    {
        builder.ToTable("knowledge_need", "research");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever()
            .HasComment("Uniquely identifies the business knowledge need.");

        builder.Property(x => x.VentureId)
            .HasComment("Identifies the venture whose business context requires the knowledge.");

        builder.Property(x => x.ContentProgramId)
            .HasComment("Identifies the content program that optionally narrows the knowledge context.");

        builder.Property(x => x.Objective)
            .HasComment("Describes the information required and its intended business purpose.");

        builder.Property(x => x.MaximumKnowledgeAge)
            .HasComment("Defines how old supporting knowledge may be before reassessment is required.");

        builder.Property(x => x.KnowledgeNeedStatus)
            .HasConversion<string>()
            .HasComment("Indicates whether the knowledge need remains actively maintained.");
    }
}
