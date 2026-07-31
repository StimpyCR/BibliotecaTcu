
CREATE PROCEDURE dbo.sp_Usuarios_Desactivar
    @IdUsuario INT,
    @IdUsuarioAuditoria INT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF NOT EXISTS (SELECT 1 FROM dbo.Usuario WHERE IdUsuario = @IdUsuario)
        BEGIN
            THROW 50003, 'El usuario no existe', 1;
        END

        UPDATE dbo.Usuario
        SET Estado = 'Inactivo', FechaActualizacion = GETDATE()
        WHERE IdUsuario = @IdUsuario;

        -- Registrar auditoría
        INSERT INTO dbo.AuditoriaTransaccion (IdUsuario, TipoTransaccion, TablaAfectada, IdRegistro, ValoresNuevos, FechaHoraUTC)
        VALUES (@IdUsuarioAuditoria, 'DesactivarUsuario', 'Usuario', @IdUsuario, '{"Estado": "Inactivo"}', GETDATE());

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
