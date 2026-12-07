using Microsoft.AspNetCore.Mvc;

namespace Oficina.Api.Controllers;

/// <summary>
/// Base dos controllers. O tratamento de exceções de negócio (400, 404 e 409)
/// é feito pelo <see cref="Middleware.TratamentoErrosMiddleware"/>.
/// </summary>
public abstract class ApiControllerBase : ControllerBase
{
}
