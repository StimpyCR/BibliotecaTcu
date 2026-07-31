
CREATE PROCEDURE dbo.sp_Recursos_Crear
    @CodigoInterno NVARCHAR(50),
    @Titulo NVARCHAR(255),
    @Autor NVARCHAR(150),
    @Editorial NVARCHAR(150),
    @AnoPublicacion INT,
    @IdCategoria INT,
    @Ubicacion NVARCHAR(100),
    @Descripcion NVARCHAR(500),
    @IdRecursoCreado INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF EXISTS (SELECT 1 FROM dbo.RecursoBibliografico WHERE CodigoInterno = @CodigoInterno)
        BEGIN
            THROW 50001, 'El código interno ya existe', 1;
        END

        IF NOT EXISTS (SELECT 1 FROM dbo.Categoria WHERE IdCategoria = @IdCategoria)
        BEGIN
            THROW 50002, 'La categoría no existe', 1;
        END

        INSERT INTO dbo.RecursoBibliografico (CodigoInterno, Titulo, Autor, Editorial, AnoPublicacion, IdCategoria, Ubicacion, Descripcion, Estado, FechaCreacion, FechaActualizacion)
        VALUES (@CodigoInterno, @Titulo, @Autor, @Editorial, @AnoPublicacion, @IdCategoria, @Ubicacion, @Descripcion, 'Activo', GETDATE(), GETDATE());

        SET @IdRecursoCreado = SCOPE_IDENTITY();

    END TRY
    BEGIN CATCH
        THROW;
    END CATCH;
END;
