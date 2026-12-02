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
    Emocao          INT               NOT NULL,
    TipoFome        INT               NOT NULL,
    SentimentoApos  NVARCHAR(MAX)     NOT NULL,

    CONSTRAINT PK_RefeicoesDiario PRIMARY KEY (IdRefeicao),
    CONSTRAINT FK_RefeicoesDiario_DiariosAlimentares FOREIGN KEY (IdDiario)
        REFERENCES DiariosAlimentares (IdDiario) ON DELETE CASCADE,
    CONSTRAINT CK_RefeicoesDiario_FomeInicio   CHECK (FomeInicio BETWEEN 1 AND 10),
    CONSTRAINT CK_RefeicoesDiario_SaciedadeFim CHECK (SaciedadeFim BETWEEN 1 AND 10),
    CONSTRAINT CK_RefeicoesDiario_TipoFome     CHECK (TipoFome BETWEEN 1 AND 8)
);
GO

CREATE INDEX IX_RefeicoesDiario_IdDiario ON RefeicoesDiario (IdDiario);
GO

