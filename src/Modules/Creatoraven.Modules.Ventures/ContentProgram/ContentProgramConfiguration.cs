using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VentureEntity = Creatoraven.Modules.Ventures.Venture.Venture;

namespace Creatoraven.Modules.Ventures.ContentProgram;

public sealed class ContentProgramConfiguration : IEntityTypeConfiguration<ContentProgram>
{
    public void Configure(EntityTypeBuilder<ContentProgram> builder)
    {
        builder.ToTable("content_program", "ventures");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasComment("Uniquely identifies the content program.");

        builder.Property(x => x.VentureId)
            .HasComment("Identifies the venture that owns this content program.");

        builder.Property(x => x.Name)
            .HasMaxLength(200)
            .HasComment("Human-readable name of the content program.");

        builder.Property(x => x.Purpose)
            .HasComment("Explains the recurring production purpose of the content program.");

        builder.Property(x => x.Audience)
            .HasComment("Describes the target audience specific to the content program.");

        builder.Property(x => x.EditorialDirection)
            .HasComment("Guides the editorial approach used across the content program.");

        builder.Property(x => x.Tone)
            .HasComment("Describes the intended communication tone of the content program.");

        builder.Property(x => x.ThematicScope)
            .HasComment("Defines the subjects and themes covered by the content program.");

        builder.Property(x => x.ContentRules)
            .HasComment("Business and editorial rules specific to the content program.");

        builder.Property(x => x.Formats)
            .HasComment("Content formats the program is intended to produce.");

        builder.Property(x => x.TargetChannels)
            .HasComment("Strategic distribution channels targeted by the content program.");

        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasComment("Represents the current lifecycle state of the content program.");

        builder.HasOne<VentureEntity>()
            .WithMany()
            .HasForeignKey(x => x.VentureId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
