namespace Creatoraven.Infrastructure.Execution.Invocation;

public sealed record InvocationContext
{
    public required InvocationTrigger Trigger { get; init; }

    public required AuthorizationSubject? Subject { get; init; }

    public sealed record AuthorizationSubject
    {
        public required Guid Id { get; init; }

        public required AuthorizationSubjectKind Kind { get; init; }
    }

    public enum AuthorizationSubjectKind
    {
        User
    }

    public enum InvocationTrigger
    {
        Http,
        AiTool,
        Agent,
        Automation,
        Event,
        Internal
    }
}
