using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

using TesteApi;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddValidation();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));

var jwtKey = builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key não encontrado");
var keyBytes = Encoding.ASCII.GetBytes(jwtKey);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(keyBytes),
        ValidateIssuer = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidateAudience = true,
        ValidAudience = builder.Configuration["Jwt:Audience"]
    };
});

builder.Services.AddAuthorization();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseAuthentication();
app.UseAuthorization();


app.MapGet("/", () => "Bem-vindo à minha API de Produtos!");

app.MapGet("/produtos", async (AppDbContext db) =>
{
    var produtos = await db.Produtos.Select(p => new ProdutoResponseDto(p.Id, p.Nome, p.Preco, p.Categoria, p.Usuario!.Nome)).ToListAsync();
    return Results.Ok(produtos);
});

app.MapGet("/produtos/{id}", async (int id, AppDbContext db) => 
{
    var produto = await db.Produtos
    .Where(p => p.Id == id)
    .Select(p => new ProdutoResponseDto(p.Id, p.Nome, p.Preco, p.Categoria, p.Usuario!.Nome))
    .FirstOrDefaultAsync();
    return (produto is not null) ? Results.Ok(produto) : Results.NotFound("Produto não existe!");
});

app.MapPost("/produtos", async (ProdutoRequestDto novoProduto, AppDbContext db, ClaimsPrincipal usuario) =>
{
    var emailUsuario = usuario.FindFirstValue(ClaimTypes.Name);
    if (emailUsuario is null) return Results.Unauthorized();

    var usuarioLogado = await db.Usuarios.FirstOrDefaultAsync(u => u.Email == emailUsuario);
    if (usuarioLogado is null) return Results.Unauthorized();

    var produto = new Produto
    {
        Nome = novoProduto.Nome,
        Preco = novoProduto.Preco,
        Categoria = novoProduto.Categoria,
        UsuarioId = usuarioLogado.Id
    };

    db.Produtos.Add(produto);
    await db.SaveChangesAsync();

    return Results.Created($"/produtos/{produto.Id}", novoProduto);
}).RequireAuthorization();

app.MapPut("/produtos/{id}", async (int id, ProdutoRequestDto produtoModificado, AppDbContext db, ClaimsPrincipal usuario) =>
{
    var emailUsuario = usuario.FindFirstValue(ClaimTypes.Name);
    if (emailUsuario is null) return Results.Unauthorized();

    var usuarioLogado = await db.Usuarios.FirstOrDefaultAsync(u => u.Email == emailUsuario);
    if (usuarioLogado is null) return Results.Unauthorized();

    var produto = await db.Produtos.FirstOrDefaultAsync(p => p.Id == id);
    if (produto is null) return Results.NotFound("Produto não existe!");

    if (produto.UsuarioId != usuarioLogado.Id) return Results.Unauthorized();

    produto.Nome = produtoModificado.Nome;
    produto.Preco = produtoModificado.Preco;
    produto.Categoria = produtoModificado.Categoria;

    await db.SaveChangesAsync();

    var produtoResponse = new ProdutoResponseDto(produto.Id, produto.Nome, produto.Preco, produto.Categoria, produto.Usuario!.Nome);
    return Results.Ok(produtoResponse);

}).RequireAuthorization();

app.MapDelete("/produtos/{id}", async (int id, AppDbContext db, ClaimsPrincipal usuario) =>
{
    var emailUsuario = usuario.FindFirstValue(ClaimTypes.Name);
    if (emailUsuario is null) return Results.Unauthorized();

    var usuarioLogado = await db.Usuarios.FirstOrDefaultAsync(u => u.Email == emailUsuario);
    if (usuarioLogado is null) return Results.Unauthorized();

    var produto = await db.Produtos.FirstOrDefaultAsync(p => p.Id == id);
    if (produto is null) return Results.NotFound("Produto não existe!");

    if (produto.UsuarioId != usuarioLogado.Id) return Results.Unauthorized();

    db.Produtos.Remove(produto);

    await db.SaveChangesAsync();

    return Results.Ok("Produto deletado com sucesso!");
}).RequireAuthorization();

app.MapPost("/usuarios", async (UsuarioRequestDto novoUsuario, AppDbContext db) =>
{
    if (await db.Usuarios.AnyAsync(u => u.Email == novoUsuario.Email)) return Results.Conflict("Esse email já está cadastrado!");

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

app.MapPost("/login", async (UsuarioLoginDto loginUsuario, AppDbContext db, IConfiguration configuration) =>
{
    var usuario = await db.Usuarios.FirstOrDefaultAsync(u => u.Email == loginUsuario.Email);
    if (usuario is null) return Results.Unauthorized();

    bool senhaCorreta = BCrypt.Net.BCrypt.Verify(loginUsuario.Senha, usuario.Senha);
    if (!senhaCorreta) return Results.Unauthorized();

    var tokenHandler = new JwtSecurityTokenHandler();
    var key = Encoding.ASCII.GetBytes(configuration["Jwt:Key"]!);
    
    var tokenDescriptor = new SecurityTokenDescriptor
    {
        Subject = new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, usuario.Email) }),
        Expires = DateTime.UtcNow.AddHours(2), 
        Issuer = configuration["Jwt:Issuer"],
        Audience = configuration["Jwt:Audience"],
        SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
    };

    var token = tokenHandler.CreateToken(tokenDescriptor);
    var tokenString = tokenHandler.WriteToken(token);

    return Results.Ok(new { Token = tokenString });
});

app.Run();