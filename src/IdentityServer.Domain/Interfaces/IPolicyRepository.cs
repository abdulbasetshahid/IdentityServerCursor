namespace IdentityServer.Domain.Interfaces;

public interface IPolicyRepository
{
    Task<Entities.Policy?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Entities.Policy?> GetByNameAsync(string name, CancellationToken cancellationToken = default);
    Task<IEnumerable<Entities.Policy>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Entities.Policy>> GetByRoleIdAsync(string roleId, CancellationToken cancellationToken = default);
    Task<Entities.Policy> CreateAsync(Entities.Policy policy, CancellationToken cancellationToken = default);
    Task UpdateAsync(Entities.Policy policy, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}

