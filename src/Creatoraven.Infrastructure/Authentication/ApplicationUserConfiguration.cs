using Creatoraven.Infrastructure.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Creatoraven.Infrastructure.Authentication;

public sealed class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        builder.ToTable("users", "identity");

        builder.Property(x => x.Id)
            .ValueGeneratedNever()
            .HasComment("Identifies the human user account and its authorization subject.");

        builder.HasOne<AuthorizationSubject>()
            .WithOne()
            .HasForeignKey<ApplicationUser>(x => x.Id)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
