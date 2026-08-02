using System.Collections.Concurrent;
using AB;

namespace AD;

/// <summary>Repositorio transitorio para desarrollo; puede reemplazarse por una implementación EF/SQL Server sin cambiar la capa de negocio.</summary>
public sealed class InMemoryBibliotecaRepository : IBibliotecaRepository
{
    private readonly ConcurrentDictionary<int, Usuario> _usuarios = new(); private readonly ConcurrentDictionary<int, Recurso> _recursos = new();
    private readonly ConcurrentDictionary<int, Ejemplar> _ejemplares = new(); private readonly ConcurrentDictionary<int, Estudiante> _estudiantes = new(); private readonly ConcurrentDictionary<int, Prestamo> _prestamos = new();
    private int _usuarioId; private int _recursoId; private int _ejemplarId; private int _estudianteId; private int _prestamoId;
    public Usuario? UsuarioPorCorreo(string correo) => _usuarios.Values.SingleOrDefault(x => x.Correo.Equals(correo, StringComparison.OrdinalIgnoreCase));
    public Usuario? UsuarioPorId(int id) => _usuarios.GetValueOrDefault(id); public IEnumerable<Usuario> Usuarios() => _usuarios.Values.OrderBy(x => x.Id);
    public Usuario AgregarUsuario(Usuario x) { var u = new Usuario { Id = Interlocked.Increment(ref _usuarioId), Nombre=x.Nombre, Apellidos=x.Apellidos, Correo=x.Correo, PasswordHash=x.PasswordHash, IdRol=x.IdRol, Activo=x.Activo }; _usuarios[u.Id]=u; return u; }
    public void GuardarUsuario(Usuario x) => _usuarios[x.Id]=x;
    public IEnumerable<Recurso> Recursos() => _recursos.Values.Where(x => x.Activo).OrderBy(x => x.Id); public Recurso? RecursoPorId(int id) => _recursos.GetValueOrDefault(id);
    public Recurso AgregarRecurso(Recurso x) { var r=new Recurso { Id=Interlocked.Increment(ref _recursoId), Datos=x.Datos, Activo=x.Activo }; _recursos[r.Id]=r; return r; }
    public void GuardarRecurso(Recurso x) => _recursos[x.Id]=x;
    public IEnumerable<Ejemplar> EjemplaresPorRecurso(int id) => _ejemplares.Values.Where(x => x.IdRecurso==id).OrderBy(x=>x.Id); public Ejemplar? EjemplarPorId(int id) => _ejemplares.GetValueOrDefault(id); public Ejemplar? EjemplarPorCodigo(string codigo) => _ejemplares.Values.SingleOrDefault(x => x.Codigo.Equals(codigo, StringComparison.OrdinalIgnoreCase)); public void GuardarEjemplar(Ejemplar x) => _ejemplares[x.Id]=x;
    public Estudiante? EstudiantePorId(int id) => _estudiantes.GetValueOrDefault(id); public IEnumerable<Estudiante> Estudiantes() => _estudiantes.Values.Where(x=>x.Activo).OrderBy(x=>x.Id);
    public Estudiante AgregarEstudiante(Estudiante x) { var e=new Estudiante { Id=Interlocked.Increment(ref _estudianteId), Datos=x.Datos, Activo=x.Activo }; _estudiantes[e.Id]=e; return e; }
    public void GuardarEstudiante(Estudiante x) => _estudiantes[x.Id]=x;
    public IEnumerable<Prestamo> Prestamos() => _prestamos.Values.OrderByDescending(x=>x.Id); public Prestamo? PrestamoPorId(int id) => _prestamos.GetValueOrDefault(id);
    public Prestamo AgregarPrestamo(Prestamo x) { var p=new Prestamo { Id=Interlocked.Increment(ref _prestamoId), IdEjemplar=x.IdEjemplar, IdEstudiante=x.IdEstudiante, IdUsuario=x.IdUsuario, FechaPrestamo=x.FechaPrestamo, FechaEsperada=x.FechaEsperada, FechaReal=x.FechaReal, Estado=x.Estado }; _prestamos[p.Id]=p; return p; }
    public void GuardarPrestamo(Prestamo x) => _prestamos[x.Id]=x;
    public IEnumerable<Categoria> Categorias() => [new Categoria { Id = 1, Nombre = "General" }];
    public IEnumerable<AuditoriaResponse> Auditoria(DateTime? fechaInicio, DateTime? fechaFin, string? tipo) => [];
    public void RegistrarAuditoria(int idUsuario, string tipo, string tabla, int idRegistro, string? valoresAnteriores, string? valoresNuevos) { }
    public Ejemplar AgregarEjemplar(Ejemplar x) { var e=new Ejemplar { Id=Interlocked.Increment(ref _ejemplarId), IdRecurso=x.IdRecurso, Codigo=x.Codigo, Estado=x.Estado }; _ejemplares[e.Id]=e; return e; }
}
