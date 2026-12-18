namespace Oficina.Domain.Exceptions;

public sealed class ValidacaoDominioException : System.ArgumentException
{
    public ValidacaoDominioException(string message, string? paramName = null)
        : base(message, paramName) { }
}
