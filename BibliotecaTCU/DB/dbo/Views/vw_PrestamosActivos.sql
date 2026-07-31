
CREATE VIEW dbo.vw_PrestamosActivos
AS
SELECT 
    p.IdPrestamo,
    p.FechaPrestamo,
    p.FechaDevolucionEsperada,
    DATEDIFF(DAY, p.FechaDevolucionEsperada, GETDATE()) AS DiasAtraso,
    s.Nombre AS NombreEstudiante,
    s.Apellidos,
    s.Grado,
    e.CodigoEjemplar,
    r.Titulo,
    u.Nombre AS Bibliotecario,
    p.Estado
FROM dbo.Prestamo p
INNER JOIN dbo.Estudiante s ON p.IdEstudiante = s.IdEstudiante
INNER JOIN dbo.Ejemplar e ON p.IdEjemplar = e.IdEjemplar
INNER JOIN dbo.RecursoBibliografico r ON e.IdRecurso = r.IdRecurso
INNER JOIN dbo.Usuario u ON p.IdUsuario = u.IdUsuario
WHERE p.Estado IN ('Activo', 'Atrasado');
