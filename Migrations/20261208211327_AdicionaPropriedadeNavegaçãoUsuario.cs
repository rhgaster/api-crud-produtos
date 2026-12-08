using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TesteApi.Migrations;

/// <inheritdoc />
public partial class _20261208211327_AdicionaPropriedadeNavegaçãoUsuario : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Produtos_Usuarios_UsuarioId",
            table: "Produtos");

        migrationBuilder.AlterColumn<int>(
            name: "UsuarioId",
            table: "Produtos",
            type: "INTEGER",
            nullable: false,
            defaultValue: 0,
            oldClrType: typeof(int),
            oldType: "INTEGER",
            oldNullable: true);

        migrationBuilder.AddForeignKey(
            name: "FK_Produtos_Usuarios_UsuarioId",
            table: "Produtos",
            column: "UsuarioId",
            principalTable: "Usuarios",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Produtos_Usuarios_UsuarioId",
            table: "Produtos");

        migrationBuilder.AlterColumn<int>(
            name: "UsuarioId",
            table: "Produtos",
            type: "INTEGER",
            nullable: true,
            oldClrType: typeof(int),
            oldType: "INTEGER");

        migrationBuilder.AddForeignKey(
            name: "FK_Produtos_Usuarios_UsuarioId",
            table: "Produtos",
            column: "UsuarioId",
            principalTable: "Usuarios",
            principalColumn: "Id");
    }
}
