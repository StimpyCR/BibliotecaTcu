
CREATE PROCEDURE dbo.sp_Prestamos_MarcarComoDevoluciones
AS
BEGIN
    SET NOCOUNT ON;

    -- Actualizar préstamos que están vencidos pero aún marcados como activos
    UPDATE dbo.Prestamo
    SET Estado = 'Atrasado'
    WHERE Estado = 'Activo' 
        AND FechaDevolucionEsperada < CAST(GETDATE() AS DATE);
END;
