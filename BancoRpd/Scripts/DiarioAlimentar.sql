CREATE TABLE DiariosAlimentares
(
    IdDiario        INT IDENTITY(1,1) NOT NULL,
    IdUsuario       INT               NOT NULL,
    DataDiario      DATE              NOT NULL,
    DataCriacao     DATETIME          NOT NULL CONSTRAINT DF_DiariosAlimentares_DataCriacao DEFAULT (GETDATE()),

    CONSTRAINT PK_DiariosAlimentares PRIMARY KEY (IdDiario),
    CONSTRAINT FK_DiariosAlimentares_Usuarios FOREIGN KEY (IdUsuario)
        REFERENCES Usuarios (IdUsuario) ON DELETE CASCADE,
    CONSTRAINT UQ_DiariosAlimentares_Usuario_Data UNIQUE (IdUsuario, DataDiario)
);
GO

CREATE TABLE RefeicoesDiario
(
    IdRefeicao      INT IDENTITY(1,1) NOT NULL,
    IdDiario        INT               NOT NULL,
    Horario         TIME(0)           NOT NULL,
    OQueComi        NVARCHAR(MAX)     NOT NULL,
    FomeInicio      INT               NOT NULL,
    SaciedadeFim    INT               NOT NULL,
    SentimentoApos  NVARCHAR(MAX)     NOT NULL,

    CONSTRAINT PK_RefeicoesDiario PRIMARY KEY (IdRefeicao),
    CONSTRAINT FK_RefeicoesDiario_DiariosAlimentares FOREIGN KEY (IdDiario)
        REFERENCES DiariosAlimentares (IdDiario) ON DELETE CASCADE,
    CONSTRAINT CK_RefeicoesDiario_FomeInicio   CHECK (FomeInicio BETWEEN 1 AND 10),
    CONSTRAINT CK_RefeicoesDiario_SaciedadeFim CHECK (SaciedadeFim BETWEEN 1 AND 10)
);
GO

CREATE INDEX IX_RefeicoesDiario_IdDiario ON RefeicoesDiario (IdDiario);
GO

-- Uma refeição pode ter mais de uma emoção e mais de um tipo de fome.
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

