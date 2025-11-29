using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Identity;
using IdentityServer.Application.Interfaces;

namespace IdentityServer.Infrastructure.Services;

public class PasswordService : IPasswordService
{
    private readonly PasswordHasher<object> _passwordHasher;

    public PasswordService()
    {
        _passwordHasher = new PasswordHasher<object>();
    }

    public string HashPassword(string password)
    {
        return _passwordHasher.HashPassword(null!, password);
    }

    public bool VerifyPassword(string password, string hashedPassword)
    {
        var result = _passwordHasher.VerifyHashedPassword(null!, hashedPassword, password);
        return result == PasswordVerificationResult.Success;
    }

    public string GeneratePasswordResetToken()
    {
        return Guid.NewGuid().ToString("N");
    }

    public bool ValidatePasswordStrength(string password, out string? errorMessage)
    {
        errorMessage = null;

        if (string.IsNullOrWhiteSpace(password))
        {
            errorMessage = "Password cannot be empty";
            return false;
        }

        if (password.Length < 8)
        {
            errorMessage = "Password must be at least 8 characters long";
            return false;
        }

        if (password.Length > 128)
        {
            errorMessage = "Password must be less than 128 characters";
            return false;
        }

        if (!Regex.IsMatch(password, @"[A-Z]"))
        {
            errorMessage = "Password must contain at least one uppercase letter";
            return false;
        }

        if (!Regex.IsMatch(password, @"[a-z]"))
        {
            errorMessage = "Password must contain at least one lowercase letter";
            return false;
        }

        if (!Regex.IsMatch(password, @"[0-9]"))
        {
            errorMessage = "Password must contain at least one digit";
            return false;
        }

        if (!Regex.IsMatch(password, @"[!@#$%^&*(),.?\"":{}|<>]"))
        {
            errorMessage = "Password must contain at least one special character";
            return false;
        }

        return true;
    }
}

