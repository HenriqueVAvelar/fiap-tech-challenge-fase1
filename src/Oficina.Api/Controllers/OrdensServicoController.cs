using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Oficina.Application.DTOs.OrdemServico;
using Oficina.Application.Interfaces;
using Oficina.Domain.Enums;

namespace Oficina.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class OrdensServicoController : ApiControllerBase
{
    private const string Administrador = nameof(EnumsUsuario.PerfilUsuario.Administrador);
    private const string AdministradorOuMecanico = Administrador + "," + nameof(EnumsUsuario.PerfilUsuario.Mecanico);

    private readonly IOrdemServicoService _service;

    public OrdensServicoController(IOrdemServicoService service)
    {
        _service = service;
    }

    [HttpGet]
    [Authorize(Roles = AdministradorOuMecanico)]
    public async Task<IActionResult> GetAll()
        => Ok(await _service.ObterTodosAsync());

    
    [HttpGet("{documento}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetByDocumento(string documento)
        => Ok(await _service.ObterPorDocumentoAsync(DocumentoDaRota(documento)));

    [HttpPost]
    [Authorize(Roles = AdministradorOuMecanico)]
    public async Task<IActionResult> Create([FromBody] CriarOrdemServicoInputDto ordem)
    {
        var criada = await _service.CriarAsync(ordem);

        var documento = new string(ordem.Documento.Where(char.IsDigit).ToArray());

        return CreatedAtAction(nameof(GetByDocumento), new { documento }, criada);
    }

    [HttpPost("{id:int}/servicos")]
    [Authorize(Roles = AdministradorOuMecanico)]
    public async Task<IActionResult> AdicionarServico(int id, [FromBody] AdicionarServicoOrdemInputDto servico)
        => Ok(await _service.AdicionarServicoAsync(id, servico));

    [HttpPost("{id:int}/pecas-insumos")]
    [Authorize(Roles = AdministradorOuMecanico)]
    public async Task<IActionResult> AdicionarPecaInsumo(int id, [FromBody] AdicionarPecaInsumoOrdemInputDto item)
        => Ok(await _service.AdicionarPecaInsumoAsync(id, item));

    [HttpPost("{id:int}/consumir-pecas-insumos")]
    [Authorize(Roles = AdministradorOuMecanico)]
    public async Task<IActionResult> RegistrarConsumo(int id, [FromBody] RegistrarConsumoOrdemInputDto consumo)
        => Ok(await _service.RegistrarConsumoAsync(id, consumo));

    [HttpPost("{id:int}/iniciar-diagnostico")]
    [Authorize(Roles = AdministradorOuMecanico)]
    public async Task<IActionResult> IniciarDiagnostico(int id)
        => Ok(await _service.IniciarDiagnosticoAsync(id));

    [HttpPost("{id:int}/concluir-diagnostico")]
    [Authorize(Roles = AdministradorOuMecanico)]
    public async Task<IActionResult> ConcluirDiagnostico(int id)
        => Ok(await _service.ConcluirDiagnosticoAsync(id));

    [HttpPost("{id:int}/gerar-orcamento")]
    [Authorize(Roles = AdministradorOuMecanico)]
    public async Task<IActionResult> GerarOrcamento(int id)
        => Ok(await _service.GerarOrcamentoAsync(id));

    [HttpPost("{id:int}/disponibilizar-orcamento")]
    [Authorize(Roles = AdministradorOuMecanico)]
    public async Task<IActionResult> DisponibilizarOrcamento(int id)
        => Ok(await _service.DisponibilizarOrcamentoAsync(id));

    /// <summary>
    /// Aprova o orçamento da OS do cliente que está aguardando decisão, identificado pelo CPF/CNPJ.
    /// Se o cliente tiver mais de uma OS aguardando, informe a placa do veículo.
    /// </summary>
    [HttpPost("{documento}/aprovar-orcamento")]
    public async Task<IActionResult> AprovarOrcamento(string documento, [FromQuery] string? placa = null)
        => Ok(await _service.AprovarOrcamentoAsync(DocumentoDaRota(documento), placa));

    /// <summary>
    /// Rejeita o orçamento da OS do cliente que está aguardando decisão, identificado pelo CPF/CNPJ.
    /// Se o cliente tiver mais de uma OS aguardando, informe a placa do veículo.
    /// </summary>
    [HttpPost("{documento}/rejeitar-orcamento")]
    public async Task<IActionResult> RejeitarOrcamento(string documento, [FromQuery] string? placa = null)
        => Ok(await _service.RejeitarOrcamentoAsync(DocumentoDaRota(documento), placa));

    [HttpPost("{id:int}/iniciar-execucao")]
    [Authorize(Roles = AdministradorOuMecanico)]
    public async Task<IActionResult> IniciarExecucao(int id)
        => Ok(await _service.IniciarExecucaoAsync(id));

    [HttpPost("{id:int}/finalizar")]
    [Authorize(Roles = AdministradorOuMecanico)]
    public async Task<IActionResult> Finalizar(int id)
        => Ok(await _service.FinalizarAsync(id));

    [HttpPost("{id:int}/entregar")]
    [Authorize(Roles = AdministradorOuMecanico)]
    public async Task<IActionResult> Entregar(int id)
        => Ok(await _service.EntregarAsync(id));
}
