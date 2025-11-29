using IdentityServer.Application.DTOs.Permissions;
using IdentityServer.Domain.Entities;

namespace IdentityServer.Application.Mappings;

public static class PermissionMappings
{
    public static PermissionResponse ToPermissionResponse(this Permission permission)
    {
        return new PermissionResponse
        {
            Id = permission.Id,
            Name = permission.Name,
            Description = permission.Description,
            Resource = permission.Resource,
            Action = permission.Action,
            IsActive = permission.IsActive,
            CreatedAt = permission.CreatedAt
        };
    }
}

