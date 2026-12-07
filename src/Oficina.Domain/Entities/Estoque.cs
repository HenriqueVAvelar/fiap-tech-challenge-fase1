namespace Oficina.Domain.Entities;

public class Estoque
{
    public int Id { get; private set; }
    public int CatalogoId { get; private set; }
    public int Quantidade { get; private set; }
    public Catalogo Catalogo { get; private set; }

        
    private Estoque()
    {
        Catalogo = null!;
    }

    public Estoque(int quantidadeInicial = 0)
    {
        if (quantidadeInicial < 0)
            throw new ValidacaoDominioIntervaloException(nameof(quantidadeInicial),"A quantidade inicial não pode ser negativa.");

        Quantidade = quantidadeInicial;
    }

    public Estoque(int catalogoId, int quantidadeInicial) : this(quantidadeInicial)
    {
        CatalogoId = catalogoId;
    }

    public bool PossuiSaldoPara(int quantidade) => quantidade <= Quantidade;

    public void DefinirQuantidade(int quantidade)
    {
        if (quantidade < 0)
            throw new ValidacaoDominioIntervaloException(nameof(quantidade), "A quantidade não pode ser negativa.");

        Quantidade = quantidade;
    }

    public void RegistrarEntrada(int quantidade)
    {
        if (quantidade <= 0)
            throw new ValidacaoDominioIntervaloException(nameof(quantidade),"A quantidade da entrada deve ser maior que zero.");

        Quantidade += quantidade;
    }

    public void Consumir(int quantidade)
    {
        if (quantidade <= 0)
            throw new ValidacaoDominioIntervaloException(nameof(quantidade),"A quantidade consumida deve ser maior que zero.");

        if (quantidade > Quantidade)
            throw new RegraDeDominioException($"Não é possível consumir {quantidade}. Quantidade em estoque: {Quantidade}.");

        Quantidade -= quantidade;
    }
}
