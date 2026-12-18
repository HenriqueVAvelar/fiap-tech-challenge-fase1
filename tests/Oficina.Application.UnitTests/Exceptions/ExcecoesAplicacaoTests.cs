using Oficina.Application.DTOs;
using Oficina.Application.Exceptions;
using Oficina.Application.Services;
using Oficina.Application.UnitTests.Fakes;

namespace Oficina.Application.UnitTests.Exceptions;

public class ExcecoesAplicacaoTests
{
    [Fact]
    public async Task ServicoComDescricaoVazia_DeveLancarValidacaoAplicacaoException()
    {
        var service = new ServicoService(new FakeServicoRepository(), CadastroFakes.CriarMapper());

        await Assert.ThrowsAsync<ValidacaoAplicacaoException>(
            () => service.CriarAsync(new ServicoInputDto { Descricao = "", Valor = 10m }));
    }

    [Fact]
    public async Task VeiculoComClienteInexistente_DeveLancarRecursoNaoEncontradoException()
    {
        var service = new VeiculoService(
            new FakeVeiculoRepository(),
            new FakeClienteRepository(),
            CadastroFakes.CriarMapper());

        await Assert.ThrowsAsync<RecursoNaoEncontradoException>(
            () => service.CriarAsync(new VeiculoInputDto
            {
                ClienteId = 99,
                Placa = "ABC1234",
                Marca = "Fiat",
                Modelo = "Uno",
                Ano = 2020
            }));
    }
}
