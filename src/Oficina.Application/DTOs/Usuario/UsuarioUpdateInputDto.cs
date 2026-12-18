using Oficina.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Oficina.Application.DTOs.Usuario;

public class UsuarioUpdateInputDto
{
    [Required(ErrorMessage = "O nome é obrigatório.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "O nome de usuário é obrigatório.")]
    public string UserName { get; set; } = string.Empty;

    public string? Senha { get; set; }

    [Required(ErrorMessage = "O perfil é obrigatório.")]
    [EnumDataType(typeof(EnumsUsuario.PerfilUsuario), ErrorMessage = "O perfil informado é inválido.")]
    public EnumsUsuario.PerfilUsuario? Perfil { get; set; }
}
