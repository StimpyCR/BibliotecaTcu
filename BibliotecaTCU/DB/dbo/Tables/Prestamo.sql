CREATE TABLE [dbo].[Prestamo] (
    [IdPrestamo]              INT          IDENTITY (1, 1) NOT NULL,
    [IdEjemplar]              INT          NOT NULL,
    [IdEstudiante]            INT          NOT NULL,
    [IdUsuario]               INT          NOT NULL,
    [FechaPrestamo]           DATETIME     DEFAULT (getdate()) NOT NULL,
    [FechaDevolucionEsperada] DATETIME     NOT NULL,
    [FechaDevolucionReal]     DATETIME     NULL,
    [Estado]                  VARCHAR (15) DEFAULT ('Activo') NOT NULL,
    [FechaCreacion]           DATETIME     DEFAULT (getdate()) NOT NULL,
    PRIMARY KEY CLUSTERED ([IdPrestamo] ASC),
    CHECK ([Estado]='Atrasado' OR [Estado]='Devuelto' OR [Estado]='Activo'),
    FOREIGN KEY ([IdEjemplar]) REFERENCES [dbo].[Ejemplar] ([IdEjemplar]),
    FOREIGN KEY ([IdEstudiante]) REFERENCES [dbo].[Estudiante] ([IdEstudiante]),
    FOREIGN KEY ([IdUsuario]) REFERENCES [dbo].[Usuario] ([IdUsuario])
);


GO
CREATE NONCLUSTERED INDEX [IX_Prestamo_IdEjemplar]
    ON [dbo].[Prestamo]([IdEjemplar] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_Prestamo_IdEstudiante]
    ON [dbo].[Prestamo]([IdEstudiante] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_Prestamo_IdUsuario]
    ON [dbo].[Prestamo]([IdUsuario] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_Prestamo_Estado]
    ON [dbo].[Prestamo]([Estado] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_Prestamo_FechaDevolucionEsperada]
    ON [dbo].[Prestamo]([FechaDevolucionEsperada] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_Prestamo_EjemplarEstado]
    ON [dbo].[Prestamo]([IdEjemplar] ASC, [Estado] ASC);

