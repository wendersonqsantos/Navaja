START TRANSACTION;
ALTER TABLE "Agendamentos" DROP CONSTRAINT "FK_Agendamentos_Barbeiros_BarbeiroId";

ALTER TABLE "Agendamentos" DROP CONSTRAINT "FK_Agendamentos_Servicos_ServicoId";

ALTER TABLE "Agendamentos" DROP CONSTRAINT "FK_Agendamentos_Vinculos_VinculoId";

ALTER TABLE "Barbeiros" DROP CONSTRAINT "FK_Barbeiros_Barbearias_BarbeariaId";

ALTER TABLE "HorariosTrabalho" DROP CONSTRAINT "FK_HorariosTrabalho_Barbeiros_BarbeiroId";

ALTER TABLE "Servicos" DROP CONSTRAINT "FK_Servicos_Barbearias_BarbeariaId";

DROP TABLE "BloqueiosHorario";

DROP TABLE "HistoricosVinculos";

ALTER TABLE "Agendamentos" ADD "ClienteId" uuid;

UPDATE "Agendamentos" AS a
SET "ClienteId" = v."ClienteId"
FROM "Vinculos" AS v
WHERE a."VinculoId" = v."Id";

ALTER TABLE "Agendamentos" ALTER COLUMN "ClienteId" SET NOT NULL;

DROP INDEX "IX_Agendamentos_VinculoId_Inicio";

ALTER TABLE "Agendamentos" DROP COLUMN "VinculoId";

DROP TABLE "Vinculos";

DROP INDEX "IX_Servicos_BarbeariaId";

DROP INDEX "IX_HorariosTrabalho_BarbeiroId_DiaSemana";

DROP INDEX "IX_Barbeiros_BarbeariaId";

ALTER TABLE "Servicos" DROP COLUMN "BarbeariaId";

ALTER TABLE "Barbeiros" DROP COLUMN "BarbeariaId";

DROP TABLE "Barbearias";

CREATE INDEX "IX_HorariosTrabalho_BarbeiroId" ON "HorariosTrabalho" ("BarbeiroId");

CREATE INDEX "IX_Agendamentos_ClienteId" ON "Agendamentos" ("ClienteId");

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

ALTER TABLE "Agendamentos" ADD CONSTRAINT "FK_Agendamentos_Barbeiros_BarbeiroId" FOREIGN KEY ("BarbeiroId") REFERENCES "Barbeiros" ("Id") ON DELETE CASCADE;

ALTER TABLE "Agendamentos" ADD CONSTRAINT "FK_Agendamentos_Clientes_ClienteId" FOREIGN KEY ("ClienteId") REFERENCES "Clientes" ("Id") ON DELETE CASCADE;

ALTER TABLE "Agendamentos" ADD CONSTRAINT "FK_Agendamentos_Servicos_ServicoId" FOREIGN KEY ("ServicoId") REFERENCES "Servicos" ("Id") ON DELETE CASCADE;

ALTER TABLE "HorariosTrabalho" ADD CONSTRAINT "FK_HorariosTrabalho_Barbeiros_BarbeiroId" FOREIGN KEY ("BarbeiroId") REFERENCES "Barbeiros" ("Id") ON DELETE CASCADE;

DELETE FROM "__EFMigrationsHistory"
WHERE "MigrationId" = '20261228133625_AlinhaModeloAtual';

COMMIT;

