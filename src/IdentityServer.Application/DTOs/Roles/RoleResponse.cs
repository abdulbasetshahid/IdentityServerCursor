namespace IdentityServer.Application.DTOs.Roles;

public class RoleResponse
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public IEnumerable<Guid> PermissionIds { get; set; } = new List<Guid>();
}

