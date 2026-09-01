using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Creatoraven.Modules.Research.Domain;

public sealed class SourceConfiguration : IEntityTypeConfiguration<Source>
{
    public void Configure(EntityTypeBuilder<Source> builder)
    {
        builder.ToTable("source", "research");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever()
            .HasComment("Uniquely identifies the reusable external source.");

        builder.Property(x => x.PrimaryLocator)
            .HasComment("Provides the primary location used to access the source.");

        builder.Property(x => x.Title)
            .HasComment("Provides a human-readable title for the source.");

        builder.Property(x => x.Publisher)
            .HasComment("Identifies the organization or author responsible for the source.");
    }
}
