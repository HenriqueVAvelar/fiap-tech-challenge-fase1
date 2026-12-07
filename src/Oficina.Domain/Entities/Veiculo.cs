using Oficina.Domain.ValueObjects;

namespace Oficina.Domain.Entities;

public class Veiculo
{
    public int Id { get; private set; }
    public int ClienteId { get; private set; }
    public Placa Placa { get; private set; }
    public string Marca { get; private set; }
    public string Modelo { get; private set; }
    public int Ano { get; private set; }

    public Cliente? Cliente { get; private set; }

    public Veiculo(int clienteId, Placa placa, string marca, string modelo, int ano)
    {
        ClienteId = clienteId;
        Placa = placa;
        Marca = marca;
        Modelo = modelo;
        Ano = ano;
    }

    public void Atualizar(int clienteId, Placa placa, string marca, string modelo, int ano)
    {
        ClienteId = clienteId;
        Placa = placa;
        Marca = marca;
        Modelo = modelo;
        Ano = ano;
    }
}
