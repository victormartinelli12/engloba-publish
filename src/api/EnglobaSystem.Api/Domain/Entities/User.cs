using EnglobaSystem.Api.Domain.Abstractions;
using EnglobaSystem.Api.Domain.Enums;

namespace EnglobaSystem.Api.Domain.Entities;

public sealed class User : Entity
{
    public Guid MemberId { get; private set; }
    public Member? Member { get; private set; }
    public string Email { get; private set; } = string.Empty;
    public string Password { get; private set; } = string.Empty;
    public EMemberRole Role { get; private set; }
    public EAccessLevel AccessLevel { get; private set; } = EAccessLevel.User;

    public static class Factory
    {
        public static User Create(Guid memberId, string email, string password, EMemberRole role)
        {
            if (string.IsNullOrEmpty(email) || email.Length < 8)
            {
                throw new DomainException("Invalid email", new Error(
                    "INVALID_EMAIL", "Invalid email"
                ));
            }

            if (string.IsNullOrEmpty(password) || password.Length < 8)
            {
                throw new DomainException("Invalid password", new Error(
                    "INVALID_PASSWORD", "Invalid password"
                ));
            }

            return new User
            {
                MemberId = memberId,
                Email = email,
                Password = password,
                Role = role
            };
        }
    }

    public void UpdatePassword(string password)
    {
        if (string.IsNullOrEmpty(password))
        {
            throw new DomainException("Password is required", new Error(
                "USER_PASSWORD_REQUIRED", "Password is required"
            ));
        }

        Password = password;
        SetUpdatedAt();
    }

    public void UpdateRole(EMemberRole role)
    {
        if (role == Role)
        {
            throw new DomainException("Role is the same as the current role", new Error(
                "USER_ROLE_SAME", "Role is the same as the current role"
            ));
        }

        Role = role;
        SetUpdatedAt();
    }

    public void UpdateAccessLevel(EAccessLevel accessLevel)
    {
        if (accessLevel == AccessLevel)
        {
            throw new DomainException("Access level is the same as the current access level", new Error(
                "USER_ACCESS_LEVEL_SAME", "Access level is the same as the current access level"
            ));
        }

        AccessLevel = accessLevel;
        SetUpdatedAt();
    }
    
    public bool ValidatePassword(string password)
    {
        return this.Password == password;
    }
}