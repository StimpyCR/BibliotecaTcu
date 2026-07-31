
CREATE PROCEDURE dbo.sp_RegistrarPrestamo
    @IdEjemplar INT,
    @IdEstudiante INT,
    @IdUsuario INT,
    @FechaDevolucionEsperada DATETIME,
    @IdPrestamo INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        IF NOT EXISTS (SELECT 1 FROM dbo.Ejemplar WHERE IdEjemplar = @IdEjemplar AND Estado = 'Disponible')
        BEGIN
            THROW 50001, 'El ejemplar no existe o no está disponible', 1;
        END
        
        IF NOT EXISTS (SELECT 1 FROM dbo.Estudiante WHERE IdEstudiante = @IdEstudiante AND Estado = 'Activo')
        BEGIN
            THROW 50002, 'El estudiante no existe o está inactivo', 1;
        END
        
        IF NOT EXISTS (SELECT 1 FROM dbo.Usuario WHERE IdUsuario = @IdUsuario)
        BEGIN
            THROW 50003, 'El usuario no existe', 1;
        END
        
        INSERT INTO dbo.Prestamo (IdEjemplar, IdEstudiante, IdUsuario, FechaPrestamo, FechaDevolucionEsperada, Estado, FechaCreacion)
        VALUES (@IdEjemplar, @IdEstudiante, @IdUsuario, GETDATE(), @FechaDevolucionEsperada, 'Activo', GETDATE());
        
        SET @IdPrestamo = SCOPE_IDENTITY();
        
        UPDATE dbo.Ejemplar 
        SET Estado = 'Prestado', FechaActualizacion = GETDATE()
        WHERE IdEjemplar = @IdEjemplar;
        
        INSERT INTO dbo.AuditoriaTransaccion (IdUsuario, TipoTransaccion, TablaAfectada, IdRegistro, ValoresNuevos, FechaHoraUTC)
        VALUES (@IdUsuario, 'CrearPrestamo', 'Prestamo', @IdPrestamo,
                '{"IdEjemplar": ' + CAST(@IdEjemplar AS VARCHAR) + ', "IdEstudiante": ' + CAST(@IdEstudiante AS VARCHAR) + ', "FechaDevolucionEsperada": "' + CONVERT(VARCHAR(10), @FechaDevolucionEsperada, 120) + '"}',
                GETDATE());
        
        COMMIT TRANSACTION;
        
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
