
CREATE VIEW dbo.vw_Actividad_Bibliotecarios
AS
SELECT TOP (1000000)
    u.IdUsuario,
    u.Nombre,
    u.Apellidos,
    COUNT(CASE WHEN a.TipoTransaccion = 'CrearPrestamo' THEN 1 END) AS Prestamos,
    COUNT(CASE WHEN a.TipoTransaccion = 'DevolverLibro' THEN 1 END) AS Devoluciones,
    COUNT(CASE WHEN a.TipoTransaccion LIKE 'Modificar%' THEN 1 END) AS Modificaciones,
    MAX(a.FechaHoraUTC) AS UltimaActividad
FROM dbo.Usuario u
LEFT JOIN dbo.AuditoriaTransaccion a ON u.IdUsuario = a.IdUsuario
    AND a.FechaHoraUTC >= DATEADD(DAY, -30, GETDATE())
WHERE u.Estado = 'Activo'
GROUP BY u.IdUsuario, u.Nombre, u.Apellidos
ORDER BY Prestamos DESC;
