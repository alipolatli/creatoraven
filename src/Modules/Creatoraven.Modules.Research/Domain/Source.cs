namespace Creatoraven.Modules.Research.Domain;

public sealed class Source
{
    public Guid Id { get; set; }

    public required string PrimaryLocator { get; set; }

    public string? Title { get; set; }

    public string? Publisher { get; set; }
}
