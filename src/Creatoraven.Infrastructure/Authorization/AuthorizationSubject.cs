namespace Creatoraven.Infrastructure.Authorization;

public sealed class AuthorizationSubject
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public required SubjectKind SubjectKind { get; set; }

    public required AuthorizationSubjectStatus AuthorizationSubjectStatus { get; set; }
}
