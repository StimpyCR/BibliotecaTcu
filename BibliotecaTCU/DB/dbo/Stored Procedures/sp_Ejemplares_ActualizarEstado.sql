
CREATE PROCEDURE dbo.sp_Ejemplares_ActualizarEstado
    @IdEjemplar INT,
    @NuevoEstado NVARCHAR(20),
    @IdUsuarioAuditoria INT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.Ejemplar WHERE IdEjemplar = @IdEjemplar)
        BEGIN
            THROW 50001, 'El ejemplar no existe', 1;
        END

        IF @NuevoEstado NOT IN ('Disponible', 'Prestado', 'Dañado', 'Extraviado', 'EnReparacion')
        BEGIN
            THROW 50002, 'Estado inválido', 1;
        END

        UPDATE dbo.Ejemplar
        SET Estado = @NuevoEstado, FechaActualizacion = GETDATE()
        WHERE IdEjemplar = @IdEjemplar;

        INSERT INTO dbo.AuditoriaTransaccion (IdUsuario, TipoTransaccion, TablaAfectada, IdRegistro, ValoresNuevos, FechaHoraUTC)
        VALUES (@IdUsuarioAuditoria, 'ModificarEjemplar', 'Ejemplar', @IdEjemplar, '{"Estado": "' + @NuevoEstado + '"}', GETDATE());

    END TRY
    BEGIN CATCH
        THROW;
    END CATCH;
END;
