using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using IdentityServer.Application.DTOs.Auth;
using IdentityServer.Application.Interfaces;
using IdentityServer.Application.Mappings;
using IdentityServer.Domain.Entities;
using IdentityServer.Domain.Interfaces;

namespace IdentityServer.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IPermissionRepository _permissionRepository;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        UserManager<User> userManager,
        SignInManager<User> signInManager,
        IJwtTokenService jwtTokenService,
        IRefreshTokenRepository refreshTokenRepository,
        IPermissionRepository permissionRepository,
        ILogger<AuthController> logger)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _jwtTokenService = jwtTokenService;
        _refreshTokenRepository = refreshTokenRepository;
        _permissionRepository = permissionRepository;
        _logger = logger;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
    {
        try
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null || !user.IsActive)
            {
                return Unauthorized(new { message = "Invalid email or password" });
            }

            var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);
            if (!result.Succeeded)
            {
                return Unauthorized(new { message = "Invalid email or password" });
            }

            var roles = await _userManager.GetRolesAsync(user);
            var permissions = await GetUserPermissionsAsync(user.Id);
            
            var tokenResponse = await _jwtTokenService.GenerateTokenAsync(
                user.Id, 
                user.Email ?? string.Empty, 
                roles, 
                permissions);

            return Ok(new LoginResponse
            {
                AccessToken = tokenResponse.AccessToken,
                RefreshToken = tokenResponse.RefreshToken,
                ExpiresAt = tokenResponse.ExpiresAt,
                UserId = user.Id,
                Email = user.Email ?? string.Empty,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Roles = roles,
                Permissions = permissions
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during login for email {Email}", request.Email);
            return StatusCode(500, new { message = "An error occurred during login" });
        }
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<ActionResult> Logout([FromBody] LogoutRequest? request)
    {
        try
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId != null)
            {
                if (!string.IsNullOrEmpty(request?.RefreshToken))
                {
                    await _refreshTokenRepository.RevokeTokenAsync(request.RefreshToken, userId);
                }
                else
                {
                    await _refreshTokenRepository.RevokeAllUserTokensAsync(userId, userId);
                }
            }

            await _signInManager.SignOutAsync();
            return Ok(new { message = "Logged out successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during logout");
            return StatusCode(500, new { message = "An error occurred during logout" });
        }
    }

    [HttpPost("refresh-token")]
    [AllowAnonymous]
    public async Task<ActionResult<TokenResponse>> RefreshToken([FromBody] RefreshTokenRequest request)
    {
        try
        {
            var tokenResponse = await _jwtTokenService.RefreshTokenAsync(request.RefreshToken);
            return Ok(tokenResponse);
        }
        catch (SecurityTokenException ex)
        {
            _logger.LogWarning(ex, "Invalid refresh token attempt");
            return Unauthorized(new { message = "Invalid refresh token" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error refreshing token");
            return StatusCode(500, new { message = "An error occurred while refreshing token" });
        }
    }

    [HttpPost("validate-token")]
    [AllowAnonymous]
    public ActionResult<ValidateTokenResponse> ValidateToken([FromBody] ValidateTokenRequest request)
    {
        try
        {
            var principal = _jwtTokenService.ValidateToken(request.Token);
            if (principal == null)
            {
                return Ok(new ValidateTokenResponse { IsValid = false });
            }

            var userId = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var email = principal.FindFirst(ClaimTypes.Email)?.Value;
            var roles = _jwtTokenService.GetRolesFromToken(request.Token);
            var permissions = _jwtTokenService.GetPermissionsFromToken(request.Token);
            
            var tokenHandler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
            var token = tokenHandler.ReadJwtToken(request.Token);

            return Ok(new ValidateTokenResponse
            {
                IsValid = true,
                UserId = userId,
                Email = email,
                Roles = roles,
                Permissions = permissions,
                ExpiresAt = token.ValidTo
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error validating token");
            return Ok(new ValidateTokenResponse { IsValid = false });
        }
    }

    private async Task<IEnumerable<string>> GetUserPermissionsAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            return Enumerable.Empty<string>();

        var roles = await _userManager.GetRolesAsync(user);
        var allPermissions = new List<string>();

        foreach (var roleName in roles)
        {
            var role = await _userManager.FindByNameAsync(roleName);
            if (role != null)
            {
                var permissions = await _permissionRepository.GetByRoleIdAsync(role.Id);
                allPermissions.AddRange(permissions.Select(p => p.Name));
            }
        }

        return allPermissions.Distinct();
    }
}

public class LogoutRequest
{
    public string? RefreshToken { get; set; }
}

