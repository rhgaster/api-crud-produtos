using BCrypt.Net;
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

app.MapPost("/produtos", async (ProdutoRequestDto novoProduto, AppDbContext db) =>
{
    var produto = new Produto
    {
        Nome = novoProduto.Nome,
        Preco = novoProduto.Preco,
        Categoria = novoProduto.Categoria
    };

    db.Produtos.Add(produto);
    await db.SaveChangesAsync();

    return Results.Created($"/produtos/{produto.Id}", novoProduto);
});

app.MapPut("/produtos/{id}", async (int id, ProdutoRequestDto produtoModificado, AppDbContext db) =>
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

app.MapPost("/usuarios", async (UsuarioRequestDto novoUsuario, AppDbContext db) =>
{
    if (db.Usuarios.Any(u => u.Email == novoUsuario.Email)) return Results.Conflict("Esse email já está cadastrado!");

    string senhaHash = BCrypt.Net.BCrypt.HashPassword(novoUsuario.Senha);

    var usuario = new Usuario
    {
        Nome = novoUsuario.Nome,
        Email = novoUsuario.Email,
        Senha = senhaHash
    };

    db.Usuarios.Add(usuario);
    await db.SaveChangesAsync();

    return Results.Created($"/usuarios/{usuario.Id}", new { usuario.Id, usuario.Nome, usuario.Email });
});

app.MapPost("/login", async (UsuarioLoginDto loginUsuario, AppDbContext db) =>
{
    var usuario = await db.Usuarios.FirstOrDefaultAsync(u => u.Email == loginUsuario.Email);
    if (usuario is null) return Results.Unauthorized();

    bool senhaCorreta = BCrypt.Net.BCrypt.Verify(loginUsuario.Senha, usuario.Senha);
    if (!senhaCorreta) return Results.Unauthorized();

    return Results.Ok();
});

app.Run();