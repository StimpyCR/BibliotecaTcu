
CREATE PROCEDURE dbo.sp_Recursos_BuscarPorTitulo
    @Titulo NVARCHAR(255)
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
        c.Nombre AS NombreCategoria,
        r.Ubicacion,
        r.Estado
    FROM dbo.RecursoBibliografico r
    INNER JOIN dbo.Categoria c ON r.IdCategoria = c.IdCategoria
    WHERE r.Estado = 'Activo' AND r.Titulo LIKE '%' + @Titulo + '%'
    ORDER BY r.Titulo ASC;
END;
