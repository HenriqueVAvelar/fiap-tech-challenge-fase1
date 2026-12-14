using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Oficina.Api.Extensions;

/// <summary>
/// Mantém o formato padrão (ValidationProblemDetails, 400), mas troca as mensagens técnicas do framework
/// geradas pela leitura do JSON (tipo inválido, corpo ausente) por mensagens em português.
/// As mensagens das anotações dos DTOs já são definidas em português nos próprios DTOs.
/// </summary>
public static class RespostaDeValidacaoExtensions
{
    public static IMvcBuilder UsarRespostaDeValidacaoEmPortugues(this IMvcBuilder builder)
        => builder.ConfigureApiBehaviorOptions(options =>
            options.InvalidModelStateResponseFactory = contexto =>
            {
                var traduzido = new ModelStateDictionary();
                var parametros = contexto.ActionDescriptor.Parameters.Select(p => p.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
                var temErroDeCampo = contexto.ModelState.Keys.Any(k => !parametros.Contains(k) && k.Length > 0);

                foreach (var (chave, entrada) in contexto.ModelState)
                {
                    // Quando o corpo não pôde ser lido, o framework acrescenta "The <parametro> field is required.",
                    // um erro redundante: o erro do campo que falhou já explica o problema.
                    if (temErroDeCampo && parametros.Contains(chave))
                        continue;

                    var campo = chave.StartsWith("$.", StringComparison.Ordinal) ? chave[2..] : chave;

                    foreach (var erro in entrada.Errors)
                        traduzido.AddModelError(campo, Traduzir(campo, erro));
                }

                var fabrica = contexto.HttpContext.RequestServices.GetRequiredService<ProblemDetailsFactory>();
                var detalhes = fabrica.CreateValidationProblemDetails(contexto.HttpContext, traduzido);

                return new BadRequestObjectResult(detalhes)
                {
                    ContentTypes = { "application/problem+json", "application/problem+xml" }
                };
            });

    private static string Traduzir(string campo, ModelError erro)
    {
        var mensagem = erro.ErrorMessage;

        var formatoInvalido = erro.Exception is not null
            || mensagem.StartsWith("The JSON value", StringComparison.Ordinal)
            || mensagem.Contains("is not valid", StringComparison.Ordinal);

        if (formatoInvalido)
            return string.IsNullOrEmpty(campo)
                ? "O corpo da requisição é inválido."
                : $"O valor informado para '{campo}' é inválido.";

        if (mensagem.Contains("non-empty request body", StringComparison.OrdinalIgnoreCase))
            return "O corpo da requisição é obrigatório.";

        return mensagem;
    }
}
