using Microsoft.AspNetCore.Mvc;

namespace Oficina.Api.Controllers;

/// <summary>
/// Base dos controllers. O tratamento de exceções de negócio (400, 404 e 409)
/// é feito pelo <see cref="Middleware.TratamentoErrosMiddleware"/>.
/// </summary>
public abstract class ApiControllerBase : ControllerBase
{
    /// <summary>
    /// Documento recebido na rota. A máscara do CNPJ contém "/", que chega codificada ("%2F")
    /// e o ASP.NET Core não a decodifica no parâmetro de rota; aqui ela é restaurada.
    /// </summary>
    protected static string DocumentoDaRota(string documento) => Uri.UnescapeDataString(documento);
}
