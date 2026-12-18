namespace Oficina.Application.Exceptions;

public sealed class RecursoNaoEncontradoException : System.Collections.Generic.KeyNotFoundException
{
    public RecursoNaoEncontradoException(string message) : base(message) { }
}
