using Oficina.Application.DTOs;
using Oficina.Application.Exceptions;
using Oficina.Application.Validation;

namespace Oficina.Application.UnitTests.Validation;

public class ValidadorDeEntradaTests
{
    [Fact]
    public void Validar_DeveAceitarDtoValido()
    {
        var dto = new ServicoInputDto { Descricao = "Troca de óleo", Valor = 100m, Ativo = true };

        var ex = Record.Exception(() => ValidadorDeEntrada.Validar(dto));

        Assert.Null(ex);
    }

    [Fact]
    public void Validar_DeveLancarExcecao_QuandoDtoNulo()
    {
        Assert.Throws<ValidacaoAplicacaoException>(() => ValidadorDeEntrada.Validar<ServicoInputDto>(null));
    }

    [Fact]
    public void Validar_DeveReunirTodasAsMensagensDeErro()
    {
        var dto = new ServicoInputDto { Descricao = "  ", Valor = -1m };

        var ex = Assert.Throws<ValidacaoAplicacaoException>(() => ValidadorDeEntrada.Validar(dto));

        Assert.Contains("A descrição do serviço é obrigatória.", ex.Message);
        Assert.Contains("O valor do serviço não pode ser negativo.", ex.Message);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public void Validar_DeveRejeitarIdentificadorNaoPositivo(int clienteId)
    {
        var dto = new VeiculoInputDto { ClienteId = clienteId, Placa = "ABC1D23", Marca = "Fiat", Modelo = "Uno", Ano = 2020 };

        var ex = Assert.Throws<ValidacaoAplicacaoException>(() => ValidadorDeEntrada.Validar(dto));

        Assert.Contains("O cliente informado é inválido.", ex.Message);
    }
}
