namespace IdentityServer.Domain.Interfaces;

public interface IPasswordResetTokenRepository
{
    Task<Entities.PasswordResetToken?> GetByTokenAsync(string token, CancellationToken cancellationToken = default);
    Task<Entities.PasswordResetToken?> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default);
    Task<Entities.PasswordResetToken> CreateAsync(Entities.PasswordResetToken token, CancellationToken cancellationToken = default);
    Task MarkAsUsedAsync(string token, CancellationToken cancellationToken = default);
    Task DeleteExpiredTokensAsync(CancellationToken cancellationToken = default);
}

