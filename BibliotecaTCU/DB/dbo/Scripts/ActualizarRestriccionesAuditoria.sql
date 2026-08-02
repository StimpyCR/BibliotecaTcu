/* Ejecutar una vez en BibliotecaEducativa antes de habilitar la auditoría ampliada. */
DECLARE @sql NVARCHAR(MAX) = N'';
SELECT @sql += N'ALTER TABLE dbo.AuditoriaTransaccion DROP CONSTRAINT [' + name + N'];'
FROM sys.check_constraints
WHERE parent_object_id = OBJECT_ID(N'dbo.AuditoriaTransaccion');
EXEC sp_executesql @sql;
GO

ALTER TABLE dbo.AuditoriaTransaccion ADD CONSTRAINT CK_Auditoria_Tabla
CHECK (TablaAfectada IN ('Usuario','RecursoBibliografico','Ejemplar','Estudiante','Prestamo'));
GO
ALTER TABLE dbo.AuditoriaTransaccion ADD CONSTRAINT CK_Auditoria_Tipo
CHECK (TipoTransaccion IN ('CrearUsuario','ModificarUsuario','DesactivarUsuario','CrearRecurso','ModificarRecurso','DesactivarRecurso','CrearEjemplar','ModificarEjemplar','DesactivarEjemplar','CrearEstudiante','ModificarEstudiante','DesactivarEstudiante','CrearPrestamo','DevolverPrestamo','DevolverLibro'));
GO
