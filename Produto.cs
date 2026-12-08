
using System.ComponentModel.DataAnnotations;

namespace TesteApi;

public class Produto
{
    public int Id { get; private set; }

    [Required(ErrorMessage = "O nome do produto não pode ser nulo!")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "O preço é obrigatório!")]
    [Range(0.01, double.MaxValue, ErrorMessage = "O preço tem que ser maior que 0.")]
    public decimal Preco { get; set; }

    [Required(ErrorMessage = "O nome da categoria não pode ser nula!")]
    public string Categoria { get; set; } = string.Empty;

    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
}

public record ProdutoRequestDto(string Nome, decimal Preco, string Categoria);
public record ProdutoResponseDto(int Id, string Nome, decimal Preco, string Categoria, string Vendedor);