using System.Security.Claims;
using IdentityServer.Application.DTOs.Auth;

namespace IdentityServer.Application.Interfaces;

public interface IJwtTokenService
{
    Task<TokenResponse> GenerateTokenAsync(string userId, string email, IEnumerable<string> roles, IEnumerable<string> permissions, CancellationToken cancellationToken = default);
    Task<TokenResponse> RefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default);
    ClaimsPrincipal? ValidateToken(string token);
    string? GetUserIdFromToken(string token);
    IEnumerable<string> GetRolesFromToken(string token);
    IEnumerable<string> GetPermissionsFromToken(string token);
}

