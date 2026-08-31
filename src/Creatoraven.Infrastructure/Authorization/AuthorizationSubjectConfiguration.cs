using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Creatoraven.Infrastructure.Authorization;

public sealed class AuthorizationSubjectConfiguration
    : IEntityTypeConfiguration<AuthorizationSubject>
{
    public void Configure(EntityTypeBuilder<AuthorizationSubject> builder)
    {
        builder.ToTable("authorization_subjects", "identity");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever()
            .HasComment("Uniquely identifies an actor that can receive authorization grants.");

        builder.Property(x => x.SubjectKind)
            .HasConversion<string>()
            .HasComment("Distinguishes human users from autonomous workload actors.");

        builder.Property(x => x.AuthorizationSubjectStatus)
            .HasConversion<string>()
            .HasComment("Controls whether the subject may participate in authorization.");
    }
}
