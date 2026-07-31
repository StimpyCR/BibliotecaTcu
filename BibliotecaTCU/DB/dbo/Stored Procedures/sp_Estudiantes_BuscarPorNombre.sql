
CREATE PROCEDURE dbo.sp_Estudiantes_BuscarPorNombre
    @Nombre NVARCHAR(100)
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
        Estado
    FROM dbo.Estudiante
    WHERE Estado = 'Activo' AND (Nombre LIKE '%' + @Nombre + '%' OR Apellidos LIKE '%' + @Nombre + '%')
    ORDER BY Nombre ASC;
END;
