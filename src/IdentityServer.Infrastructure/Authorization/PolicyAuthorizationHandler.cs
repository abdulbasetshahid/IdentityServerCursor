using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace IdentityServer.Infrastructure.Authorization;

public class PolicyAuthorizationHandler : AuthorizationHandler<PolicyRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PolicyRequirement requirement)
    {
        if (context.User == null)
        {
            return Task.CompletedTask;
        }

        // Check if user has a role that is assigned to the policy
        var userRoles = context.User.FindAll(ClaimTypes.Role)
            .Select(c => c.Value)
            .ToList();

        // In a real implementation, you would check if any of the user's roles
        // are assigned to the policy. For now, we'll use a simple check.
        // This would typically require querying the database to check PolicyRole assignments.
        
        // For demonstration, if the user has Admin role, they pass
        if (userRoles.Contains("Admin"))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}

public class PolicyRequirement : IAuthorizationRequirement
{
    public string PolicyName { get; }
    public string Resource { get; }
    public string Action { get; }

    public PolicyRequirement(string policyName, string resource, string action)
    {
        PolicyName = policyName;
        Resource = resource;
        Action = action;
    }
}

