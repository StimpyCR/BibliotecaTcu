
CREATE VIEW dbo.vw_HistorialAuditoria
AS
SELECT TOP (1000000)
    a.IdAuditoria,
    a.FechaHoraUTC,
    u.Nombre AS Usuario,
    u.Apellidos,
    a.TipoTransaccion,
    a.TablaAfectada,
    a.IdRegistro,
    a.ValoresAnteriores,
    a.ValoresNuevos
FROM dbo.AuditoriaTransaccion a
INNER JOIN dbo.Usuario u ON a.IdUsuario = u.IdUsuario
ORDER BY a.FechaHoraUTC DESC;
