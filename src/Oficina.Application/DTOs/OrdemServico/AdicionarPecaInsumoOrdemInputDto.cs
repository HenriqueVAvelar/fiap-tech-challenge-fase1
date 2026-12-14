using System.ComponentModel.DataAnnotations;

namespace Oficina.Application.DTOs.OrdemServico;

public class AdicionarPecaInsumoOrdemInputDto
{
    [Range(1, int.MaxValue, ErrorMessage = "O item de catálogo informado é inválido.")]
    public int CatalogoId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "A quantidade deve ser maior que zero.")]
    public int Quantidade { get; set; }
}