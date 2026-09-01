using Creatoraven.Infrastructure.Storage;

namespace Creatoraven.Modules.Research.Domain;

public sealed class SourceSnapshot
{
    public Guid Id { get; set; }

    public Guid SourceId { get; set; }

    public DateTimeOffset ObservedAt { get; set; }

    public DateTimeOffset? SourcePublishedOrUpdatedAt { get; set; }

    public required string ContentHash { get; set; }

    public required FileReference FileReference { get; set; }

    public required string ContentType { get; set; }
}
