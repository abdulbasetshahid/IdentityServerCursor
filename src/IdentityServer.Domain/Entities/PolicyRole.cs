namespace IdentityServer.Domain.Entities;

public class PolicyRole
{
    public Guid PolicyId { get; set; }
    public string RoleId { get; set; } = string.Empty;
    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
    public string? AssignedBy { get; set; }

    // Navigation properties
    public virtual Policy Policy { get; set; } = null!;
    public virtual Role Role { get; set; } = null!;
}

