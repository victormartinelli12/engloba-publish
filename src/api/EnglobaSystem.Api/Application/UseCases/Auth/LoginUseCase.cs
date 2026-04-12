using EnglobaSystem.Api.Application.Exceptions;
using EnglobaSystem.Api.Domain.Abstractions;
using EnglobaSystem.Api.Domain.Out;

namespace EnglobaSystem.Api.Application.UseCases.Auth;

public sealed class LoginUseCase(IUnitOfWork uow, ITokenService tokenService)
{
    public async Task<string> ExecuteAsync(string email, string password)
    {
        var user = await uow.Users.FindByEmailAsync(email);

        Console.WriteLine($"--- TENTATIVA DE LOGIN ---");
        Console.WriteLine($"Email recebido: '{email}'");
        Console.WriteLine($"Senha recebida: '{password}'");
        
        if (user != null)
        {
            Console.WriteLine($"Usuário encontrado no banco: {user.Email}");
            Console.WriteLine($"Senha no banco: '{user.Password}'");
        }
        else
        {
            Console.WriteLine("Usuário NÃO encontrado no banco.");
        }

        if (user is null || !user.ValidatePassword(password))
            throw new AppException("Invalid credentials", new Error(
                "INVALID_CREDENTIALS", "Invalid credentials."
            ));

        return tokenService.GenerateToken(user);
    }
}