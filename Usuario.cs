
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace TesteApi;

public class Usuario
{
    public int Id { get; private set; }

    [Required(ErrorMessage = "O nome de usuario não pode ser nulo!")]
    public string Nome { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "O email do usuario não pode ser nulo!")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "A senha do usuario não pode ser nula!")]
    public string Senha { get; set; } = string.Empty;

    public ICollection<Produto> Produto { get; set; }
}

public record UsuarioRequestDto(string Nome, string Email, string Senha);
public record UsuarioLoginDto(string Email, string Senha);