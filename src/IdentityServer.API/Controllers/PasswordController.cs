using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using IdentityServer.Application.DTOs.Auth;
using IdentityServer.Application.Interfaces;
using IdentityServer.Domain.Entities;
using IdentityServer.Domain.Interfaces;

namespace IdentityServer.API.Controllers;

[ApiController]
[Route("api/auth")]
public class PasswordController : ControllerBase
{
    private readonly UserManager<User> _userManager;
    private readonly IEmailService _emailService;
    private readonly IPasswordService _passwordService;
    private readonly IPasswordResetTokenRepository _passwordResetTokenRepository;
    private readonly ILogger<PasswordController> _logger;

    public PasswordController(
        UserManager<User> userManager,
        IEmailService emailService,
        IPasswordService passwordService,
        IPasswordResetTokenRepository passwordResetTokenRepository,
        ILogger<PasswordController> logger)
    {
        _userManager = userManager;
        _emailService = emailService;
        _passwordService = passwordService;
        _passwordResetTokenRepository = passwordResetTokenRepository;
        _logger = logger;
    }

    [HttpPost("forgot-password")]
    [AllowAnonymous]
    public async Task<ActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
    {
        try
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null)
            {
                // Don't reveal that the user doesn't exist
                return Ok(new { message = "If the email exists, a password reset link has been sent" });
            }

            var resetToken = _passwordService.GeneratePasswordResetToken();
            var passwordResetToken = new Domain.Entities.PasswordResetToken
            {
                Token = resetToken,
                UserId = user.Id,
                ExpiresAt = DateTime.UtcNow.AddHours(1) // Token expires in 1 hour
            };

            await _passwordResetTokenRepository.CreateAsync(passwordResetToken);
            await _emailService.SendPasswordResetEmailAsync(user.Email ?? string.Empty, resetToken);

            return Ok(new { message = "If the email exists, a password reset link has been sent" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing forgot password request for {Email}", request.Email);
            return StatusCode(500, new { message = "An error occurred processing your request" });
        }
    }

    [HttpPost("reset-password")]
    [AllowAnonymous]
    public async Task<ActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
    {
        try
        {
            if (request.NewPassword != request.ConfirmPassword)
            {
                return BadRequest(new { message = "Passwords do not match" });
            }

            if (!_passwordService.ValidatePasswordStrength(request.NewPassword, out var errorMessage))
            {
                return BadRequest(new { message = errorMessage });
            }

            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null)
            {
                return BadRequest(new { message = "Invalid email or token" });
            }

            var resetToken = await _passwordResetTokenRepository.GetByTokenAsync(request.Token);
            if (resetToken == null || !resetToken.IsValid || resetToken.UserId != user.Id)
            {
                return BadRequest(new { message = "Invalid or expired reset token" });
            }

            // Generate the actual Identity reset token
            var identityToken = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, identityToken, request.NewPassword);

            if (!result.Succeeded)
            {
                return BadRequest(new { message = string.Join(", ", result.Errors.Select(e => e.Description)) });
            }

            await _passwordResetTokenRepository.MarkAsUsedAsync(request.Token);

            return Ok(new { message = "Password has been reset successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error resetting password for {Email}", request.Email);
            return StatusCode(500, new { message = "An error occurred resetting your password" });
        }
    }

    [HttpPost("change-password")]
    [Authorize]
    public async Task<ActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
    {
        try
        {
            if (request.NewPassword != request.ConfirmPassword)
            {
                return BadRequest(new { message = "Passwords do not match" });
            }

            if (!_passwordService.ValidatePasswordStrength(request.NewPassword, out var errorMessage))
            {
                return BadRequest(new { message = errorMessage });
            }

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
            {
                return Unauthorized();
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return NotFound(new { message = "User not found" });
            }

            var result = await _userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
            if (!result.Succeeded)
            {
                return BadRequest(new { message = string.Join(", ", result.Errors.Select(e => e.Description)) });
            }

            return Ok(new { message = "Password has been changed successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error changing password");
            return StatusCode(500, new { message = "An error occurred changing your password" });
        }
    }
}

