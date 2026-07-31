
CREATE PROCEDURE dbo.sp_Usuarios_ObtenerPorId
    @IdUsuario INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        u.IdUsuario,
        u.Nombre,
        u.Apellidos,
        u.Correo,
        u.IdRol,
        r.Nombre AS NombreRol,
        u.Estado,
        u.FechaCreacion
    FROM dbo.Usuario u
    INNER JOIN dbo.Rol r ON u.IdRol = r.IdRol
    WHERE u.IdUsuario = @IdUsuario;
END;
