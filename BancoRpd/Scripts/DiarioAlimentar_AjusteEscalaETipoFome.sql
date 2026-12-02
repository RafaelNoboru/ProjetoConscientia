UPDATE RefeicoesDiario SET FomeInicio = 1   WHERE FomeInicio < 1;
UPDATE RefeicoesDiario SET SaciedadeFim = 1 WHERE SaciedadeFim < 1;
GO

ALTER TABLE RefeicoesDiario DROP CONSTRAINT CK_RefeicoesDiario_FomeInicio;
ALTER TABLE RefeicoesDiario DROP CONSTRAINT CK_RefeicoesDiario_SaciedadeFim;
GO

ALTER TABLE RefeicoesDiario ADD CONSTRAINT CK_RefeicoesDiario_FomeInicio   CHECK (FomeInicio BETWEEN 1 AND 10);
ALTER TABLE RefeicoesDiario ADD CONSTRAINT CK_RefeicoesDiario_SaciedadeFim CHECK (SaciedadeFim BETWEEN 1 AND 10);
GO

UPDATE RefeicoesDiario
SET TipoFome = CASE TipoFome
                   WHEN 1 THEN 7
                   WHEN 2 THEN 8
                   WHEN 3 THEN 4
                   WHEN 4 THEN 1
                   WHEN 5 THEN 5
                   WHEN 6 THEN 8
               END;
GO

ALTER TABLE RefeicoesDiario ADD CONSTRAINT CK_RefeicoesDiario_TipoFome CHECK (TipoFome BETWEEN 1 AND 8);
GO
