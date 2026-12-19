using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Navaja.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261219143223_Inicial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Barbeiros",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Nome = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Telefone = table.Column<string>(type: "text", nullable: true),
                Ativo = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Barbeiros", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Clientes",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Nome = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Telefone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                Email = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Clientes", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Servicos",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Nome = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Descricao = table.Column<string>(type: "text", nullable: true),
                Preco = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                DuracaoMinutos = table.Column<int>(type: "integer", nullable: false),
                Ativo = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Servicos", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "HorariosTrabalho",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                BarbeiroId = table.Column<Guid>(type: "uuid", nullable: false),
                DiaSemana = table.Column<int>(type: "integer", nullable: false),
                Inicio = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                Fim = table.Column<TimeOnly>(type: "time without time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_HorariosTrabalho", x => x.Id);
                table.ForeignKey(
                    name: "FK_HorariosTrabalho_Barbeiros_BarbeiroId",
                    column: x => x.BarbeiroId,
                    principalTable: "Barbeiros",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Agendamentos",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                ClienteId = table.Column<Guid>(type: "uuid", nullable: false),
                BarbeiroId = table.Column<Guid>(type: "uuid", nullable: false),
                ServicoId = table.Column<Guid>(type: "uuid", nullable: false),
                Inicio = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                Fim = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                ValorTotal = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                CriadoEm = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Agendamentos", x => x.Id);
                table.ForeignKey(
                    name: "FK_Agendamentos_Barbeiros_BarbeiroId",
                    column: x => x.BarbeiroId,
                    principalTable: "Barbeiros",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Agendamentos_Clientes_ClienteId",
                    column: x => x.ClienteId,
                    principalTable: "Clientes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Agendamentos_Servicos_ServicoId",
                    column: x => x.ServicoId,
                    principalTable: "Servicos",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "BarbeiroServicos",
            columns: table => new
            {
                BarbeiroId = table.Column<Guid>(type: "uuid", nullable: false),
                ServicoId = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_BarbeiroServicos", x => new { x.BarbeiroId, x.ServicoId });
                table.ForeignKey(
                    name: "FK_BarbeiroServicos_Barbeiros_BarbeiroId",
                    column: x => x.BarbeiroId,
                    principalTable: "Barbeiros",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_BarbeiroServicos_Servicos_ServicoId",
                    column: x => x.ServicoId,
                    principalTable: "Servicos",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Pagamentos",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                AgendamentoId = table.Column<Guid>(type: "uuid", nullable: false),
                Valor = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                Tipo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                Metodo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                MercadoPagoId = table.Column<string>(type: "text", nullable: true),
                CriadoEm = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Pagamentos", x => x.Id);
                table.ForeignKey(
                    name: "FK_Pagamentos_Agendamentos_AgendamentoId",
                    column: x => x.AgendamentoId,
                    principalTable: "Agendamentos",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Agendamentos_BarbeiroId_Inicio",
            table: "Agendamentos",
            columns: new[] { "BarbeiroId", "Inicio" });

        migrationBuilder.CreateIndex(
            name: "IX_Agendamentos_ClienteId",
            table: "Agendamentos",
            column: "ClienteId");

        migrationBuilder.CreateIndex(
            name: "IX_Agendamentos_ServicoId",
            table: "Agendamentos",
            column: "ServicoId");

        migrationBuilder.CreateIndex(
            name: "IX_BarbeiroServicos_ServicoId",
            table: "BarbeiroServicos",
            column: "ServicoId");

        migrationBuilder.CreateIndex(
            name: "IX_Clientes_Telefone",
            table: "Clientes",
            column: "Telefone");

        migrationBuilder.CreateIndex(
            name: "IX_HorariosTrabalho_BarbeiroId",
            table: "HorariosTrabalho",
            column: "BarbeiroId");

        migrationBuilder.CreateIndex(
            name: "IX_Pagamentos_AgendamentoId",
            table: "Pagamentos",
            column: "AgendamentoId");

        migrationBuilder.CreateIndex(
            name: "IX_Pagamentos_MercadoPagoId",
            table: "Pagamentos",
            column: "MercadoPagoId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "BarbeiroServicos");

        migrationBuilder.DropTable(
            name: "HorariosTrabalho");

        migrationBuilder.DropTable(
            name: "Pagamentos");

        migrationBuilder.DropTable(
            name: "Agendamentos");

        migrationBuilder.DropTable(
            name: "Barbeiros");

        migrationBuilder.DropTable(
            name: "Clientes");

        migrationBuilder.DropTable(
            name: "Servicos");
    }
}
