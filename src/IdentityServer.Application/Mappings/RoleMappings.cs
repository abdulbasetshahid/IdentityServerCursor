using IdentityServer.Application.DTOs.Roles;
using IdentityServer.Domain.Entities;

namespace IdentityServer.Application.Mappings;

public static class RoleMappings
{
    public static RoleResponse ToRoleResponse(this Role role, IEnumerable<Guid> permissionIds)
    {
        return new RoleResponse
        {
            Id = role.Id,
            Name = role.Name ?? string.Empty,
            Description = role.Description,
            IsActive = role.IsActive,
            CreatedAt = role.CreatedAt,
            PermissionIds = permissionIds
        };
    }
}

