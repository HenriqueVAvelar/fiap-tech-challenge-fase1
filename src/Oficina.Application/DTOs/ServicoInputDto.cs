using System.ComponentModel.DataAnnotations;

namespace Oficina.Application.DTOs;

public class ServicoInputDto
{
    [Required(ErrorMessage = "A descrição do serviço é obrigatória.")]
    public string Descricao { get; set; } = string.Empty;

    [Range(0, 999999999.99, ErrorMessage = "O valor do serviço não pode ser negativo.")]
    public decimal Valor { get; set; }

    [Required]
    public bool Ativo { get; set; }
}
