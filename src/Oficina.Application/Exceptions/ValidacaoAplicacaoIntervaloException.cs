namespace Oficina.Application.Exceptions;

public sealed class ValidacaoAplicacaoIntervaloException : System.ArgumentOutOfRangeException
{
    public ValidacaoAplicacaoIntervaloException(string paramName, string? message = null)
        : base(paramName, message) { }
}
