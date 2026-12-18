using System.ComponentModel.DataAnnotations;
using Oficina.Application.Exceptions;

namespace Oficina.Application.Validation;

/// <summary>
/// Valida os DTOs de entrada a partir das suas anotações (DataAnnotations) antes de o caso de uso executar.
/// Assim a mesma validação vale para qualquer origem da chamada (API, seed, testes),
/// e todas as mensagens de erro são devolvidas de uma vez.
/// </summary>
public static class ValidadorDeEntrada
{
    public static void Validar<T>(T? dto) where T : class
    {
        if (dto is null)
            throw new ValidacaoAplicacaoException("Os dados informados são obrigatórios.", nameof(dto));

        var erros = new List<ValidationResult>();

        if (Validator.TryValidateObject(dto, new ValidationContext(dto), erros, validateAllProperties: true))
            return;

        var mensagens = erros
            .Select(e => e.ErrorMessage)
            .Where(m => !string.IsNullOrWhiteSpace(m));

        throw new ValidacaoAplicacaoException(string.Join(" ", mensagens), nameof(dto));
    }
}
