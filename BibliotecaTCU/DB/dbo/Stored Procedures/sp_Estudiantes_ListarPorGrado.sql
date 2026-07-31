
CREATE PROCEDURE dbo.sp_Estudiantes_ListarPorGrado
    @Grado NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        IdEstudiante,
        Identificacion,
        Nombre,
        Apellidos,
        Grado,
        Seccion,
        Estado,
        (SELECT COUNT(*) FROM dbo.Prestamo p WHERE p.IdEstudiante = e.IdEstudiante AND p.Estado = 'Activo') AS PrestamosActivos
    FROM dbo.Estudiante e
    WHERE e.Grado = @Grado AND e.Estado = 'Activo'
    ORDER BY e.Nombre ASC;
END;
