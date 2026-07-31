
CREATE PROCEDURE dbo.sp_Usuarios_ObtenerPorCorreo
    @Correo NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        IdUsuario,
        Nombre,
        Apellidos,
        Correo,
        PasswordHash,
        IdRol,
        Estado,
        FechaCreacion
    FROM dbo.Usuario
    WHERE Correo = @Correo AND Estado = 'Activo';
END;
