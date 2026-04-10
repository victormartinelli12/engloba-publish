namespace EnglobaSystem.Api.Domain.Abstractions;

public class DomainException : Exception
{
    public Error? Error { get; private set; }

    public DomainException(string message, Error? error) : base(message)
    {
        Error = error;
    }
}