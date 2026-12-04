using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TesteApi.Migrations;

/// <inheritdoc />
public partial class _20261204192101_AdicionaTabelaUsuarios : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "UsuarioId",
            table: "Produtos",
            type: "INTEGER",
            nullable: true);

        migrationBuilder.CreateTable(
            name: "Usuarios",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Nome = table.Column<string>(type: "TEXT", nullable: false),
                Senha = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Usuarios", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Produtos_UsuarioId",
            table: "Produtos",
            column: "UsuarioId");

        migrationBuilder.AddForeignKey(
            name: "FK_Produtos_Usuarios_UsuarioId",
            table: "Produtos",
            column: "UsuarioId",
            principalTable: "Usuarios",
            principalColumn: "Id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Produtos_Usuarios_UsuarioId",
            table: "Produtos");

        migrationBuilder.DropTable(
            name: "Usuarios");

        migrationBuilder.DropIndex(
            name: "IX_Produtos_UsuarioId",
            table: "Produtos");

        migrationBuilder.DropColumn(
            name: "UsuarioId",
            table: "Produtos");
    }
}
