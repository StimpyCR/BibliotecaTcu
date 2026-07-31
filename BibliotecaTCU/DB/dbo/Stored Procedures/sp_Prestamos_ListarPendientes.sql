
CREATE PROCEDURE dbo.sp_Prestamos_ListarPendientes
    @TipoFiltro NVARCHAR(20) = 'TODOS' -- TODOS, ACTIVOS, ATRASADOS
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        p.IdPrestamo,
        p.FechaPrestamo,
        p.FechaDevolucionEsperada,
        e.Nombre AS NombreEstudiante,
        e.Apellidos,
        e.Grado,
        r.Titulo,
        ex.CodigoEjemplar,
        DATEDIFF(DAY, p.FechaDevolucionEsperada, GETDATE()) AS DiasAtraso,
        p.Estado
    FROM dbo.Prestamo p
    INNER JOIN dbo.Estudiante e ON p.IdEstudiante = e.IdEstudiante
    INNER JOIN dbo.Ejemplar ex ON p.IdEjemplar = ex.IdEjemplar
    INNER JOIN dbo.RecursoBibliografico r ON ex.IdRecurso = r.IdRecurso
    WHERE p.Estado IN ('Activo', 'Atrasado')
        AND (@TipoFiltro = 'TODOS' 
            OR (@TipoFiltro = 'ACTIVOS' AND p.FechaDevolucionEsperada > GETDATE())
            OR (@TipoFiltro = 'ATRASADOS' AND p.FechaDevolucionEsperada < GETDATE()))
    ORDER BY p.FechaDevolucionEsperada ASC;
END;
