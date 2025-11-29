namespace IdentityServer.Domain.Interfaces;

public interface IPermissionRepository
{
    Task<Entities.Permission?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Entities.Permission?> GetByNameAsync(string name, CancellationToken cancellationToken = default);
    Task<IEnumerable<Entities.Permission>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Entities.Permission>> GetByRoleIdAsync(string roleId, CancellationToken cancellationToken = default);
    Task<Entities.Permission> CreateAsync(Entities.Permission permission, CancellationToken cancellationToken = default);
    Task UpdateAsync(Entities.Permission permission, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}

