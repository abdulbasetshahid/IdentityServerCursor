using IdentityServer.Application.DTOs.Users;
using IdentityServer.Domain.Entities;

namespace IdentityServer.Application.Mappings;

public static class UserMappings
{
    public static UserResponse ToUserResponse(this User user, IEnumerable<string> roles)
    {
        return new UserResponse
        {
            Id = user.Id,
            Email = user.Email ?? string.Empty,
            PhoneNumber = user.PhoneNumber,
            FirstName = user.FirstName,
            LastName = user.LastName,
            IsActive = user.IsActive,
            EmailConfirmed = user.EmailConfirmed,
            CreatedAt = user.CreatedAt,
            Roles = roles
        };
    }
}

