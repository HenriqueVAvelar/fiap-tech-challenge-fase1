using System.ComponentModel.DataAnnotations;

namespace Oficina.Application.DTOs.OrdemServico;

public class AdicionarServicoOrdemInputDto
{
    [Range(1, int.MaxValue, ErrorMessage = "O serviço informado é inválido.")]
    public int ServicoId { get; set; }
}