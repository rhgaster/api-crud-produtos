using System.ComponentModel.DataAnnotations;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Lista simulando um banco de dados em memória
var produtos = new Dictionary<int, Produto> {
    [1] = new Produto { Id = 1, Nome = "Teclado Mecânico", Preco = 250.00m, Categoria = "Periféricos" },
    [2] = new Produto { Id = 2, Nome = "Mouse Gamer", Preco = 120.00m, Categoria = "Periféricos" },
    [3] = new Produto { Id = 3, Nome = "Monitor", Preco = 900.00m, Categoria = "Monitores" },
    [4] = new Produto { Id = 4, Nome = "Headset Gamer", Preco = 200m, Categoria = "Periféricos" },
    [5] = new Produto { Id = 5, Nome = "Webcam", Preco = 230m, Categoria = "Periféricos" }
};

app.MapGet("/", () => "Bem-vindo à minha API de Produtos!");

app.MapGet("/produtos", () => produtos.Values);

app.MapGet("/produtos/{id}", (int id) => 
{
    var produto = produtos.FirstOrDefault(p => p.Key == id);
    return produto.Value is not null ? Results.Ok(produto) : Results.NotFound("Produto não existe!");
});

app.MapPost("/produtos", (Produto novoProduto) =>
{
    if (produtos.All(p => p.Key != novoProduto.Id))
    {
        produtos.Add(novoProduto.Id, novoProduto);
        return Results.Created($"/produtos/{novoProduto.Id}", novoProduto);
    }

    return Results.Conflict("Esse id já existe!");
});

app.MapPut("/produtos", (Produto produtoModificado) =>
{
    if (produtos.TryGetValue(produtoModificado.Id, out var modificado))
    {
        produtos[modificado.Id] = produtoModificado;
        return Results.Ok(produtoModificado);
    }
    return Results.NotFound("Esse produto não existe.");
});

app.MapDelete("/produtos/{id}", (int id) =>
{
    if (produtos.ContainsKey(id))
    {
        produtos.Remove(id);
        return Results.Ok("Produto deletado com sucesso!");
    }
    return Results.NotFound("Esse produto não existe.");
});

app.Run();

public class Produto
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public decimal Preco { get; set; }
    public string Categoria { get; set; } 
}
