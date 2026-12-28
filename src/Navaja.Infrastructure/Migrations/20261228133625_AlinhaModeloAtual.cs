using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Navaja.Infrastructure.Migrations;

public partial class _20261228133625_AlinhaModeloAtual : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Agendamentos_Barbeiros_BarbeiroId",
            table: "Agendamentos");

        migrationBuilder.DropForeignKey(
            name: "FK_Agendamentos_Clientes_ClienteId",
            table: "Agendamentos");

        migrationBuilder.DropForeignKey(
            name: "FK_Agendamentos_Servicos_ServicoId",
            table: "Agendamentos");

        migrationBuilder.DropForeignKey(
            name: "FK_HorariosTrabalho_Barbeiros_BarbeiroId",
            table: "HorariosTrabalho");

        migrationBuilder.DropIndex(
            name: "IX_HorariosTrabalho_BarbeiroId",
            table: "HorariosTrabalho");

        migrationBuilder.DropIndex(
            name: "IX_Agendamentos_ClienteId",
            table: "Agendamentos");

        migrationBuilder.DropColumn(
            name: "ClienteId",
            table: "Agendamentos");

        migrationBuilder.AddColumn<Guid>(
            name: "VinculoId",
            table: "Agendamentos",
            type: "uuid",
            nullable: false);

        migrationBuilder.AddColumn<Guid>(
            name: "BarbeariaId",
            table: "Servicos",
            type: "uuid",
            nullable: false);

        migrationBuilder.AlterColumn<string>(
            name: "DiaSemana",
            table: "HorariosTrabalho",
            type: "character varying(20)",
            maxLength: 20,
            nullable: false,
            oldClrType: typeof(int),
            oldType: "integer");

        migrationBuilder.AddColumn<Guid>(
            name: "BarbeariaId",
            table: "Barbeiros",
            type: "uuid",
            nullable: false);

        migrationBuilder.CreateTable(
            name: "Barbearias",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Nome = table.Column<string>(type: "text", nullable: false),
                PrazoCancelamentoHoras = table.Column<int>(type: "integer", nullable: false),
                ValidadeCreditoDias = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Barbearias", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "BloqueiosHorario",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                BarbeariaId = table.Column<Guid>(type: "uuid", nullable: false),
                BarbeiroId = table.Column<Guid>(type: "uuid", nullable: true),
                Inicio = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                Fim = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                Motivo = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                CriadoEm = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                Ativo = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_BloqueiosHorario", x => x.Id);

                table.ForeignKey(
                    name: "FK_BloqueiosHorario_Barbearias_BarbeariaId",
                    column: x => x.BarbeariaId,
                    principalTable: "Barbearias",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);

                table.ForeignKey(
                    name: "FK_BloqueiosHorario_Barbeiros_BarbeiroId",
                    column: x => x.BarbeiroId,
                    principalTable: "Barbeiros",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Vinculos",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                ClienteId = table.Column<Guid>(type: "uuid", nullable: false),
                BarbeariaId = table.Column<Guid>(type: "uuid", nullable: false),
                DataVinculo = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                Ativo = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Vinculos", x => x.Id);

                table.ForeignKey(
                    name: "FK_Vinculos_Barbearias_BarbeariaId",
                    column: x => x.BarbeariaId,
                    principalTable: "Barbearias",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);

                table.ForeignKey(
                    name: "FK_Vinculos_Clientes_ClienteId",
                    column: x => x.ClienteId,
                    principalTable: "Clientes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "HistoricosVinculos",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                VinculoId = table.Column<Guid>(type: "uuid", nullable: false),
                TipoEvento = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                DataEvento = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                Motivo = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_HistoricosVinculos", x => x.Id);

                table.ForeignKey(
                    name: "FK_HistoricosVinculos_Vinculos_VinculoId",
                    column: x => x.VinculoId,
                    principalTable: "Vinculos",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Servicos_BarbeariaId",
            table: "Servicos",
            column: "BarbeariaId");

        migrationBuilder.CreateIndex(
            name: "IX_HorariosTrabalho_BarbeiroId_DiaSemana",
            table: "HorariosTrabalho",
            columns: new[] { "BarbeiroId", "DiaSemana" });

        migrationBuilder.CreateIndex(
            name: "IX_Barbeiros_BarbeariaId",
            table: "Barbeiros",
            column: "BarbeariaId");

        migrationBuilder.CreateIndex(
            name: "IX_Agendamentos_VinculoId_Inicio",
            table: "Agendamentos",
            columns: new[] { "VinculoId", "Inicio" });

        migrationBuilder.CreateIndex(
            name: "IX_BloqueiosHorario_BarbeariaId_Inicio",
            table: "BloqueiosHorario",
            columns: new[] { "BarbeariaId", "Inicio" });

        migrationBuilder.CreateIndex(
            name: "IX_BloqueiosHorario_BarbeiroId_Inicio",
            table: "BloqueiosHorario",
            columns: new[] { "BarbeiroId", "Inicio" });

        migrationBuilder.CreateIndex(
            name: "IX_HistoricosVinculos_VinculoId_DataEvento",
            table: "HistoricosVinculos",
            columns: new[] { "VinculoId", "DataEvento" });

        migrationBuilder.CreateIndex(
            name: "IX_Vinculos_BarbeariaId",
            table: "Vinculos",
            column: "BarbeariaId");

        migrationBuilder.CreateIndex(
            name: "IX_Vinculos_ClienteId_BarbeariaId",
            table: "Vinculos",
            columns: new[] { "ClienteId", "BarbeariaId" },
            unique: true);

        migrationBuilder.AddForeignKey(
            name: "FK_Agendamentos_Barbeiros_BarbeiroId",
            table: "Agendamentos",
            column: "BarbeiroId",
            principalTable: "Barbeiros",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_Agendamentos_Servicos_ServicoId",
            table: "Agendamentos",
            column: "ServicoId",
            principalTable: "Servicos",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_Agendamentos_Vinculos_VinculoId",
            table: "Agendamentos",
            column: "VinculoId",
            principalTable: "Vinculos",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_Barbeiros_Barbearias_BarbeariaId",
            table: "Barbeiros",
            column: "BarbeariaId",
            principalTable: "Barbearias",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_HorariosTrabalho_Barbeiros_BarbeiroId",
            table: "HorariosTrabalho",
            column: "BarbeiroId",
            principalTable: "Barbeiros",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_Servicos_Barbearias_BarbeariaId",
            table: "Servicos",
            column: "BarbeariaId",
            principalTable: "Barbearias",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

   
protected override void Down(MigrationBuilder migrationBuilder)
{
    migrationBuilder.DropForeignKey(
        name: "FK_Agendamentos_Barbeiros_BarbeiroId",
        table: "Agendamentos");

    migrationBuilder.DropForeignKey(
        name: "FK_Agendamentos_Servicos_ServicoId",
        table: "Agendamentos");

    migrationBuilder.DropForeignKey(
        name: "FK_Agendamentos_Vinculos_VinculoId",
        table: "Agendamentos");

    migrationBuilder.DropForeignKey(
        name: "FK_Barbeiros_Barbearias_BarbeariaId",
        table: "Barbeiros");

    migrationBuilder.DropForeignKey(
        name: "FK_HorariosTrabalho_Barbeiros_BarbeiroId",
        table: "HorariosTrabalho");

    migrationBuilder.DropForeignKey(
        name: "FK_Servicos_Barbearias_BarbeariaId",
        table: "Servicos");

    migrationBuilder.DropTable(
        name: "BloqueiosHorario");

    migrationBuilder.DropTable(
        name: "HistoricosVinculos");

    // Recupera o ClienteId antes de excluir Vinculos.
    migrationBuilder.AddColumn<Guid>(
        name: "ClienteId",
        table: "Agendamentos",
        type: "uuid",
        nullable: true);

    migrationBuilder.Sql("""
        UPDATE "Agendamentos" AS a
        SET "ClienteId" = v."ClienteId"
        FROM "Vinculos" AS v
        WHERE a."VinculoId" = v."Id";
        """);

    migrationBuilder.AlterColumn<Guid>(
        name: "ClienteId",
        table: "Agendamentos",
        type: "uuid",
        nullable: false,
        oldClrType: typeof(Guid),
        oldType: "uuid",
        oldNullable: true);

    // Remove a referência ao vínculo.
    migrationBuilder.DropIndex(
        name: "IX_Agendamentos_VinculoId_Inicio",
        table: "Agendamentos");

    migrationBuilder.DropColumn(
        name: "VinculoId",
        table: "Agendamentos");

    migrationBuilder.DropTable(
        name: "Vinculos");

    // Remove os índices que dependem de BarbeariaId.
    migrationBuilder.DropIndex(
        name: "IX_Servicos_BarbeariaId",
        table: "Servicos");

    migrationBuilder.DropIndex(
        name: "IX_HorariosTrabalho_BarbeiroId_DiaSemana",
        table: "HorariosTrabalho");

    migrationBuilder.DropIndex(
        name: "IX_Barbeiros_BarbeariaId",
        table: "Barbeiros");

    // Remove as referências às barbearias.
    migrationBuilder.DropColumn(
        name: "BarbeariaId",
        table: "Servicos");

    migrationBuilder.DropColumn(
        name: "BarbeariaId",
        table: "Barbeiros");

    migrationBuilder.DropTable(
        name: "Barbearias");

    // Restaura os índices antigos.
    migrationBuilder.CreateIndex(
        name: "IX_HorariosTrabalho_BarbeiroId",
        table: "HorariosTrabalho",
        column: "BarbeiroId");

    migrationBuilder.CreateIndex(
        name: "IX_Agendamentos_ClienteId",
        table: "Agendamentos",
        column: "ClienteId");

    // Restaura o tipo inteiro de DiaSemana.
    migrationBuilder.Sql("""
        ALTER TABLE "HorariosTrabalho"
        ALTER COLUMN "DiaSemana" TYPE integer
        USING (
            CASE LOWER("DiaSemana")
                WHEN 'sunday' THEN 0
                WHEN 'monday' THEN 1
                WHEN 'tuesday' THEN 2
                WHEN 'wednesday' THEN 3
                WHEN 'thursday' THEN 4
                WHEN 'friday' THEN 5
                WHEN 'saturday' THEN 6
                ELSE "DiaSemana"::integer
            END
        );
        """);

    // Restaura as chaves estrangeiras antigas.
    migrationBuilder.AddForeignKey(
        name: "FK_Agendamentos_Barbeiros_BarbeiroId",
        table: "Agendamentos",
        column: "BarbeiroId",
        principalTable: "Barbeiros",
        principalColumn: "Id",
        onDelete: ReferentialAction.Cascade);

    migrationBuilder.AddForeignKey(
        name: "FK_Agendamentos_Clientes_ClienteId",
        table: "Agendamentos",
        column: "ClienteId",
        principalTable: "Clientes",
        principalColumn: "Id",
        onDelete: ReferentialAction.Cascade);

    migrationBuilder.AddForeignKey(
        name: "FK_Agendamentos_Servicos_ServicoId",
        table: "Agendamentos",
        column: "ServicoId",
        principalTable: "Servicos",
        principalColumn: "Id",
        onDelete: ReferentialAction.Cascade);

    migrationBuilder.AddForeignKey(
        name: "FK_HorariosTrabalho_Barbeiros_BarbeiroId",
        table: "HorariosTrabalho",
        column: "BarbeiroId",
        principalTable: "Barbeiros",
        principalColumn: "Id",
        onDelete: ReferentialAction.Cascade);
}

}