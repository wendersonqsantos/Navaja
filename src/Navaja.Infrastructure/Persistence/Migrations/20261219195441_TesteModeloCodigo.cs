using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Navaja.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261219195441_TesteModeloCodigo : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "CodigosVerificacao",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                ClienteId = table.Column<Guid>(type: "uuid", nullable: false),
                Telefone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                VersaoTelefone = table.Column<int>(type: "integer", nullable: false),
                CodigoHash = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                Canal = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                CriadoEm = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                ExpiraEm = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UltimoEnvioEm = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                Tentativas = table.Column<int>(type: "integer", nullable: false),
                Utilizado = table.Column<bool>(type: "boolean", nullable: false),
                UtilizadoEm = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                Invalidado = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CodigosVerificacao", x => x.Id);
                table.ForeignKey(
                    name: "FK_CodigosVerificacao_Clientes_ClienteId",
                    column: x => x.ClienteId,
                    principalTable: "Clientes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_CodigosVerificacao_ClienteId_CriadoEm",
            table: "CodigosVerificacao",
            columns: new[] { "ClienteId", "CriadoEm" });

        migrationBuilder.CreateIndex(
            name: "IX_CodigosVerificacao_Telefone",
            table: "CodigosVerificacao",
            column: "Telefone");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "CodigosVerificacao");
    }
}
