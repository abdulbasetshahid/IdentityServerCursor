namespace IdentityServer.Domain.Interfaces;

public interface IRefreshTokenRepository
{
    Task<Entities.RefreshToken?> GetByTokenAsync(string token, CancellationToken cancellationToken = default);
    Task<Entities.RefreshToken?> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default);
    Task<Entities.RefreshToken> CreateAsync(Entities.RefreshToken refreshToken, CancellationToken cancellationToken = default);
    Task RevokeTokenAsync(string token, string revokedBy, CancellationToken cancellationToken = default);
    Task RevokeAllUserTokensAsync(string userId, string revokedBy, CancellationToken cancellationToken = default);
    Task DeleteExpiredTokensAsync(CancellationToken cancellationToken = default);
}

