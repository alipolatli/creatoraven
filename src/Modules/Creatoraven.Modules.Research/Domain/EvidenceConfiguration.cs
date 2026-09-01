using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Creatoraven.Modules.Research.Domain;

public sealed class EvidenceConfiguration : IEntityTypeConfiguration<Evidence>
{
    public void Configure(EntityTypeBuilder<Evidence> builder)
    {
        builder.ToTable("evidence", "research");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever()
            .HasComment("Uniquely identifies an atomic source-grounded statement.");

        builder.Property(x => x.SourceSnapshotId)
            .HasComment("Identifies the exact source snapshot supporting the evidence.");

        builder.Property(x => x.InvestigationId)
            .HasComment("Identifies the investigation that produced the evidence.");

        builder.Property(x => x.Statement)
            .HasComment("States the atomic information supported by the source snapshot.");

        var sourceLocation = builder.ComplexProperty(x => x.SourceLocation);

        sourceLocation.Property(x => x.SourceLocationKind)
            .HasConversion<string>()
            .HasComment("Describes how the supporting location is identified within the snapshot.");

        sourceLocation.Property(x => x.Locator)
            .HasComment("Identifies the supporting selector, section, or page when applicable.");

        builder.HasOne<SourceSnapshot>()
            .WithMany()
            .HasForeignKey(x => x.SourceSnapshotId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Investigation>()
            .WithMany()
            .HasForeignKey(x => x.InvestigationId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
