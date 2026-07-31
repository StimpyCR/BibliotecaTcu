
CREATE PROCEDURE dbo.sp_Recursos_ObtenerPorId
    @IdRecurso INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        r.IdRecurso,
        r.CodigoInterno,
        r.Titulo,
        r.Autor,
        r.Editorial,
        r.AnoPublicacion,
        r.IdCategoria,
        c.Nombre AS NombreCategoria,
        r.Ubicacion,
        r.Descripcion,
        r.Estado,
        r.FechaCreacion,
        r.FechaActualizacion
    FROM dbo.RecursoBibliografico r
    INNER JOIN dbo.Categoria c ON r.IdCategoria = c.IdCategoria
    WHERE r.IdRecurso = @IdRecurso;
END;
