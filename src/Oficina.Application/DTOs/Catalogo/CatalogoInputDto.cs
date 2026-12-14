using Oficina.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Oficina.Application.DTOs.Catalogo;

public class CatalogoInputDto
{
    [Required(ErrorMessage = "O nome é obrigatório.")]
    public string Nome { get; set; } = string.Empty;

    [Range(0, 999999999.99, ErrorMessage = "O preço não pode ser negativo.")]
    public decimal Preco { get; set; }

    [Required]
    public EnumsConsumivel.TipoConsumivel Tipo { get; set; }

    [Required]
    public bool Ativo { get; set; }

    public string? Descricao { get; set; }
}
