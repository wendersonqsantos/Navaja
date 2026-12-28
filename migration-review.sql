DO $EFHistory$
BEGIN
    IF pg_catalog.to_regclass('"__EFMigrationsHistory"') IS NULL THEN
        BEGIN
            CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
    "MigrationId" character varying(150) NOT NULL,
    "ProductVersion" character varying(32) NOT NULL,
    CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
);
        EXCEPTION WHEN duplicate_schema OR duplicate_table OR duplicate_object OR unique_violation THEN
            NULL;
        END;
        PERFORM 1 FROM pg_catalog.pg_class LIMIT 1;
    END IF;
END $EFHistory$;

START TRANSACTION;
CREATE TABLE "Barbeiros" (
    "Id" uuid NOT NULL,
    "Nome" character varying(100) NOT NULL,
    "Telefone" text,
    "Ativo" boolean NOT NULL,
    CONSTRAINT "PK_Barbeiros" PRIMARY KEY ("Id")
);

CREATE TABLE "Clientes" (
    "Id" uuid NOT NULL,
    "Nome" character varying(100) NOT NULL,
    "Telefone" character varying(20) NOT NULL,
    "Email" text,
    CONSTRAINT "PK_Clientes" PRIMARY KEY ("Id")
);

CREATE TABLE "Servicos" (
    "Id" uuid NOT NULL,
    "Nome" character varying(100) NOT NULL,
    "Descricao" text,
    "Preco" numeric(10,2) NOT NULL,
    "DuracaoMinutos" integer NOT NULL,
    "Ativo" boolean NOT NULL,
    CONSTRAINT "PK_Servicos" PRIMARY KEY ("Id")
);

CREATE TABLE "HorariosTrabalho" (
    "Id" uuid NOT NULL,
    "BarbeiroId" uuid NOT NULL,
    "DiaSemana" integer NOT NULL,
    "Inicio" time without time zone NOT NULL,
    "Fim" time without time zone NOT NULL,
    CONSTRAINT "PK_HorariosTrabalho" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_HorariosTrabalho_Barbeiros_BarbeiroId" FOREIGN KEY ("BarbeiroId") REFERENCES "Barbeiros" ("Id") ON DELETE CASCADE
);

CREATE TABLE "Agendamentos" (
    "Id" uuid NOT NULL,
    "ClienteId" uuid NOT NULL,
    "BarbeiroId" uuid NOT NULL,
    "ServicoId" uuid NOT NULL,
    "Inicio" timestamp with time zone NOT NULL,
    "Fim" timestamp with time zone NOT NULL,
    "ValorTotal" numeric(10,2) NOT NULL,
    "Status" character varying(20) NOT NULL,
    "CriadoEm" timestamp with time zone NOT NULL,
    CONSTRAINT "PK_Agendamentos" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_Agendamentos_Barbeiros_BarbeiroId" FOREIGN KEY ("BarbeiroId") REFERENCES "Barbeiros" ("Id") ON DELETE CASCADE,
    CONSTRAINT "FK_Agendamentos_Clientes_ClienteId" FOREIGN KEY ("ClienteId") REFERENCES "Clientes" ("Id") ON DELETE CASCADE,
    CONSTRAINT "FK_Agendamentos_Servicos_ServicoId" FOREIGN KEY ("ServicoId") REFERENCES "Servicos" ("Id") ON DELETE CASCADE
);

CREATE TABLE "BarbeiroServicos" (
    "BarbeiroId" uuid NOT NULL,
    "ServicoId" uuid NOT NULL,
    CONSTRAINT "PK_BarbeiroServicos" PRIMARY KEY ("BarbeiroId", "ServicoId"),
    CONSTRAINT "FK_BarbeiroServicos_Barbeiros_BarbeiroId" FOREIGN KEY ("BarbeiroId") REFERENCES "Barbeiros" ("Id") ON DELETE CASCADE,
    CONSTRAINT "FK_BarbeiroServicos_Servicos_ServicoId" FOREIGN KEY ("ServicoId") REFERENCES "Servicos" ("Id") ON DELETE CASCADE
);

CREATE TABLE "Pagamentos" (
    "Id" uuid NOT NULL,
    "AgendamentoId" uuid NOT NULL,
    "Valor" numeric(10,2) NOT NULL,
    "Tipo" character varying(20) NOT NULL,
    "Metodo" character varying(20) NOT NULL,
    "Status" character varying(20) NOT NULL,
    "MercadoPagoId" text,
    "CriadoEm" timestamp with time zone NOT NULL,
    CONSTRAINT "PK_Pagamentos" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_Pagamentos_Agendamentos_AgendamentoId" FOREIGN KEY ("AgendamentoId") REFERENCES "Agendamentos" ("Id") ON DELETE CASCADE
);

CREATE INDEX "IX_Agendamentos_BarbeiroId_Inicio" ON "Agendamentos" ("BarbeiroId", "Inicio");

CREATE INDEX "IX_Agendamentos_ClienteId" ON "Agendamentos" ("ClienteId");

CREATE INDEX "IX_Agendamentos_ServicoId" ON "Agendamentos" ("ServicoId");

CREATE INDEX "IX_BarbeiroServicos_ServicoId" ON "BarbeiroServicos" ("ServicoId");

CREATE INDEX "IX_Clientes_Telefone" ON "Clientes" ("Telefone");

CREATE INDEX "IX_HorariosTrabalho_BarbeiroId" ON "HorariosTrabalho" ("BarbeiroId");

CREATE INDEX "IX_Pagamentos_AgendamentoId" ON "Pagamentos" ("AgendamentoId");

CREATE INDEX "IX_Pagamentos_MercadoPagoId" ON "Pagamentos" ("MercadoPagoId");

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261219143223_Inicial', '11.0.1');

COMMIT;

START TRANSACTION;
ALTER TABLE "Clientes" ADD "Ativo" boolean NOT NULL DEFAULT FALSE;

ALTER TABLE "Clientes" ADD "TelefoneVerificado" boolean NOT NULL DEFAULT FALSE;

ALTER TABLE "Clientes" ADD "VersaoTelefone" integer NOT NULL DEFAULT 0;

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261219193959_AdicionaCodigoVerificacao', '11.0.1');

COMMIT;

START TRANSACTION;
CREATE TABLE "CodigosVerificacao" (
    "Id" uuid NOT NULL,
    "ClienteId" uuid NOT NULL,
    "Telefone" character varying(20) NOT NULL,
    "VersaoTelefone" integer NOT NULL,
    "CodigoHash" character varying(512) NOT NULL,
    "Canal" character varying(20) NOT NULL,
    "CriadoEm" timestamp with time zone NOT NULL,
    "ExpiraEm" timestamp with time zone NOT NULL,
    "UltimoEnvioEm" timestamp with time zone,
    "Tentativas" integer NOT NULL,
    "Utilizado" boolean NOT NULL,
    "UtilizadoEm" timestamp with time zone,
    "Invalidado" boolean NOT NULL,
    CONSTRAINT "PK_CodigosVerificacao" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_CodigosVerificacao_Clientes_ClienteId" FOREIGN KEY ("ClienteId") REFERENCES "Clientes" ("Id") ON DELETE RESTRICT
);

CREATE INDEX "IX_CodigosVerificacao_ClienteId_CriadoEm" ON "CodigosVerificacao" ("ClienteId", "CriadoEm");

CREATE INDEX "IX_CodigosVerificacao_Telefone" ON "CodigosVerificacao" ("Telefone");

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261219195441_TesteModeloCodigo', '11.0.1');

COMMIT;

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

