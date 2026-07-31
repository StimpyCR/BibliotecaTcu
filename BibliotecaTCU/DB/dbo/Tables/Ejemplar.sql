CREATE TABLE [dbo].[Ejemplar] (
    [IdEjemplar]         INT          IDENTITY (1, 1) NOT NULL,
    [IdRecurso]          INT          NOT NULL,
    [CodigoEjemplar]     VARCHAR (50) NOT NULL,
    [Estado]             VARCHAR (20) DEFAULT ('Disponible') NOT NULL,
    [FechaCreacion]      DATETIME     DEFAULT (getdate()) NOT NULL,
    [FechaActualizacion] DATETIME     DEFAULT (getdate()) NOT NULL,
    PRIMARY KEY CLUSTERED ([IdEjemplar] ASC),
    CHECK ([Estado]='EnReparacion' OR [Estado]='Extraviado' OR [Estado]='Dañado' OR [Estado]='Prestado' OR [Estado]='Disponible'),
    FOREIGN KEY ([IdRecurso]) REFERENCES [dbo].[RecursoBibliografico] ([IdRecurso]) ON DELETE CASCADE,
    UNIQUE NONCLUSTERED ([CodigoEjemplar] ASC)
);


GO
CREATE NONCLUSTERED INDEX [IX_Ejemplar_IdRecurso]
    ON [dbo].[Ejemplar]([IdRecurso] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_Ejemplar_Estado]
    ON [dbo].[Ejemplar]([Estado] ASC);

