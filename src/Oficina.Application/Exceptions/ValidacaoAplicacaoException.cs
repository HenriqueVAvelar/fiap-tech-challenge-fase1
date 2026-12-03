namespace Oficina.Application.Exceptions;

public sealed class ValidacaoAplicacaoException : System.ArgumentException
{
    public ValidacaoAplicacaoException(string message, string? paramName = null)
        : base(message, paramName) { }
}
