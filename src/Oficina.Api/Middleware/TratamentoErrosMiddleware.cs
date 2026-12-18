namespace Oficina.Api.Middleware;

/// <summary>
/// Middleware global: converte as exceções de domínio e de aplicação em respostas HTTP
/// (400, 404 e 409), de modo que os controllers não precisem de try/catch.
/// Exceções não mapeadas continuam subindo e resultam em 500.
/// </summary>
public class TratamentoErrosMiddleware
{
    private readonly RequestDelegate _next;

    public TratamentoErrosMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex) when (ObterStatusCode(ex) is not null && !context.Response.HasStarted)
        {
            context.Response.Clear();
            context.Response.StatusCode = ObterStatusCode(ex)!.Value;
            context.Response.ContentType = "text/plain; charset=utf-8";

            await context.Response.WriteAsync(ex.Message, context.RequestAborted);
        }
    }

    private static int? ObterStatusCode(Exception ex) => ex switch
    {
        RecursoNaoEncontradoException => StatusCodes.Status404NotFound,
        EntidadeDominioNaoEncontradaException => StatusCodes.Status404NotFound,
        ValidacaoAplicacaoException => StatusCodes.Status400BadRequest,
        ValidacaoAplicacaoIntervaloException => StatusCodes.Status400BadRequest,
        ValidacaoDominioException => StatusCodes.Status400BadRequest,
        ValidacaoDominioIntervaloException => StatusCodes.Status400BadRequest,
        ConflitoAplicacaoException => StatusCodes.Status409Conflict,
        RegraDeDominioException => StatusCodes.Status409Conflict,
        _ => null
    };
}
