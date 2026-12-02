CREATE TABLE RedefinicoesSenha
(
    IdRedefinicao   INT IDENTITY(1,1) NOT NULL,
    IdUsuario       INT               NOT NULL,
    TokenHash       CHAR(64)          NOT NULL,
    DataExpiracao   DATETIME2(0)      NOT NULL,
    DataUso         DATETIME2(0)      NULL,
    DataCriacao     DATETIME2(0)      NOT NULL CONSTRAINT DF_RedefinicoesSenha_DataCriacao DEFAULT (SYSUTCDATETIME()),

    CONSTRAINT PK_RedefinicoesSenha PRIMARY KEY (IdRedefinicao),
    CONSTRAINT FK_RedefinicoesSenha_Usuarios FOREIGN KEY (IdUsuario)
        REFERENCES Usuarios (IdUsuario) ON DELETE CASCADE,
    CONSTRAINT UQ_RedefinicoesSenha_TokenHash UNIQUE (TokenHash)
);
GO

CREATE INDEX IX_RedefinicoesSenha_IdUsuario ON RedefinicoesSenha (IdUsuario);
GO
