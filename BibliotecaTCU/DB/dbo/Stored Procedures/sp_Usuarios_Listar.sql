
CREATE PROCEDURE dbo.sp_Usuarios_Listar
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        u.IdUsuario,
        u.Nombre,
        u.Apellidos,
        u.Correo,
        r.Nombre AS NombreRol,
        u.Estado,
        u.FechaCreacion,
        u.FechaActualizacion
    FROM dbo.Usuario u
    INNER JOIN dbo.Rol r ON u.IdRol = r.IdRol
    WHERE u.Estado = 'Activo'
    ORDER BY u.Nombre ASC;
END;
