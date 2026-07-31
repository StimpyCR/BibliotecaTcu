CREATE TABLE [dbo].[Rol] (
    [IdRol]         INT           IDENTITY (1, 1) NOT NULL,
    [Nombre]        VARCHAR (50)  NOT NULL,
    [Descripcion]   VARCHAR (255) NULL,
    [FechaCreacion] DATETIME      DEFAULT (getdate()) NOT NULL,
    PRIMARY KEY CLUSTERED ([IdRol] ASC),
    UNIQUE NONCLUSTERED ([Nombre] ASC)
);

