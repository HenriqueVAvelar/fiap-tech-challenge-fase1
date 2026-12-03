using Oficina.Domain.Entities;
using Oficina.Domain.Enums;
using Oficina.Domain.Exceptions;
using Oficina.Domain.ValueObjects;

namespace Oficina.Domain.UnitTests.Exceptions;

public class ExcecoesDominioTests
{
    [Fact]
    public void DocumentoInvalido_DeveLancarValidacaoDominioException()
    {
        Assert.Throws<ValidacaoDominioException>(() => new Documento("invalido"));
    }

    [Fact]
    public void EstoqueComQuantidadeNegativa_DeveLancarValidacaoDominioIntervaloException()
    {
        Assert.Throws<ValidacaoDominioIntervaloException>(() => new Estoque(-1));
    }

    [Fact]
    public void BaixaSemSaldo_DeveLancarRegraDeDominioException()
    {
        var estoque = new Estoque();

        Assert.Throws<RegraDeDominioException>(() => estoque.Consumir(1));
    }

    [Fact]
    public void ConsumoDeItemInexistente_DeveLancarEntidadeDominioNaoEncontradaException()
    {
        var ordem = new Oficina.Domain.Entities.OrdemServico(1, 1);
        ordem.AdicionarServico(1, "Revisão", 100m);
        ordem.IniciarDiagnostico();
        ordem.ConcluirDiagnostico();
        ordem.GerarOrcamento();
        ordem.DisponibilizarOrcamento();
        ordem.AprovarOrcamento();
        ordem.IniciarExecucao();

        Assert.Throws<EntidadeDominioNaoEncontradaException>(() =>
        {
            ordem.RegistrarConsumoPecasInsumos([999]);
        });
    }
}
