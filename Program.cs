using Microsoft.EntityFrameworkCore;
using TesteApi;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddValidation();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));

var app = builder.Build();


app.MapGet("/", () => "Bem-vindo à minha API de Produtos!");

app.MapGet("/produtos", async (AppDbContext db) =>
{
    var produtos = await db.Produtos.ToListAsync();
    return Results.Ok(produtos);
});

app.MapGet("/produtos/{id}", async (int id, AppDbContext db) => 
{
    var produto = await db.Produtos.FirstOrDefaultAsync(p => p.Id == id);
    return (produto is not null) ? Results.Ok(produto) : Results.NotFound("Produto não existe!");
});

app.MapPost("/produtos", async (Produto novoProduto, AppDbContext db) =>
{
    db.Produtos.Add(novoProduto);
    await db.SaveChangesAsync();

    return Results.Created($"/produtos/{novoProduto.Id}", novoProduto);
});

app.MapPut("/produtos/{id}", async (int id, Produto produtoModificado, AppDbContext db) =>
{
    var produto = await db.Produtos.FirstOrDefaultAsync(p => p.Id == id);
    if (produto is null) return Results.NotFound("Produto não existe!");

    produto.Nome = produtoModificado.Nome;
    produto.Preco = produtoModificado.Preco;
    produto.Categoria = produtoModificado.Categoria;

    await db.SaveChangesAsync();

    return Results.Ok(produto);

});

app.MapDelete("/produtos/{id}", async (int id, AppDbContext db) =>
{
    var produto = await db.Produtos.FirstOrDefaultAsync(p => p.Id == id);
    if (produto is null) return Results.NotFound("Esse produto não existe!");

    db.Produtos.Remove(produto);

    await db.SaveChangesAsync();

    return Results.Ok("Produto deletado com sucesso!");
});

app.Run();