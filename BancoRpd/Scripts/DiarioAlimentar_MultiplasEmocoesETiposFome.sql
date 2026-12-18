-- Permite mais de uma emoção e mais de um tipo de fome por refeição.
-- Move os valores das colunas Emocao e TipoFome de RefeicoesDiario para tabelas próprias,
-- preservando os registros já existentes, e depois remove as colunas antigas.

CREATE TABLE RefeicoesDiarioEmocoes
(
    IdRefeicao      INT               NOT NULL,
    Emocao          INT               NOT NULL,

    CONSTRAINT PK_RefeicoesDiarioEmocoes PRIMARY KEY (IdRefeicao, Emocao),
    CONSTRAINT FK_RefeicoesDiarioEmocoes_RefeicoesDiario FOREIGN KEY (IdRefeicao)
        REFERENCES RefeicoesDiario (IdRefeicao) ON DELETE CASCADE,
    CONSTRAINT CK_RefeicoesDiarioEmocoes_Emocao CHECK (Emocao BETWEEN 1 AND 20)
);
GO

CREATE TABLE RefeicoesDiarioTiposFome
(
    IdRefeicao      INT               NOT NULL,
    TipoFome        INT               NOT NULL,

    CONSTRAINT PK_RefeicoesDiarioTiposFome PRIMARY KEY (IdRefeicao, TipoFome),
    CONSTRAINT FK_RefeicoesDiarioTiposFome_RefeicoesDiario FOREIGN KEY (IdRefeicao)
        REFERENCES RefeicoesDiario (IdRefeicao) ON DELETE CASCADE,
    CONSTRAINT CK_RefeicoesDiarioTiposFome_TipoFome CHECK (TipoFome BETWEEN 1 AND 8)
);
GO

INSERT INTO RefeicoesDiarioEmocoes (IdRefeicao, Emocao)
SELECT IdRefeicao, Emocao FROM RefeicoesDiario WHERE Emocao BETWEEN 1 AND 20;

INSERT INTO RefeicoesDiarioTiposFome (IdRefeicao, TipoFome)
SELECT IdRefeicao, TipoFome FROM RefeicoesDiario WHERE TipoFome BETWEEN 1 AND 8;
GO

ALTER TABLE RefeicoesDiario DROP CONSTRAINT CK_RefeicoesDiario_TipoFome;
GO

ALTER TABLE RefeicoesDiario DROP COLUMN Emocao, TipoFome;
GO
