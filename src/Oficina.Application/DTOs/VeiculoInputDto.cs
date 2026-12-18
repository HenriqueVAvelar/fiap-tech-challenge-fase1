using System.ComponentModel.DataAnnotations;

namespace Oficina.Application.DTOs;

public class VeiculoInputDto
{
    [Range(1, int.MaxValue, ErrorMessage = "O cliente informado é inválido.")]
    public int ClienteId { get; set; }

    [Required(ErrorMessage = "A placa é obrigatória.")]
    public string Placa { get; set; } = string.Empty;

    [Required(ErrorMessage = "A marca é obrigatória.")]
    public string Marca { get; set; } = string.Empty;

    [Required(ErrorMessage = "O modelo é obrigatório.")]
    public string Modelo { get; set; } = string.Empty;

    [Range(1900, 2100, ErrorMessage = "O ano deve estar entre 1900 e 2100.")]
    public int Ano { get; set; }
}
