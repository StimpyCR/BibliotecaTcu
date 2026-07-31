
CREATE PROCEDURE dbo.sp_Auditoria_ObtenerHistorial
    @FechaInicio DATETIME,
    @FechaFin DATETIME,
    @TipoTransaccion NVARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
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
    WHERE a.FechaHoraUTC >= @FechaInicio 
        AND a.FechaHoraUTC <= @FechaFin
        AND (@TipoTransaccion IS NULL OR a.TipoTransaccion = @TipoTransaccion)
    ORDER BY a.FechaHoraUTC DESC;
END;
