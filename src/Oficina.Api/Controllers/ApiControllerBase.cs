using Microsoft.AspNetCore.Mvc;

namespace Oficina.Api.Controllers;

/// <summary>
/// Base dos controllers: o método ExecutarAsync roda a ação e transforma as exceções
/// de regra de negócio em respostas HTTP, evitando um try/catch em cada endpoint.
/// </summary>
public abstract class ApiControllerBase : ControllerBase
{
    protected async Task<IActionResult> ExecutarAsync(Func<Task<IActionResult>> acao)
    {
        try
        {
            return await acao();
        }
        catch (RecursoNaoEncontradoException ex)
        {
            return NotFound(ex.Message);
        }
        catch (EntidadeDominioNaoEncontradaException ex)
        {
            return NotFound(ex.Message);
        }
        catch (ValidacaoAplicacaoException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (ValidacaoAplicacaoIntervaloException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (ValidacaoDominioException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (ValidacaoDominioIntervaloException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (ConflitoAplicacaoException ex)
        {
            return Conflict(ex.Message);
        }
        catch (RegraDeDominioException ex)
        {
            return Conflict(ex.Message);
        }
    }
}
