using EnglobaSystem.Shared.Enums;

namespace EnglobaSystem.Shared.DTOs.Request;

public class CreateUserRequest
{
    public Guid MemberId { get; set; }
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
    public EMemberRole Role { get; set; }

    public CreateUserRequest() { } // Construtor necessário para o Blazor
    public CreateUserRequest(Guid memberId, string email, string password, EMemberRole role)
    {
        MemberId = memberId;
        Email = email;
        Password = password;
        Role = role;
    }
}