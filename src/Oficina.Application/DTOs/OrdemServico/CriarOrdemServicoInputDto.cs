using System.ComponentModel.DataAnnotations;

namespace Oficina.Application.DTOs.OrdemServico;

public class CriarOrdemServicoInputDto
{
    [Required(ErrorMessage = "O documento é obrigatório.")]
    public string Documento { get; set; } = string.Empty;

    [Required(ErrorMessage = "A placa é obrigatória.")]
    public string Placa { get; set; } = string.Empty;
}