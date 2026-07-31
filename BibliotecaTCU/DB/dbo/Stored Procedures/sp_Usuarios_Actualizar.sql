
CREATE PROCEDURE dbo.sp_Usuarios_Actualizar
    @IdUsuario INT,
    @Nombre NVARCHAR(100),
    @Apellidos NVARCHAR(100),
    @IdRol INT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        -- Validar que el usuario exista
        IF NOT EXISTS (SELECT 1 FROM dbo.Usuario WHERE IdUsuario = @IdUsuario)
        BEGIN
            THROW 50003, 'El usuario no existe', 1;
        END

        -- Validar que el rol exista
        IF NOT EXISTS (SELECT 1 FROM dbo.Rol WHERE IdRol = @IdRol)
        BEGIN
            THROW 50002, 'El rol especificado no existe', 1;
        END

        UPDATE dbo.Usuario
        SET 
            Nombre = @Nombre,
            Apellidos = @Apellidos,
            IdRol = @IdRol,
            FechaActualizacion = GETDATE()
        WHERE IdUsuario = @IdUsuario;

    END TRY
    BEGIN CATCH
        THROW;
    END CATCH;
END;
