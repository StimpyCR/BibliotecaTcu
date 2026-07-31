
CREATE PROCEDURE dbo.sp_Recursos_BuscarPorAutor
    @Autor NVARCHAR(150)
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
        r.Ubicacion
    FROM dbo.RecursoBibliografico r
    INNER JOIN dbo.Categoria c ON r.IdCategoria = c.IdCategoria
    WHERE r.Estado = 'Activo' AND r.Autor LIKE '%' + @Autor + '%'
    ORDER BY r.Autor ASC;
END;
