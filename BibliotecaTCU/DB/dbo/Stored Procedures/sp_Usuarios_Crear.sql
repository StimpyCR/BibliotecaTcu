
CREATE PROCEDURE dbo.sp_Usuarios_Crear
    @Nombre NVARCHAR(100),
    @Apellidos NVARCHAR(100),
    @Correo NVARCHAR(100),
    @PasswordHash NVARCHAR(255),
    @IdRol INT,
    @IdUsuarioCreado INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        -- Validar que el correo no exista
        IF EXISTS (SELECT 1 FROM dbo.Usuario WHERE Correo = @Correo)
        BEGIN
            THROW 50001, 'El correo ya está registrado', 1;
        END

        -- Validar que el rol exista
        IF NOT EXISTS (SELECT 1 FROM dbo.Rol WHERE IdRol = @IdRol)
        BEGIN
            THROW 50002, 'El rol especificado no existe', 1;
        END

        -- Insertar usuario
        INSERT INTO dbo.Usuario (Nombre, Apellidos, Correo, PasswordHash, IdRol, Estado, FechaCreacion, FechaActualizacion)
        VALUES (@Nombre, @Apellidos, @Correo, @PasswordHash, @IdRol, 'Activo', GETDATE(), GETDATE());

        SET @IdUsuarioCreado = SCOPE_IDENTITY();

    END TRY
    BEGIN CATCH
        THROW;
    END CATCH;
END;
