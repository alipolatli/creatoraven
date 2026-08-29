using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Creatoraven.Api.Modules.Ventures;

public sealed class ContentProgramConfiguration : IEntityTypeConfiguration<ContentProgram>
{
    public void Configure(EntityTypeBuilder<ContentProgram> builder)
    {
        builder.ToTable(
            "content_program",
            "ventures",
            table => table.HasCheckConstraint(
                "ck_content_program_status",
                "\"status\" IN ('Draft', 'Active', 'Paused', 'Closed')"));

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .HasMaxLength(200);

        builder.Property(x => x.Status)
            .HasConversion<string>();

        builder.HasOne<Venture>()
            .WithMany()
            .HasForeignKey(x => x.VentureId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
