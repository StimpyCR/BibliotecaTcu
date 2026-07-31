/*
  Ejecútese una sola vez sobre la base de datos BibliotecaEducativa.
  Credenciales iniciales: admin@biblioteca.local / Admin123!
  Cambie la contraseña mediante una futura función de administración antes de producción.
*/
USE [BibliotecaEducativa];
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Rol WHERE Nombre = 'Administrador')
BEGIN
    INSERT INTO dbo.Rol (Nombre, Descripcion)
    VALUES ('Administrador', 'Acceso completo al sistema');
END;
GO

DECLARE @IdRolAdministrador INT =
    (SELECT IdRol FROM dbo.Rol WHERE Nombre = 'Administrador');

IF NOT EXISTS (SELECT 1 FROM dbo.Usuario WHERE Correo = 'admin@biblioteca.local')
BEGIN
    /* Hash ASP.NET Core Identity V3 para la clave temporal Admin123!. */
    INSERT INTO dbo.Usuario (Nombre, Apellidos, Correo, PasswordHash, IdRol, Estado)
    VALUES
    (
        'Administrador',
        'Sistema',
        'admin@biblioteca.local',
        'AQAAAAIAAYagAAAAEDiy67ZFaLP4xnvSi2wkHyPAUWxGWjaY1kelPkGNyuC1iQRXqk83tPO9n8CkQRCgIw==',
        @IdRolAdministrador,
        'Activo'
    );
END;
GO

SELECT IdUsuario, Nombre, Apellidos, Correo, IdRol, Estado
FROM dbo.Usuario
WHERE Correo = 'admin@biblioteca.local';
