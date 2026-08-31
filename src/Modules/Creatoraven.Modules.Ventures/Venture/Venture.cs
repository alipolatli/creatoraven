namespace Creatoraven.Modules.Ventures.Venture;

public sealed class Venture
{
    public Guid Id { get; set; }

    public required string Name { get; set; }

    public string? Purpose { get; set; }

    public string? Audience { get; set; }

    public string? Positioning { get; set; }

    public string? ThematicScope { get; set; }

    public List<string> CommonContentRules { get; set; } = [];

    public List<string> TargetChannels { get; set; } = [];

    public List<string> MonetizationGoals { get; set; } = [];

    public LifecycleStatus Status { get; set; } = LifecycleStatus.Draft;
}
