using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Creatoraven.Infrastructure.Storage;

public static class FileReferenceConfigurationExtensions
{
    public static ComplexPropertyBuilder<FileReference> ConfigureFileReference(
        this ComplexPropertyBuilder<FileReference> builder,
        string columnName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(columnName);

        builder
            .IsRequired()
            .ToJson(columnName);

        builder.Property(x => x.Bucket)
            .IsRequired()
            .HasJsonPropertyName(nameof(FileReference.Bucket))
            .HasComment("Identifies the object-storage bucket containing the referenced file.");

        builder.Property(x => x.ObjectKey)
            .IsRequired()
            .HasJsonPropertyName(nameof(FileReference.ObjectKey))
            .HasComment("Identifies the referenced object within its object-storage bucket.");

        return builder;
    }
}
