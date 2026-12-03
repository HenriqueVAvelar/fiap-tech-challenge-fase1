namespace Oficina.Domain.Exceptions;

public sealed class EntidadeDominioNaoEncontradaException : System.Collections.Generic.KeyNotFoundException
{
    public EntidadeDominioNaoEncontradaException(string message) : base(message) { }
}
