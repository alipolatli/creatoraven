using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Creatoraven.Modules.Ventures.Authorization.Role;

public sealed class VentureRoleConfiguration : IEntityTypeConfiguration<VentureRole>
{
    public void Configure(EntityTypeBuilder<VentureRole> builder)
    {
        builder.ToTable("venture_roles", "ventures");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever()
            .HasComment("Uniquely identifies a reusable Ventures authorization role.");

        builder.Property(x => x.Name)
            .HasComment("Human-readable name of the reusable Ventures authorization role.");
    }
}
