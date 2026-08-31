using ErrorOr;
using Mediator;

namespace Creatoraven.Modules.Ventures.ContentProgram.CreateContentProgram;

#pragma warning disable MSG0005 // The handler is the next incremental implementation step.
public sealed record CreateContentProgramCommand
    : ICommand<ErrorOr<CreateContentProgramCommandResponse>>
{
    public Guid VentureId { get; init; }

    public string? Name { get; init; }

    public string? Purpose { get; init; }

    public string? Audience { get; init; }

    public string? EditorialDirection { get; init; }

    public string? Tone { get; init; }

    public string? ThematicScope { get; init; }

    public IReadOnlyList<string> ContentRules { get; init; } = [];

    public IReadOnlyList<string> Formats { get; init; } = [];

    public IReadOnlyList<string> TargetChannels { get; init; } = [];
}
#pragma warning restore MSG0005
