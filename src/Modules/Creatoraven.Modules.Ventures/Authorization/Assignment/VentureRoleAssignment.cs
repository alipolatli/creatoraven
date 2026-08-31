namespace Creatoraven.Modules.Ventures.Authorization.Assignment;

public sealed class VentureRoleAssignment
{
    public Guid Id { get; set; }

    public Guid SubjectId { get; set; }

    public Guid VentureRoleId { get; set; }

    public Guid VentureId { get; set; }
}
