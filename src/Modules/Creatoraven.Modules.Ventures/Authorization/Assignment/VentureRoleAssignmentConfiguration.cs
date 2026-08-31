using Creatoraven.Infrastructure.Authorization;
using Creatoraven.Modules.Ventures.Authorization.Role;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VentureEntity = Creatoraven.Modules.Ventures.Venture.Venture;

namespace Creatoraven.Modules.Ventures.Authorization.Assignment;

public sealed class VentureRoleAssignmentConfiguration
    : IEntityTypeConfiguration<VentureRoleAssignment>
{
    public void Configure(EntityTypeBuilder<VentureRoleAssignment> builder)
    {
        builder.ToTable("venture_role_assignments", "ventures");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever()
            .HasComment("Uniquely identifies a role assignment within a Venture boundary.");

        builder.Property(x => x.SubjectId)
            .HasComment("Identifies the user or workload receiving the Venture role.");

        builder.Property(x => x.VentureRoleId)
            .HasComment("Identifies the reusable Ventures role assigned to the subject.");

        builder.Property(x => x.VentureId)
            .HasComment("Identifies the Venture boundary in which the role applies.");

        builder.HasIndex(x => new { x.SubjectId, x.VentureRoleId, x.VentureId })
            .IsUnique();

        builder.HasOne<AuthorizationSubject>()
            .WithMany()
            .HasForeignKey(x => x.SubjectId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<VentureRole>()
            .WithMany()
            .HasForeignKey(x => x.VentureRoleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<VentureEntity>()
            .WithMany()
            .HasForeignKey(x => x.VentureId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
