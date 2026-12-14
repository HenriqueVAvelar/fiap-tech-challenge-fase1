using Oficina.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Oficina.Application.DTOs.Usuario;

public class UsuarioInputDto
{
    [Required(ErrorMessage = "O nome é obrigatório.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "O nome de usuário é obrigatório.")]
    public string UserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "A senha é obrigatória.")]
    public string Senha { get; set; } = string.Empty;

    [Required(ErrorMessage = "O perfil é obrigatório.")]
    [EnumDataType(typeof(EnumsUsuario.PerfilUsuario), ErrorMessage = "O perfil informado é inválido.")]
    public EnumsUsuario.PerfilUsuario? Perfil { get; set; }
}
