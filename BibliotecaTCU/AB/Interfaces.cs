namespace AB;

public interface IBibliotecaRepository
{
    Usuario? UsuarioPorCorreo(string correo); Usuario? UsuarioPorId(int id); IEnumerable<Usuario> Usuarios(); Usuario AgregarUsuario(Usuario usuario); void GuardarUsuario(Usuario usuario);
    IEnumerable<Recurso> Recursos(); Recurso? RecursoPorId(int id); Recurso AgregarRecurso(Recurso recurso); void GuardarRecurso(Recurso recurso); IEnumerable<Ejemplar> EjemplaresPorRecurso(int idRecurso); Ejemplar? EjemplarPorId(int id); Ejemplar? EjemplarPorCodigo(string codigo); Ejemplar AgregarEjemplar(Ejemplar ejemplar); void GuardarEjemplar(Ejemplar ejemplar);
    IEnumerable<Estudiante> Estudiantes(); Estudiante? EstudiantePorId(int id); Estudiante AgregarEstudiante(Estudiante estudiante); void GuardarEstudiante(Estudiante estudiante);
    IEnumerable<Prestamo> Prestamos(); Prestamo? PrestamoPorId(int id); Prestamo AgregarPrestamo(Prestamo prestamo); void GuardarPrestamo(Prestamo prestamo);
    IEnumerable<Categoria> Categorias();
    IEnumerable<AuditoriaResponse> Auditoria(DateTime? fechaInicio, DateTime? fechaFin, string? tipo);
    void RegistrarAuditoria(int idUsuario, string tipo, string tabla, int idRegistro, string? valoresAnteriores, string? valoresNuevos);
}
public interface IAuthService { LoginResponse Login(LoginRequest request); }
public interface IAuditoriaService { void Registrar(int idUsuario, string tipo, string tabla, int idRegistro, object? valoresAnteriores = null, object? valoresNuevos = null); }
public interface IBibliotecaService
{
    UsuarioResponse CrearUsuario(CrearUsuarioRequest request); IEnumerable<UsuarioResponse> ListarUsuarios(); UsuarioResponse ObtenerUsuario(int id); UsuarioResponse ActualizarUsuario(int id, ActualizarUsuarioRequest request); void DesactivarUsuario(int id); void ActivarUsuario(int id);
    RecursoResponse CrearRecurso(CrearRecursoRequest request); IEnumerable<RecursoResponse> ListarRecursos(string? q, int pagina, int tamano); RecursoResponse ObtenerRecurso(int id); RecursoResponse ActualizarRecurso(int id, ActualizarRecursoRequest request); void DesactivarRecurso(int id); void ActivarRecurso(int id); IEnumerable<RecursoResponse> BuscarRecursos(string q, bool porAutor); IEnumerable<RecursoResponse> RecursosPorCategoria(int idCategoria); EjemplarResponse CrearEjemplar(int idRecurso, CrearEjemplarRequest request); IEnumerable<EjemplarResponse> EjemplaresPorRecurso(int idRecurso); EjemplarResponse ActualizarEstadoEjemplar(int id, ActualizarEjemplarEstadoRequest request);
    EstudianteResponse CrearEstudiante(CrearEstudianteRequest request); IEnumerable<EstudianteResponse> ListarEstudiantes(string? q, string? grado); EstudianteResponse ObtenerEstudiante(int id); EstudianteResponse ActualizarEstudiante(int id, ActualizarEstudianteRequest request); void DesactivarEstudiante(int id); void ActivarEstudiante(int id);
    PrestamoResponse CrearPrestamo(CrearPrestamoRequest request, int idUsuario); PrestamoResponse ObtenerPrestamo(int id); IEnumerable<PrestamoResponse> PrestamosPorEstudiante(int idEstudiante); IEnumerable<PrestamoResponse> PrestamosPendientes(string filtro); PrestamoResponse DevolverPrestamo(int id, DevolverPrestamoRequest request);
    IEnumerable<CategoriaResponse> ListarCategorias();
    IEnumerable<AuditoriaResponse> ObtenerAuditoria(DateTime? fechaInicio, DateTime? fechaFin, string? tipo);
}
