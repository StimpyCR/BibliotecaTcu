CREATE TABLE [dbo].[Estudiante] (
    [IdEstudiante]       INT           IDENTITY (1, 1) NOT NULL,
    [Identificacion]     VARCHAR (20)  NOT NULL,
    [Nombre]             VARCHAR (100) NOT NULL,
    [Apellidos]          VARCHAR (100) NOT NULL,
    [Grado]              VARCHAR (20)  NOT NULL,
    [Seccion]            VARCHAR (50)  NULL,
    [Estado]             VARCHAR (10)  DEFAULT ('Activo') NOT NULL,
    [FechaCreacion]      DATETIME      DEFAULT (getdate()) NOT NULL,
    [FechaActualizacion] DATETIME      DEFAULT (getdate()) NOT NULL,
    PRIMARY KEY CLUSTERED ([IdEstudiante] ASC),
    CHECK ([Estado]='Inactivo' OR [Estado]='Activo'),
    UNIQUE NONCLUSTERED ([Identificacion] ASC)
);


GO
CREATE NONCLUSTERED INDEX [IX_Estudiante_Estado]
    ON [dbo].[Estudiante]([Estado] ASC);

