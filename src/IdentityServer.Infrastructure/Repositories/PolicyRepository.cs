using Microsoft.EntityFrameworkCore;
using IdentityServer.Domain.Entities;
using IdentityServer.Domain.Interfaces;
using IdentityServer.Infrastructure.Data;

namespace IdentityServer.Infrastructure.Repositories;

public class PolicyRepository : IPolicyRepository
{
    private readonly ApplicationDbContext _context;

    public PolicyRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Policy?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Policies
            .Include(p => p.PolicyRoles)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<Policy?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        return await _context.Policies
            .Include(p => p.PolicyRoles)
            .FirstOrDefaultAsync(p => p.Name == name, cancellationToken);
    }

    public async Task<IEnumerable<Policy>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Policies
            .Where(p => p.IsActive)
            .OrderBy(p => p.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Policy>> GetByRoleIdAsync(string roleId, CancellationToken cancellationToken = default)
    {
        return await _context.Policies
            .Where(p => p.PolicyRoles.Any(pr => pr.RoleId == roleId))
            .ToListAsync(cancellationToken);
    }

    public async Task<Policy> CreateAsync(Policy policy, CancellationToken cancellationToken = default)
    {
        _context.Policies.Add(policy);
        await _context.SaveChangesAsync(cancellationToken);
        return policy;
    }

    public async Task UpdateAsync(Policy policy, CancellationToken cancellationToken = default)
    {
        policy.UpdatedAt = DateTime.UtcNow;
        _context.Policies.Update(policy);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var policy = await GetByIdAsync(id, cancellationToken);
        if (policy != null)
        {
            _context.Policies.Remove(policy);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}

