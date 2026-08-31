using Creatoraven.Infrastructure.Execution.Invocation;

namespace Creatoraven.Infrastructure.Authorization;

public sealed class AuthorizationSubject
{
    public Guid Id { get; set; }

    public required SubjectKind SubjectKind { get; set; }

    public required AuthorizationSubjectStatus AuthorizationSubjectStatus { get; set; }
}

public enum AuthorizationSubjectStatus
{
    Active,
    Disabled
}