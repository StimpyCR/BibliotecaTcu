CREATE TABLE [dbo].[RecursoBibliografico] (
    [IdRecurso]          INT           IDENTITY (1, 1) NOT NULL,
    [CodigoInterno]      VARCHAR (50)  NOT NULL,
    [Titulo]             VARCHAR (255) NOT NULL,
    [Autor]              VARCHAR (150) NOT NULL,
    [Editorial]          VARCHAR (150) NULL,
    [AnoPublicacion]     INT           NULL,
    [IdCategoria]        INT           NOT NULL,
    [Ubicacion]          VARCHAR (100) NOT NULL,
    [Descripcion]        VARCHAR (500) NULL,
    [Estado]             VARCHAR (10)  DEFAULT ('Activo') NOT NULL,
    [FechaCreacion]      DATETIME      DEFAULT (getdate()) NOT NULL,
    [FechaActualizacion] DATETIME      DEFAULT (getdate()) NOT NULL,
    PRIMARY KEY CLUSTERED ([IdRecurso] ASC),
    CHECK ([AnoPublicacion]>=(1000) AND [AnoPublicacion]<=datepart(year,getdate())),
    CHECK ([Estado]='Inactivo' OR [Estado]='Activo'),
    FOREIGN KEY ([IdCategoria]) REFERENCES [dbo].[Categoria] ([IdCategoria]),
    UNIQUE NONCLUSTERED ([CodigoInterno] ASC)
);


GO
CREATE NONCLUSTERED INDEX [IX_RecursoBibliografico_IdCategoria]
    ON [dbo].[RecursoBibliografico]([IdCategoria] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_RecursoBibliografico_Estado]
    ON [dbo].[RecursoBibliografico]([Estado] ASC);

