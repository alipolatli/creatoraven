using Creatoraven.Infrastructure.Authorization;

namespace Creatoraven.Infrastructure.Execution.Invocation;

public sealed record InvocationContext
{
    public required InvocationTrigger InvocationTrigger { get; init; }

    public required AuthorizationSubject? Subject { get; init; }

    public sealed record AuthorizationSubject
    {
        public required Guid Id { get; init; }

        public required SubjectKind SubjectKind { get; init; }
    }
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
