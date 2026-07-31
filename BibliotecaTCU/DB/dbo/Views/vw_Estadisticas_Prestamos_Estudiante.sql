
CREATE VIEW dbo.vw_Estadisticas_Prestamos_Estudiante
AS
SELECT 
    e.IdEstudiante,
    e.Identificacion,
    e.Nombre,
    e.Apellidos,
    e.Grado,
    COUNT(p.IdPrestamo) AS TotalPrestamos,
    SUM(CASE WHEN p.Estado = 'Devuelto' THEN 1 ELSE 0 END) AS Devueltos,
    SUM(CASE WHEN p.Estado = 'Activo' THEN 1 ELSE 0 END) AS Activos,
    SUM(CASE WHEN p.Estado = 'Atrasado' THEN 1 ELSE 0 END) AS Atrasados
FROM dbo.Estudiante e
LEFT JOIN dbo.Prestamo p ON e.IdEstudiante = p.IdEstudiante
WHERE e.Estado = 'Activo'
GROUP BY e.IdEstudiante, e.Identificacion, e.Nombre, e.Apellidos, e.Grado;
