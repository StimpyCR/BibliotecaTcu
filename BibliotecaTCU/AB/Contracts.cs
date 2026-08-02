namespace AB;

public record LoginRequest(string Correo, string Password);
public record LoginResponse(int IdUsuario, string Nombre, string Apellidos, string Correo, int IdRol, string NombreRol, string Token);
public record CrearUsuarioRequest(string Nombre, string Apellidos, string Correo, string Password, int IdRol);
public record ActualizarUsuarioRequest(string Nombre, string Apellidos, int IdRol);
public record UsuarioResponse(int IdUsuario, string Nombre, string Apellidos, string Correo, string NombreRol, string Estado);
public record CrearRecursoRequest(string CodigoInterno, string Titulo, string Autor, string? Editorial, int AnoPublicacion, int IdCategoria, string? Ubicacion, string? Descripcion);
public record ActualizarRecursoRequest(string Titulo, string Autor, string? Editorial, int AnoPublicacion, int IdCategoria, string? Ubicacion, string? Descripcion);
public record RecursoResponse(int IdRecurso, string CodigoInterno, string Titulo, string Autor, string? Editorial, int AnoPublicacion, string NombreCategoria, string? Ubicacion, string Estado, int EjemplaresDisponibles, int EjemplaresTotales);
public record EjemplarResponse(int IdEjemplar, string CodigoEjemplar, string Estado, string? DescripcionEstado);
public record CrearEjemplarRequest(string CodigoEjemplar);
public record ActualizarEjemplarEstadoRequest(string NuevoEstado);
public record CrearEstudianteRequest(string Identificacion, string Nombre, string Apellidos, string Grado, string? Seccion);
public record ActualizarEstudianteRequest(string Nombre, string Apellidos, string Grado, string? Seccion);
public record EstudianteResponse(int IdEstudiante, string Identificacion, string Nombre, string Apellidos, string Grado, string? Seccion, string Estado, int PrestamosActivos);
public record CrearPrestamoRequest(int IdEjemplar, int IdEstudiante, DateTime FechaDevolucionEsperada);
public record DevolverPrestamoRequest(DateTime? FechaDevolucionReal);
public record PrestamoResponse(int IdPrestamo, DateTime FechaPrestamo, DateTime FechaDevolucionEsperada, DateTime? FechaDevolucionReal, string Estado, int IdEjemplar, int IdEstudiante, string NombreEstudiante, string Titulo, string NombreBibliotecario, int DiasAtraso);
public record CategoriaResponse(int IdCategoria, string Nombre);
public sealed class Categoria { public int Id { get; init; } public required string Nombre { get; init; } }
public record AuditoriaResponse(int IdAuditoria, DateTime FechaHoraUtc, string Usuario, string TipoTransaccion, string TablaAfectada, int IdRegistro, string? ValoresAnteriores, string? ValoresNuevos);
public record ApiResponse<T>(bool Success, string Message, T? Data, IEnumerable<string>? Errors = null);

public sealed class Usuario
{
    public int Id { get; init; }
    public required string Nombre { get; set; }
    public required string Apellidos { get; set; }
    public required string Correo { get; init; }
    public required string PasswordHash { get; set; }
    public int IdRol { get; set; }
    public bool Activo { get; set; } = true;
}

public sealed class Recurso { public int Id { get; init; } public required CrearRecursoRequest Datos { get; set; } public bool Activo { get; set; } = true; }
public sealed class Ejemplar { public int Id { get; init; } public int IdRecurso { get; init; } public required string Codigo { get; init; } public string Estado { get; set; } = "Disponible"; }
public sealed class Estudiante { public int Id { get; init; } public required CrearEstudianteRequest Datos { get; set; } public bool Activo { get; set; } = true; }
public sealed class Prestamo { public int Id { get; init; } public int IdEjemplar { get; init; } public int IdEstudiante { get; init; } public int IdUsuario { get; init; } public DateTime FechaPrestamo { get; init; } public DateTime FechaEsperada { get; init; } public DateTime? FechaReal { get; set; } public string Estado { get; set; } = "Activo"; }
