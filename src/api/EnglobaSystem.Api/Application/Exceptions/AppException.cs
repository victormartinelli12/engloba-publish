using EnglobaSystem.Api.Domain.Abstractions;

namespace EnglobaSystem.Api.Application.Exceptions;

public class AppException : Exception
{
    public Error? Error { get; private set; }

    public AppException(string message, Error? error) : base(message)
    {
        Error = error;
    }
}