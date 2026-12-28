START TRANSACTION;
ALTER TABLE "Agendamentos" DROP CONSTRAINT "FK_Agendamentos_Barbeiros_BarbeiroId";

ALTER TABLE "Agendamentos" DROP CONSTRAINT "FK_Agendamentos_Clientes_ClienteId";

ALTER TABLE "Agendamentos" DROP CONSTRAINT "FK_Agendamentos_Servicos_ServicoId";

ALTER TABLE "HorariosTrabalho" DROP CONSTRAINT "FK_HorariosTrabalho_Barbeiros_BarbeiroId";

DROP INDEX "IX_HorariosTrabalho_BarbeiroId";

DROP INDEX "IX_Agendamentos_ClienteId";

ALTER TABLE "Agendamentos" DROP COLUMN "ClienteId";

ALTER TABLE "Agendamentos" ADD "VinculoId" uuid NOT NULL;

ALTER TABLE "Servicos" ADD "BarbeariaId" uuid NOT NULL;

ALTER TABLE "HorariosTrabalho" ALTER COLUMN "DiaSemana" TYPE character varying(20);

ALTER TABLE "Barbeiros" ADD "BarbeariaId" uuid NOT NULL;

CREATE TABLE "Barbearias" (
    "Id" uuid NOT NULL,
    "Nome" text NOT NULL,
    "PrazoCancelamentoHoras" integer NOT NULL,
    "ValidadeCreditoDias" integer NOT NULL,
    CONSTRAINT "PK_Barbearias" PRIMARY KEY ("Id")
);

CREATE TABLE "BloqueiosHorario" (
    "Id" uuid NOT NULL,
    "BarbeariaId" uuid NOT NULL,
    "BarbeiroId" uuid,
    "Inicio" timestamp with time zone NOT NULL,
    "Fim" timestamp with time zone NOT NULL,
    "Motivo" character varying(200) NOT NULL,
    "CriadoEm" timestamp with time zone NOT NULL,
    "Ativo" boolean NOT NULL,
    CONSTRAINT "PK_BloqueiosHorario" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_BloqueiosHorario_Barbearias_BarbeariaId" FOREIGN KEY ("BarbeariaId") REFERENCES "Barbearias" ("Id") ON DELETE RESTRICT,
    CONSTRAINT "FK_BloqueiosHorario_Barbeiros_BarbeiroId" FOREIGN KEY ("BarbeiroId") REFERENCES "Barbeiros" ("Id") ON DELETE RESTRICT
);

CREATE TABLE "Vinculos" (
    "Id" uuid NOT NULL,
    "ClienteId" uuid NOT NULL,
    "BarbeariaId" uuid NOT NULL,
    "DataVinculo" timestamp with time zone NOT NULL,
    "Ativo" boolean NOT NULL,
    CONSTRAINT "PK_Vinculos" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_Vinculos_Barbearias_BarbeariaId" FOREIGN KEY ("BarbeariaId") REFERENCES "Barbearias" ("Id") ON DELETE RESTRICT,
    CONSTRAINT "FK_Vinculos_Clientes_ClienteId" FOREIGN KEY ("ClienteId") REFERENCES "Clientes" ("Id") ON DELETE RESTRICT
);

CREATE TABLE "HistoricosVinculos" (
    "Id" uuid NOT NULL,
    "VinculoId" uuid NOT NULL,
    "TipoEvento" character varying(20) NOT NULL,
    "DataEvento" timestamp with time zone NOT NULL,
    "Motivo" character varying(500),
    CONSTRAINT "PK_HistoricosVinculos" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_HistoricosVinculos_Vinculos_VinculoId" FOREIGN KEY ("VinculoId") REFERENCES "Vinculos" ("Id") ON DELETE RESTRICT
);

CREATE INDEX "IX_Servicos_BarbeariaId" ON "Servicos" ("BarbeariaId");

CREATE INDEX "IX_HorariosTrabalho_BarbeiroId_DiaSemana" ON "HorariosTrabalho" ("BarbeiroId", "DiaSemana");

CREATE INDEX "IX_Barbeiros_BarbeariaId" ON "Barbeiros" ("BarbeariaId");

CREATE INDEX "IX_Agendamentos_VinculoId_Inicio" ON "Agendamentos" ("VinculoId", "Inicio");

CREATE INDEX "IX_BloqueiosHorario_BarbeariaId_Inicio" ON "BloqueiosHorario" ("BarbeariaId", "Inicio");

CREATE INDEX "IX_BloqueiosHorario_BarbeiroId_Inicio" ON "BloqueiosHorario" ("BarbeiroId", "Inicio");

CREATE INDEX "IX_HistoricosVinculos_VinculoId_DataEvento" ON "HistoricosVinculos" ("VinculoId", "DataEvento");

CREATE INDEX "IX_Vinculos_BarbeariaId" ON "Vinculos" ("BarbeariaId");

CREATE UNIQUE INDEX "IX_Vinculos_ClienteId_BarbeariaId" ON "Vinculos" ("ClienteId", "BarbeariaId");

ALTER TABLE "Agendamentos" ADD CONSTRAINT "FK_Agendamentos_Barbeiros_BarbeiroId" FOREIGN KEY ("BarbeiroId") REFERENCES "Barbeiros" ("Id") ON DELETE RESTRICT;

ALTER TABLE "Agendamentos" ADD CONSTRAINT "FK_Agendamentos_Servicos_ServicoId" FOREIGN KEY ("ServicoId") REFERENCES "Servicos" ("Id") ON DELETE RESTRICT;

ALTER TABLE "Agendamentos" ADD CONSTRAINT "FK_Agendamentos_Vinculos_VinculoId" FOREIGN KEY ("VinculoId") REFERENCES "Vinculos" ("Id") ON DELETE RESTRICT;

ALTER TABLE "Barbeiros" ADD CONSTRAINT "FK_Barbeiros_Barbearias_BarbeariaId" FOREIGN KEY ("BarbeariaId") REFERENCES "Barbearias" ("Id") ON DELETE RESTRICT;

ALTER TABLE "HorariosTrabalho" ADD CONSTRAINT "FK_HorariosTrabalho_Barbeiros_BarbeiroId" FOREIGN KEY ("BarbeiroId") REFERENCES "Barbeiros" ("Id") ON DELETE RESTRICT;

ALTER TABLE "Servicos" ADD CONSTRAINT "FK_Servicos_Barbearias_BarbeariaId" FOREIGN KEY ("BarbeariaId") REFERENCES "Barbearias" ("Id") ON DELETE RESTRICT;

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261228133625_AlinhaModeloAtual', '11.0.1');

COMMIT;

