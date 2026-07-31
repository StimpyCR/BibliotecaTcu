
CREATE VIEW dbo.vw_Estado_Prestamos
AS
SELECT TOP (1000000)
    p.IdPrestamo,
    e.Nombre AS NombreEstudiante,
    e.Apellidos,
    e.Grado,
    r.Titulo,
    r.Autor,
    ex.CodigoEjemplar,
    p.FechaPrestamo,
    p.FechaDevolucionEsperada,
    DATEDIFF(DAY, p.FechaDevolucionEsperada, GETDATE()) AS DiasAtraso,
    u.Nombre AS Bibliotecario,
    p.Estado
FROM dbo.Prestamo p
INNER JOIN dbo.Estudiante e ON p.IdEstudiante = e.IdEstudiante
INNER JOIN dbo.Ejemplar ex ON p.IdEjemplar = ex.IdEjemplar
INNER JOIN dbo.RecursoBibliografico r ON ex.IdRecurso = r.IdRecurso
INNER JOIN dbo.Usuario u ON p.IdUsuario = u.IdUsuario
WHERE p.Estado IN ('Activo', 'Atrasado')
ORDER BY p.FechaDevolucionEsperada ASC;
