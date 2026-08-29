using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Creatoraven.Api.Modules.Ventures;

public sealed class VentureConfiguration : IEntityTypeConfiguration<Venture>
{
    public void Configure(EntityTypeBuilder<Venture> builder)
    {
        builder.ToTable(
            "venture",
            "ventures",
            table => table.HasCheckConstraint(
                "ck_venture_status",
                "\"status\" IN ('Draft', 'Active', 'Paused', 'Closed')"));

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .HasMaxLength(200);

        builder.Property(x => x.Status)
            .HasConversion<string>();
    }
}
