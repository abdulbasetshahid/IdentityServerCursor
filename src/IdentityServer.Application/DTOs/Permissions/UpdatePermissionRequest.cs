namespace IdentityServer.Application.DTOs.Permissions;

public class UpdatePermissionRequest
{
    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}

