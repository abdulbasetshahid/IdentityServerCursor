namespace IdentityServer.Application.DTOs.Roles;

public class AssignPermissionsRequest
{
    public IEnumerable<Guid> PermissionIds { get; set; } = new List<Guid>();
}

