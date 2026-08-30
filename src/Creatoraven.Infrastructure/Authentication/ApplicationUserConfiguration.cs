using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Creatoraven.Infrastructure.Authentication;

public sealed class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        builder.ToTable("users", "identity");

        builder.Property(x => x.Id)
            .HasComment("Uniquely identifies the human authentication identity.");

        builder.Property(x => x.UserName)
            .HasComment("Sign-in username for the authentication identity.");

        builder.Property(x => x.NormalizedUserName)
            .HasComment("Normalized sign-in username used for case-insensitive lookup.");

        builder.Property(x => x.Email)
            .HasComment("Email address associated with the authentication identity.");

        builder.Property(x => x.NormalizedEmail)
            .HasComment("Normalized email address used for case-insensitive lookup.");
    }
}
