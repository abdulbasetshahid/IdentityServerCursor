using IdentityServer.Application.DTOs.Policies;
using IdentityServer.Domain.Entities;

namespace IdentityServer.Application.Mappings;

public static class PolicyMappings
{
    public static PolicyResponse ToPolicyResponse(this Policy policy, IEnumerable<string> roleIds)
    {
        return new PolicyResponse
        {
            Id = policy.Id,
            Name = policy.Name,
            Description = policy.Description,
            Resource = policy.Resource,
            Action = policy.Action,
            IsActive = policy.IsActive,
            CreatedAt = policy.CreatedAt,
            RoleIds = roleIds
        };
    }
}

