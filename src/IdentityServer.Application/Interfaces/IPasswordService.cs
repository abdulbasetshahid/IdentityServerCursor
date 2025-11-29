namespace IdentityServer.Application.Interfaces;

public interface IPasswordService
{
    string HashPassword(string password);
    bool VerifyPassword(string password, string hashedPassword);
    string GeneratePasswordResetToken();
    bool ValidatePasswordStrength(string password, out string? errorMessage);
}

