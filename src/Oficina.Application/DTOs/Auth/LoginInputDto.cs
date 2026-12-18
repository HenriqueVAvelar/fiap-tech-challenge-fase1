using System.ComponentModel.DataAnnotations;

namespace Oficina.Application.DTOs.Auth;

public class LoginInputDto
{
    [Required(ErrorMessage = "O nome de usuário é obrigatório.")]
    public string UserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "A senha é obrigatória.")]
    public string Senha { get; set; } = string.Empty;
}
