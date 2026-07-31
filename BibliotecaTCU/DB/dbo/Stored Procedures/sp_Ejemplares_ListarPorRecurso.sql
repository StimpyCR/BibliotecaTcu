
CREATE PROCEDURE dbo.sp_Ejemplares_ListarPorRecurso
    @IdRecurso INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        e.IdEjemplar,
        e.CodigoEjemplar,
        e.Estado,
        e.FechaCreacion,
        CASE 
            WHEN e.Estado = 'Disponible' THEN 'Disponible para préstamo'
            WHEN e.Estado = 'Prestado' THEN 'En poder del estudiante'
            WHEN e.Estado = 'Dañado' THEN 'Requiere reparación'
            WHEN e.Estado = 'Extraviado' THEN 'No se puede ubicar'
            WHEN e.Estado = 'EnReparacion' THEN 'En proceso de reparación'
        END AS DescripcionEstado
    FROM dbo.Ejemplar e
    WHERE e.IdRecurso = @IdRecurso
    ORDER BY e.CodigoEjemplar ASC;
END;
