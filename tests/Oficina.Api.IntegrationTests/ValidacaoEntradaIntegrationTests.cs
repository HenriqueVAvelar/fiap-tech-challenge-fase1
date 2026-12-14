using System.Net;
using System.Text;
using Oficina.Api.IntegrationTests.Support;
using Oficina.Application.DTOs;

namespace Oficina.Api.IntegrationTests;

/// <summary>
/// Regressão da validação de entrada: campos obrigatórios com mensagem em português,
/// valores de formato inválido tratados e documento mascarado (CNPJ com "/") aceito nas rotas.
/// </summary>
[Collection(ApiCollection.Nome)]
public class ValidacaoEntradaIntegrationTests : IntegrationTestBase
{
    public ValidacaoEntradaIntegrationTests(OficinaApiFactory factory) : base(factory)
    {
    }

    private static StringContent Json(string json) => new(json, Encoding.UTF8, "application/json");

    private async Task DeveRetornar400ComMensagemAsync(string metodo, string rota, string json, string mensagemEsperada)
    {
        var admin = await ClienteAdminAsync();

        var requisicao = new HttpRequestMessage(new HttpMethod(metodo), rota) { Content = Json(json) };
        var resposta = await admin.SendAsync(requisicao);
        var corpo = await resposta.Content.ReadAsStringAsync();

        Assert.True(resposta.StatusCode == HttpStatusCode.BadRequest, $"Esperado 400, recebido {(int)resposta.StatusCode}: {corpo}");
        Assert.True(corpo.Contains(mensagemEsperada), $"Mensagem esperada: {mensagemEsperada}. Corpo: {corpo}");
    }

    [Theory]
    [InlineData("{\"documento\":\"529.982.247-25\"}", "O nome é obrigatório.")]
    [InlineData("{\"nome\":\"\",\"documento\":\"529.982.247-25\"}", "O nome é obrigatório.")]
    [InlineData("{\"nome\":\"Maria\"}", "O documento é obrigatório.")]
    [InlineData("{\"nome\":\"Maria\",\"documento\":\"\"}", "O documento é obrigatório.")]
    public async Task Cliente_Post_CamposObrigatorios_RetornamMensagemEmPortugues(string json, string mensagem)
        => await DeveRetornar400ComMensagemAsync("POST", "/Clientes", json, mensagem);

    [Theory]
    [InlineData("{\"documento\":\"529.982.247-25\"}", "O nome é obrigatório.")]
    [InlineData("{\"nome\":\"Maria\"}", "O documento é obrigatório.")]
    public async Task Cliente_Put_CamposObrigatorios_RetornamMensagemEmPortugues(string json, string mensagem)
        => await DeveRetornar400ComMensagemAsync("PUT", "/Clientes/52998224725", json, mensagem);

    [Theory]
    [InlineData("{\"userName\":\"u1\",\"senha\":\"Abc@1234\",\"perfil\":\"Mecanico\"}", "O nome é obrigatório.")]
    [InlineData("{\"nome\":\"N\",\"senha\":\"Abc@1234\",\"perfil\":\"Mecanico\"}", "O nome de usuário é obrigatório.")]
    [InlineData("{\"nome\":\"N\",\"userName\":\"u1\",\"perfil\":\"Mecanico\"}", "A senha é obrigatória.")]
    [InlineData("{\"nome\":\"N\",\"userName\":\"u1\",\"senha\":\"Abc@1234\"}", "O perfil é obrigatório.")]
    [InlineData("{\"nome\":\"N\",\"userName\":\"u1\",\"senha\":\"Abc@1234\",\"perfil\":\"Inexistente\"}", "O valor informado para 'perfil' é inválido.")]
    public async Task Usuario_Post_CamposObrigatorios_RetornamMensagemEmPortugues(string json, string mensagem)
        => await DeveRetornar400ComMensagemAsync("POST", "/Usuarios", json, mensagem);

    [Theory]
    [InlineData("{\"userName\":\"u1\",\"perfil\":\"Mecanico\"}", "O nome é obrigatório.")]
    [InlineData("{\"nome\":\"N\",\"perfil\":\"Mecanico\"}", "O nome de usuário é obrigatório.")]
    [InlineData("{\"nome\":\"N\",\"userName\":\"u1\"}", "O perfil é obrigatório.")]
    [InlineData("{\"nome\":\"N\",\"userName\":\"u1\",\"perfil\":\"Inexistente\"}", "O valor informado para 'perfil' é inválido.")]
    public async Task Usuario_Put_CamposObrigatorios_RetornamMensagemEmPortugues(string json, string mensagem)
        => await DeveRetornar400ComMensagemAsync("PUT", "/Usuarios/1", json, mensagem);

    [Theory]
    [InlineData("{\"clienteId\":1,\"marca\":\"Fiat\",\"modelo\":\"Uno\",\"ano\":2020}", "A placa é obrigatória.")]
    [InlineData("{\"clienteId\":1,\"placa\":\"ABC1D23\",\"modelo\":\"Uno\",\"ano\":2020}", "A marca é obrigatória.")]
    [InlineData("{\"clienteId\":1,\"placa\":\"ABC1D23\",\"marca\":\"Fiat\",\"ano\":2020}", "O modelo é obrigatório.")]
    [InlineData("{\"placa\":\"ABC1D23\",\"marca\":\"Fiat\",\"modelo\":\"Uno\",\"ano\":2020}", "O cliente informado é inválido.")]
    [InlineData("{\"clienteId\":1,\"placa\":\"ABC1D23\",\"marca\":\"Fiat\",\"modelo\":\"Uno\"}", "O ano deve estar entre 1900 e 2100.")]
    [InlineData("{\"clienteId\":1,\"placa\":\"ABC1D23\",\"marca\":\"Fiat\",\"modelo\":\"Uno\",\"ano\":\"\"}", "O valor informado para 'ano' é inválido.")]
    [InlineData("{\"clienteId\":\"\",\"placa\":\"ABC1D23\",\"marca\":\"Fiat\",\"modelo\":\"Uno\",\"ano\":2020}", "O valor informado para 'clienteId' é inválido.")]
    public async Task Veiculo_Post_CamposObrigatorios_RetornamMensagemEmPortugues(string json, string mensagem)
        => await DeveRetornar400ComMensagemAsync("POST", "/Veiculos", json, mensagem);

    [Theory]
    [InlineData("{\"clienteId\":1,\"marca\":\"Fiat\",\"modelo\":\"Uno\",\"ano\":2020}", "A placa é obrigatória.")]
    [InlineData("{\"clienteId\":1,\"placa\":\"ABC1D23\",\"modelo\":\"Uno\",\"ano\":2020}", "A marca é obrigatória.")]
    [InlineData("{\"clienteId\":1,\"placa\":\"ABC1D23\",\"marca\":\"Fiat\",\"ano\":2020}", "O modelo é obrigatório.")]
    [InlineData("{\"clienteId\":1,\"placa\":\"ABC1D23\",\"marca\":\"Fiat\",\"modelo\":\"Uno\",\"ano\":\"\"}", "O valor informado para 'ano' é inválido.")]
    public async Task Veiculo_Put_CamposObrigatorios_RetornamMensagemEmPortugues(string json, string mensagem)
        => await DeveRetornar400ComMensagemAsync("PUT", "/Veiculos/ABC1D23", json, mensagem);

    [Fact]
    public async Task Post_SemCorpo_RetornaMensagemEmPortugues()
    {
        var admin = await ClienteAdminAsync();

        var resposta = await admin.PostAsync("/Clientes", new StringContent("", Encoding.UTF8, "application/json"));
        var corpo = await resposta.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        Assert.Contains("O corpo da requisição é obrigatório.", corpo);
    }

    [Fact]
    public async Task Cliente_ComCnpjMascaradoNaRota_ConsultaAtualizaERemove()
    {
        var admin = await ClienteAdminAsync();
        var cnpj = DadosDeTeste.Cnpj();
        var mascarado = $"{cnpj[..2]}.{cnpj[2..5]}.{cnpj[5..8]}/{cnpj[8..12]}-{cnpj[12..]}";
        var rota = $"/Clientes/{Uri.EscapeDataString(mascarado)}";

        await (await admin.PostJsonAsync("/Clientes", new ClienteInputDto { Nome = "Empresa", Documento = mascarado }))
            .DeveTerStatusAsync(HttpStatusCode.Created);

        await (await admin.GetAsync(rota)).DeveTerStatusAsync(HttpStatusCode.OK);

        await (await admin.PutJsonAsync(rota, new ClienteInputDto { Nome = "Empresa Atualizada", Documento = mascarado }))
            .DeveTerStatusAsync(HttpStatusCode.NoContent);

        await (await admin.DeleteAsync(rota)).DeveTerStatusAsync(HttpStatusCode.NoContent);
        await (await admin.GetAsync(rota)).DeveTerStatusAsync(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Cliente_ComCpfMascaradoNaRota_ConsultaAtualizaERemove()
    {
        var admin = await ClienteAdminAsync();
        var cpf = DadosDeTeste.Cpf();
        var mascarado = DadosDeTeste.FormatarCpf(cpf);
        var rota = $"/Clientes/{Uri.EscapeDataString(mascarado)}";

        await (await admin.PostJsonAsync("/Clientes", new ClienteInputDto { Nome = "Pessoa", Documento = mascarado }))
            .DeveTerStatusAsync(HttpStatusCode.Created);

        await (await admin.GetAsync(rota)).DeveTerStatusAsync(HttpStatusCode.OK);

        await (await admin.PutJsonAsync(rota, new ClienteInputDto { Nome = "Pessoa Atualizada", Documento = mascarado }))
            .DeveTerStatusAsync(HttpStatusCode.NoContent);

        await (await admin.DeleteAsync(rota)).DeveTerStatusAsync(HttpStatusCode.NoContent);
    }
}
