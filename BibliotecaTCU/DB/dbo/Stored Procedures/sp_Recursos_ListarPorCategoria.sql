
CREATE PROCEDURE dbo.sp_Recursos_ListarPorCategoria
    @IdCategoria INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        r.IdRecurso,
        r.CodigoInterno,
        r.Titulo,
        r.Autor,
        r.Editorial,
        r.AnoPublicacion,
        r.Ubicacion,
        r.Estado,
        (SELECT COUNT(*) FROM dbo.Ejemplar e WHERE e.IdRecurso = r.IdRecurso AND e.Estado = 'Disponible') AS EjemplaresDisponibles,
        (SELECT COUNT(*) FROM dbo.Ejemplar e WHERE e.IdRecurso = r.IdRecurso) AS EjemplaresTotales
    FROM dbo.RecursoBibliografico r
    WHERE r.IdCategoria = @IdCategoria AND r.Estado = 'Activo'
    ORDER BY r.Titulo ASC;
END;
