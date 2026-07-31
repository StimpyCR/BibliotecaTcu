
CREATE PROCEDURE dbo.sp_Estudiantes_Crear
    @Identificacion NVARCHAR(20),
    @Nombre NVARCHAR(100),
    @Apellidos NVARCHAR(100),
    @Grado NVARCHAR(20),
    @Seccion NVARCHAR(50),
    @IdEstudianteCreado INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF EXISTS (SELECT 1 FROM dbo.Estudiante WHERE Identificacion = @Identificacion)
        BEGIN
            THROW 50001, 'La identificación ya está registrada', 1;
        END

        INSERT INTO dbo.Estudiante (Identificacion, Nombre, Apellidos, Grado, Seccion, Estado, FechaCreacion, FechaActualizacion)
        VALUES (@Identificacion, @Nombre, @Apellidos, @Grado, @Seccion, 'Activo', GETDATE(), GETDATE());

        SET @IdEstudianteCreado = SCOPE_IDENTITY();

    END TRY
    BEGIN CATCH
        THROW;
    END CATCH;
END;
