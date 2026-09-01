using Creatoraven.Infrastructure.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Creatoraven.Modules.Research.Domain;

public sealed class SourceSnapshotConfiguration : IEntityTypeConfiguration<SourceSnapshot>
{
    public void Configure(EntityTypeBuilder<SourceSnapshot> builder)
    {
        builder.ToTable("source_snapshot", "research");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever()
            .HasComment("Uniquely identifies an immutable observation of a source.");

        builder.Property(x => x.SourceId)
            .HasComment("Identifies the reusable source captured by this snapshot.");

        builder.Property(x => x.ObservedAt)
            .HasComment("Records when Creatoraven observed the source content.");

        builder.Property(x => x.SourcePublishedOrUpdatedAt)
            .HasComment("Records when the source reports that its content was published or updated.");

        builder.Property(x => x.ContentHash)
            .HasComment("Identifies the exact captured content for integrity and duplicate detection.");

        builder.ComplexProperty(
            x => x.FileReference,
            x => x.ConfigureFileReference("file_reference"));

        builder.Property(x => x.ContentType)
            .HasComment("Describes the media type of the captured source content.");

        builder.HasOne<Source>()
            .WithMany()
            .HasForeignKey(x => x.SourceId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
