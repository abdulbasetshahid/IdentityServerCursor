namespace IdentityServer.Application.DTOs.Policies;

public class AssignRolesRequest
{
    public IEnumerable<string> RoleIds { get; set; } = new List<string>();
}

