
CREATE PROCEDURE dbo.sp_Estudiantes_ObtenerPorId
    @IdEstudiante INT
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
        FechaCreacion
    FROM dbo.Estudiante
    WHERE IdEstudiante = @IdEstudiante;
END;
