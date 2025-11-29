namespace IdentityServer.Application.DTOs.Policies;

public class PolicyResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Resource { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public IEnumerable<string> RoleIds { get; set; } = new List<string>();
}

