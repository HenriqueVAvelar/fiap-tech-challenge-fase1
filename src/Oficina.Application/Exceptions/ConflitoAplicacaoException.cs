namespace Oficina.Application.Exceptions;

public sealed class ConflitoAplicacaoException : System.InvalidOperationException
{
    public ConflitoAplicacaoException(string message, Exception? innerException = null)
        : base(message, innerException) { }
}
