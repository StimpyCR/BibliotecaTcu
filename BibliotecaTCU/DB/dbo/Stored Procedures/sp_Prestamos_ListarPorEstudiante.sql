
CREATE PROCEDURE dbo.sp_Prestamos_ListarPorEstudiante
    @IdEstudiante INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        p.IdPrestamo,
        p.FechaPrestamo,
        p.FechaDevolucionEsperada,
        r.Titulo,
        r.Autor,
        ex.CodigoEjemplar,
        p.Estado,
        DATEDIFF(DAY, p.FechaDevolucionEsperada, GETDATE()) AS DiasAtraso,
        CASE 
            WHEN p.Estado = 'Devuelto' THEN 'Devuelto'
            WHEN DATEDIFF(DAY, p.FechaDevolucionEsperada, GETDATE()) > 0 THEN 'Atrasado'
            ELSE 'Activo'
        END AS EstadoActual
    FROM dbo.Prestamo p
    INNER JOIN dbo.Ejemplar ex ON p.IdEjemplar = ex.IdEjemplar
    INNER JOIN dbo.RecursoBibliografico r ON ex.IdRecurso = r.IdRecurso
    WHERE p.IdEstudiante = @IdEstudiante
    ORDER BY p.FechaPrestamo DESC;
END;
