CREATE TABLE [dbo].[Categoria] (
    [IdCategoria]   INT           IDENTITY (1, 1) NOT NULL,
    [Nombre]        VARCHAR (100) NOT NULL,
    [FechaCreacion] DATETIME      DEFAULT (getdate()) NOT NULL,
    PRIMARY KEY CLUSTERED ([IdCategoria] ASC),
    UNIQUE NONCLUSTERED ([Nombre] ASC)
);

