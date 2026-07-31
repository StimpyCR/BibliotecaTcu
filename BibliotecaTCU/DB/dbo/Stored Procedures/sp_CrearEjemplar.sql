
CREATE PROCEDURE dbo.sp_CrearEjemplar
    @IdRecurso INT,
    @CodigoEjemplar VARCHAR(50),
    @IdUsuario INT,
    @IdEjemplar INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        IF NOT EXISTS (SELECT 1 FROM dbo.RecursoBibliografico WHERE IdRecurso = @IdRecurso)
        BEGIN
            THROW 50005, 'El recurso bibliográfico no existe', 1;
        END
        
        IF EXISTS (SELECT 1 FROM dbo.Ejemplar WHERE CodigoEjemplar = @CodigoEjemplar)
        BEGIN
            THROW 50006, 'El código de ejemplar ya existe', 1;
        END
        
        INSERT INTO dbo.Ejemplar (IdRecurso, CodigoEjemplar, Estado, FechaCreacion, FechaActualizacion)
        VALUES (@IdRecurso, @CodigoEjemplar, 'Disponible', GETDATE(), GETDATE());
        
        SET @IdEjemplar = SCOPE_IDENTITY();
        
        INSERT INTO dbo.AuditoriaTransaccion (IdUsuario, TipoTransaccion, TablaAfectada, IdRegistro, ValoresNuevos, FechaHoraUTC)
        VALUES (@IdUsuario, 'CrearEjemplar', 'Ejemplar', @IdEjemplar,
                '{"IdRecurso": ' + CAST(@IdRecurso AS VARCHAR) + ', "CodigoEjemplar": "' + @CodigoEjemplar + '", "Estado": "Disponible"}',
                GETDATE());
        
        COMMIT TRANSACTION;
        
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
