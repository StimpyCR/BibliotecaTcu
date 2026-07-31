
CREATE VIEW dbo.vw_Recursos_Mas_Consultados
AS
SELECT TOP (1000000)
    r.IdRecurso,
    r.Titulo,
    r.Autor,
    c.Nombre AS Categoria,
    COUNT(p.IdPrestamo) AS TotalPrestamos,
    MAX(p.FechaPrestamo) AS UltimoPrestamo
FROM dbo.RecursoBibliografico r
LEFT JOIN dbo.Ejemplar e ON r.IdRecurso = e.IdRecurso
LEFT JOIN dbo.Prestamo p ON e.IdEjemplar = p.IdEjemplar
INNER JOIN dbo.Categoria c ON r.IdCategoria = c.IdCategoria
WHERE r.Estado = 'Activo'
GROUP BY r.IdRecurso, r.Titulo, r.Autor, c.Nombre
ORDER BY TotalPrestamos DESC;
