using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Creatoraven.Modules.Ventures.Authorization.Role;

public sealed class VentureRolePermissionConfiguration
    : IEntityTypeConfiguration<VentureRolePermission>
{
    public void Configure(EntityTypeBuilder<VentureRolePermission> builder)
    {
        builder.ToTable("venture_role_permissions", "ventures");

        builder.HasKey(x => new { x.VentureRoleId, x.PermissionKey });

        builder.Property(x => x.VentureRoleId)
            .HasComment("Identifies the reusable Ventures role receiving the permission.");

        builder.Property(x => x.PermissionKey)
            .HasComment("Identifies a code-defined Ventures capability granted by the role.");

        builder.HasOne<VentureRole>()
            .WithMany()
            .HasForeignKey(x => x.VentureRoleId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
