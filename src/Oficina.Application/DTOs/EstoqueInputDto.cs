using System.ComponentModel.DataAnnotations;

namespace Oficina.Application.DTOs;

public class EstoqueInputDto
{
    [Range(1, int.MaxValue, ErrorMessage = "O item de catálogo informado é inválido.")]
    public int CatalogoId { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "A quantidade não pode ser negativa.")]
    public int Quantidade { get; set; }
}
