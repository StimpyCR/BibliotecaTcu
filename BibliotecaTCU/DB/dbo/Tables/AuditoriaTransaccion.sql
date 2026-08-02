CREATE TABLE [dbo].[AuditoriaTransaccion] (
    [IdAuditoria]       BIGINT         IDENTITY (1, 1) NOT NULL,
    [IdUsuario]         INT            NOT NULL,
    [TipoTransaccion]   VARCHAR (50)   NOT NULL,
    [TablaAfectada]     VARCHAR (50)   NOT NULL,
    [IdRegistro]        INT            NOT NULL,
    [ValoresAnteriores] NVARCHAR (MAX) NULL,
    [ValoresNuevos]     NVARCHAR (MAX) NULL,
    [FechaHoraUTC]      DATETIME       DEFAULT (getdate()) NOT NULL,
    PRIMARY KEY CLUSTERED ([IdAuditoria] ASC),
    CONSTRAINT [CK_Auditoria_Tabla] CHECK ([TablaAfectada] IN ('RecursoBibliografico', 'Usuario', 'Ejemplar', 'Estudiante', 'Prestamo')),
    CONSTRAINT [CK_Auditoria_Tipo] CHECK ([TipoTransaccion] IN ('CrearUsuario', 'ModificarUsuario', 'DesactivarUsuario', 'CrearRecurso', 'ModificarRecurso', 'DesactivarRecurso', 'CrearEjemplar', 'ModificarEjemplar', 'DesactivarEjemplar', 'CrearEstudiante', 'ModificarEstudiante', 'DesactivarEstudiante', 'CrearPrestamo', 'DevolverPrestamo', 'DevolverLibro')),
    FOREIGN KEY ([IdUsuario]) REFERENCES [dbo].[Usuario] ([IdUsuario])
);


GO
CREATE NONCLUSTERED INDEX [IX_AuditoriaTransaccion_IdUsuario]
    ON [dbo].[AuditoriaTransaccion]([IdUsuario] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_AuditoriaTransaccion_TipoTransaccion]
    ON [dbo].[AuditoriaTransaccion]([TipoTransaccion] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_AuditoriaTransaccion_TablaRegistro]
    ON [dbo].[AuditoriaTransaccion]([TablaAfectada] ASC, [IdRegistro] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_AuditoriaTransaccion_FechaHora]
    ON [dbo].[AuditoriaTransaccion]([FechaHoraUTC] DESC);


GO
CREATE NONCLUSTERED INDEX [IX_AuditoriaTransaccion_Compuesto]
    ON [dbo].[AuditoriaTransaccion]([IdUsuario] ASC, [TipoTransaccion] ASC, [FechaHoraUTC] DESC);

