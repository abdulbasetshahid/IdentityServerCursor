namespace IdentityServer.Application.DTOs.Roles;

public class UpdateRoleRequest
{
    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}

