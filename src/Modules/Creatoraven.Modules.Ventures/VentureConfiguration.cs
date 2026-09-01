using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Creatoraven.Modules.Ventures;

public sealed class VentureConfiguration : IEntityTypeConfiguration<Venture>
{
    public void Configure(EntityTypeBuilder<Venture> builder)
    {
        builder.ToTable("venture", "ventures");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasComment("Uniquely identifies the venture.");

        builder.Property(x => x.Name)
            .HasMaxLength(200)
            .HasComment("Human-readable name of the venture.");

        builder.Property(x => x.Purpose)
            .HasComment("Explains the business purpose the venture pursues through content.");

        builder.Property(x => x.Audience)
            .HasComment("Describes the general target audience of the venture.");

        builder.Property(x => x.Positioning)
            .HasComment("Describes how the venture intends to be perceived by its audience.");

        builder.Property(x => x.ThematicScope)
            .HasComment("Defines the broad subject area covered by the venture.");

        builder.Property(x => x.CommonContentRules)
            .HasComment("Business and editorial rules that apply across the venture's content programs.");

        builder.Property(x => x.TargetChannels)
            .HasComment("Strategic distribution channels targeted by the venture.");

        builder.Property(x => x.MonetizationGoals)
            .HasComment("Revenue approaches the venture intends to pursue.");

        builder.Property(x => x.LifecycleStatus)
            .HasConversion<string>()
            .HasComment("Represents the current lifecycle state of the venture.");
    }
}
