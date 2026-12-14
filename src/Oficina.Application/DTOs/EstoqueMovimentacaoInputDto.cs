using System.ComponentModel.DataAnnotations;

namespace Oficina.Application.DTOs;

public class EstoqueMovimentacaoInputDto
{
    [Range(1, int.MaxValue, ErrorMessage = "A quantidade deve ser maior que zero.")]
    public int Quantidade { get; set; }
}
