
CREATE VIEW dbo.vw_Disponibilidad_Ejemplares
AS
SELECT 
    r.IdRecurso,
    r.Titulo,
    r.Autor,
    r.Editorial,
    c.Nombre AS Categoria,
    COUNT(e.IdEjemplar) AS TotalEjemplares,
    SUM(CASE WHEN e.Estado = 'Disponible' THEN 1 ELSE 0 END) AS Disponibles,
    SUM(CASE WHEN e.Estado = 'Prestado' THEN 1 ELSE 0 END) AS Prestados,
    SUM(CASE WHEN e.Estado = 'Dañado' THEN 1 ELSE 0 END) AS Dañados,
    SUM(CASE WHEN e.Estado = 'EnReparacion' THEN 1 ELSE 0 END) AS EnReparacion,
    SUM(CASE WHEN e.Estado = 'Extraviado' THEN 1 ELSE 0 END) AS Extraviados
FROM dbo.RecursoBibliografico r
INNER JOIN dbo.Categoria c ON r.IdCategoria = c.IdCategoria
INNER JOIN dbo.Ejemplar e ON r.IdRecurso = e.IdRecurso
WHERE r.Estado = 'Activo'
GROUP BY r.IdRecurso, r.Titulo, r.Autor, r.Editorial, c.Nombre;
