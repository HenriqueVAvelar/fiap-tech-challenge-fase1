namespace Oficina.Domain.Entities;

public class Servico
{
    public int Id { get; private set; }
    public string? Descricao { get; private set; }
    public decimal Valor { get; private set; }
    public bool Ativo { get; private set; }

    private Servico()
    {
    }

    public Servico(string descricao, decimal valor, bool ativo)
    {
        ValidarInvariantes(descricao, valor);

        Descricao = descricao.Trim();
        Valor = valor;
        Ativo = ativo;
    }

    public void Atualizar(string descricao, decimal valor, bool ativo)
    {
        ValidarInvariantes(descricao, valor);

        Descricao = descricao.Trim();
        Valor = valor;
        Ativo = ativo;
    }

    private static void ValidarInvariantes(string descricao, decimal valor)
    {
        if (string.IsNullOrWhiteSpace(descricao))
            throw new ValidacaoDominioException("A descrição do serviço é obrigatória.", nameof(descricao));

        if (valor < 0)
            throw new ValidacaoDominioException("O valor do serviço não pode ser negativo.", nameof(valor));
    }
}
