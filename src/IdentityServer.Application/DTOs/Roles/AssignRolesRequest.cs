namespace IdentityServer.Application.DTOs.Roles;

public class AssignRolesRequest
{
    public IEnumerable<string> RoleIds { get; set; } = new List<string>();
}

