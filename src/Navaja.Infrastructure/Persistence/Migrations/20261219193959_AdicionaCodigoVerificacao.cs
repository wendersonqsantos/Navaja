using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Navaja.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261219193959_AdicionaCodigoVerificacao : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(
            name: "Ativo",
            table: "Clientes",
            type: "boolean",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<bool>(
            name: "TelefoneVerificado",
            table: "Clientes",
            type: "boolean",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<int>(
            name: "VersaoTelefone",
            table: "Clientes",
            type: "integer",
            nullable: false,
            defaultValue: 0);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Ativo",
            table: "Clientes");

        migrationBuilder.DropColumn(
            name: "TelefoneVerificado",
            table: "Clientes");

        migrationBuilder.DropColumn(
            name: "VersaoTelefone",
            table: "Clientes");
    }
}
