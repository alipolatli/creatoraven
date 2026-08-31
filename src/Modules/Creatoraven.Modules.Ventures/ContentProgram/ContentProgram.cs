namespace Creatoraven.Modules.Ventures.ContentProgram;

public sealed class ContentProgram
{
    public Guid Id { get; set; }

    public Guid VentureId { get; set; }

    public required string Name { get; set; }

    public string? Purpose { get; set; }

    public string? Audience { get; set; }

    public string? EditorialDirection { get; set; }

    public string? Tone { get; set; }

    public string? ThematicScope { get; set; }

    public List<string> ContentRules { get; set; } = [];

    public List<string> Formats { get; set; } = [];

    public List<string> TargetChannels { get; set; } = [];

    public LifecycleStatus Status { get; set; } = LifecycleStatus.Draft;
}
