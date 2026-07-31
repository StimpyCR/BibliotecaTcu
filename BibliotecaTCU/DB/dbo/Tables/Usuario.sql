CREATE TABLE [dbo].[Usuario] (
    [IdUsuario]          INT           IDENTITY (1, 1) NOT NULL,
    [Nombre]             VARCHAR (100) NOT NULL,
    [Apellidos]          VARCHAR (100) NOT NULL,
    [Correo]             VARCHAR (100) NOT NULL,
    [PasswordHash]       VARCHAR (255) NOT NULL,
    [IdRol]              INT           NOT NULL,
    [Estado]             VARCHAR (10)  DEFAULT ('Activo') NOT NULL,
    [FechaCreacion]      DATETIME      DEFAULT (getdate()) NOT NULL,
    [FechaActualizacion] DATETIME      DEFAULT (getdate()) NOT NULL,
    PRIMARY KEY CLUSTERED ([IdUsuario] ASC),
    CHECK ([Estado]='Inactivo' OR [Estado]='Activo'),
    FOREIGN KEY ([IdRol]) REFERENCES [dbo].[Rol] ([IdRol]),
    UNIQUE NONCLUSTERED ([Correo] ASC)
);


GO
CREATE NONCLUSTERED INDEX [IX_Usuario_IdRol]
    ON [dbo].[Usuario]([IdRol] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_Usuario_Estado]
    ON [dbo].[Usuario]([Estado] ASC);

