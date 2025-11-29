namespace IdentityServer.Application.DTOs.Policies;

public class UpdatePolicyRequest
{
    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}

