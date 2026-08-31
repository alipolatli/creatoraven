namespace Creatoraven.Modules.Ventures.Authorization.Role;

public sealed class VentureRolePermission
{
    public Guid VentureRoleId { get; set; }

    public required string PermissionKey { get; set; }
}
