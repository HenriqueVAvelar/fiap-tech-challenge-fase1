namespace Oficina.Domain.Entities;

public class Estoque
{
    public int Id { get; set; }
    public int CatalogoId { get; set; }
    public int Quantidade { get; set; }
    public Catalogo Catalogo { get; set; }

        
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

    public bool PossuiSaldoPara(int quantidade) => quantidade <= Quantidade;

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
