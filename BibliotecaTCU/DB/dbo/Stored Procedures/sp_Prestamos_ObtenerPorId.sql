
CREATE PROCEDURE dbo.sp_Prestamos_ObtenerPorId
    @IdPrestamo INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        p.IdPrestamo,
        p.FechaPrestamo,
        p.FechaDevolucionEsperada,
        p.FechaDevolucionReal,
        p.Estado,
        e.IdEstudiante,
        e.Nombre AS NombreEstudiante,
        e.Apellidos AS ApellidosEstudiante,
        e.Identificacion,
        e.Grado,
        ex.IdEjemplar,
        ex.CodigoEjemplar,
        r.IdRecurso,
        r.Titulo,
        r.Autor,
        r.Editorial,
        u.IdUsuario,
        u.Nombre AS NombreBibliotecario,
        u.Apellidos AS ApellidosBibliotecario,
        DATEDIFF(DAY, p.FechaDevolucionEsperada, GETDATE()) AS DiasAtraso
    FROM dbo.Prestamo p
    INNER JOIN dbo.Estudiante e ON p.IdEstudiante = e.IdEstudiante
    INNER JOIN dbo.Ejemplar ex ON p.IdEjemplar = ex.IdEjemplar
    INNER JOIN dbo.RecursoBibliografico r ON ex.IdRecurso = r.IdRecurso
    INNER JOIN dbo.Usuario u ON p.IdUsuario = u.IdUsuario
    WHERE p.IdPrestamo = @IdPrestamo;
END;
