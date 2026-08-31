using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Creatoraven.Infrastructure.Authorization;

public sealed class WorkloadConfiguration : IEntityTypeConfiguration<Workload>
{
    public void Configure(EntityTypeBuilder<Workload> builder)
    {
        builder.ToTable("workloads", "identity");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever()
            .HasComment("Identifies the autonomous workload and its authorization subject.");

        builder.Property(x => x.Name)
            .HasComment("Human-readable name of the autonomous workload.");

        builder.HasOne<AuthorizationSubject>()
            .WithOne()
            .HasForeignKey<Workload>(x => x.Id)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
