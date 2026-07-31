
CREATE PROCEDURE dbo.sp_DevolverLibro
    @IdPrestamo INT,
    @IdUsuario INT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        IF NOT EXISTS (SELECT 1 FROM dbo.Prestamo WHERE IdPrestamo = @IdPrestamo AND Estado = 'Activo')
        BEGIN
            THROW 50004, 'El préstamo no existe o ya fue devuelto', 1;
        END
        
        DECLARE @IdEjemplar INT, @EstadoAnterior VARCHAR(15);
        SELECT @IdEjemplar = IdEjemplar, @EstadoAnterior = Estado
        FROM dbo.Prestamo
        WHERE IdPrestamo = @IdPrestamo;
        
        UPDATE dbo.Prestamo 
        SET Estado = 'Devuelto', FechaDevolucionReal = GETDATE()
        WHERE IdPrestamo = @IdPrestamo;
        
        UPDATE dbo.Ejemplar 
        SET Estado = 'Disponible', FechaActualizacion = GETDATE()
        WHERE IdEjemplar = @IdEjemplar;
        
        INSERT INTO dbo.AuditoriaTransaccion (IdUsuario, TipoTransaccion, TablaAfectada, IdRegistro, ValoresAnteriores, ValoresNuevos, FechaHoraUTC)
        VALUES (@IdUsuario, 'DevolverLibro', 'Prestamo', @IdPrestamo,
                '{"Estado": "' + @EstadoAnterior + '", "FechaDevolucionReal": null}',
                '{"Estado": "Devuelto", "FechaDevolucionReal": "' + CONVERT(VARCHAR(10), GETDATE(), 120) + '"}',
                GETDATE());
        
        COMMIT TRANSACTION;
        
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
