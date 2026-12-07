namespace Oficina.Domain.Exceptions;

public sealed class RegraDeDominioException : System.InvalidOperationException
{
    public RegraDeDominioException(string message) : base(message) { }
}
