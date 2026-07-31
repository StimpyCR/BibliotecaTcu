
CREATE VIEW dbo.vw_EjemplaresDisponibles
AS
SELECT 
    e.IdEjemplar,
    e.CodigoEjemplar,
    r.IdRecurso,
    r.Titulo,
    r.Autor,
    c.Nombre AS Categoria,
    r.Ubicacion,
    e.FechaCreacion
FROM dbo.Ejemplar e
INNER JOIN dbo.RecursoBibliografico r ON e.IdRecurso = r.IdRecurso
INNER JOIN dbo.Categoria c ON r.IdCategoria = c.IdCategoria
WHERE e.Estado = 'Disponible' AND r.Estado = 'Activo';
