namespace Oficina.Domain.Exceptions;

public sealed class ValidacaoDominioIntervaloException : System.ArgumentOutOfRangeException
{
    public ValidacaoDominioIntervaloException(string paramName, string? message = null)
        : base(paramName, message) { }
}
