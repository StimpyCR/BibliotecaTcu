using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AB;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace FL;

public sealed class BusinessException(string message) : Exception(message);

public sealed class AuthService(IBibliotecaRepository repository, IConfiguration configuration) : IAuthService
{
    private readonly PasswordHasher<Usuario> _hasher = new();
    public LoginResponse Login(LoginRequest request)
    {
        var user = repository.UsuarioPorCorreo(request.Correo) ?? throw new BusinessException("Correo o contraseña inválidos.");
        if (!user.Activo || _hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password) == PasswordVerificationResult.Failed) throw new BusinessException("Correo o contraseña inválidos.");
        var rol = user.IdRol == 1 ? "Administrador" : "Bibliotecario";
        var jwt = configuration.GetSection("Jwt"); var key = jwt["Key"] ?? throw new InvalidOperationException("Falta Jwt:Key.");
        var token = new JwtSecurityToken(issuer: jwt["Issuer"], audience: jwt["Audience"], claims: [new(ClaimTypes.NameIdentifier, user.Id.ToString()), new(ClaimTypes.Name, user.Correo), new(ClaimTypes.Role, rol)], expires: DateTime.UtcNow.AddMinutes(int.TryParse(jwt["ExpirationMinutes"], out var mins) ? mins : 120), signingCredentials: new(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)), SecurityAlgorithms.HmacSha256));
        return new(user.Id, user.Nombre, user.Apellidos, user.Correo, user.IdRol, rol, new JwtSecurityTokenHandler().WriteToken(token));
    }
}

public sealed class BibliotecaService(IBibliotecaRepository repo) : IBibliotecaService
{
    private readonly PasswordHasher<Usuario> _hasher = new();
    private static readonly string[] EstadosEjemplar = ["Disponible", "Prestado", "Dañado", "Extraviado", "EnReparacion"];
    private static string Rol(int id) => id == 1 ? "Administrador" : "Bibliotecario";
    private string Categoria(int id) => repo.Categorias().FirstOrDefault(x => x.Id == id)?.Nombre ?? "Sin categoría";
    private UsuarioResponse Map(Usuario x) => new(x.Id,x.Nombre,x.Apellidos,x.Correo,Rol(x.IdRol),x.Activo?"Activo":"Inactivo");
    public UsuarioResponse CrearUsuario(CrearUsuarioRequest r) { if (string.IsNullOrWhiteSpace(r.Correo) || !r.Correo.Contains('@')) throw new BusinessException("El correo no es válido."); if (repo.UsuarioPorCorreo(r.Correo) is not null) throw new BusinessException("El correo ya está registrado."); if (r.IdRol is not (1 or 2)) throw new BusinessException("El rol no es válido."); var u=new Usuario { Nombre=r.Nombre,Apellidos=r.Apellidos,Correo=r.Correo.Trim(),PasswordHash="",IdRol=r.IdRol }; u.PasswordHash=_hasher.HashPassword(u,r.Password); return Map(repo.AgregarUsuario(u)); }
    public IEnumerable<UsuarioResponse> ListarUsuarios() => repo.Usuarios().Select(Map);
    public UsuarioResponse ObtenerUsuario(int id) => Map(repo.UsuarioPorId(id) ?? throw new BusinessException("Usuario no encontrado."));
    public UsuarioResponse ActualizarUsuario(int id, ActualizarUsuarioRequest r) { var u=repo.UsuarioPorId(id)??throw new BusinessException("Usuario no encontrado."); u.Nombre=r.Nombre;u.Apellidos=r.Apellidos;u.IdRol=r.IdRol;repo.GuardarUsuario(u);return Map(u); }
    public void DesactivarUsuario(int id) { var u=repo.UsuarioPorId(id)??throw new BusinessException("Usuario no encontrado.");u.Activo=false;repo.GuardarUsuario(u); }
    public void ActivarUsuario(int id) { var u=repo.UsuarioPorId(id)??throw new BusinessException("Usuario no encontrado.");u.Activo=true;repo.GuardarUsuario(u); }
    private RecursoResponse Map(Recurso x) { var e=repo.EjemplaresPorRecurso(x.Id).ToArray(); var d=x.Datos; return new(x.Id,d.CodigoInterno,d.Titulo,d.Autor,d.Editorial,d.AnoPublicacion,Categoria(d.IdCategoria),d.Ubicacion,x.Activo?"Activo":"Inactivo",e.Count(z=>z.Estado=="Disponible"),e.Length); }
    public RecursoResponse CrearRecurso(CrearRecursoRequest r) { if (repo.Recursos().Any(x=>x.Datos.CodigoInterno.Equals(r.CodigoInterno,StringComparison.OrdinalIgnoreCase))) throw new BusinessException("El código interno ya está registrado."); if (r.AnoPublicacion is < 1000 or > 9999 || r.AnoPublicacion > DateTime.UtcNow.Year) throw new BusinessException("El año de publicación no es válido."); return Map(repo.AgregarRecurso(new Recurso { Datos=r })); }
    public IEnumerable<RecursoResponse> ListarRecursos(string? q,int pagina,int tamano) => repo.Recursos().Where(x=>string.IsNullOrWhiteSpace(q)||x.Datos.Titulo.Contains(q,StringComparison.OrdinalIgnoreCase)).Skip(Math.Max(0,pagina-1)*Math.Clamp(tamano,1,100)).Take(Math.Clamp(tamano,1,100)).Select(Map);
    public RecursoResponse ObtenerRecurso(int id) => Map(repo.RecursoPorId(id)??throw new BusinessException("Recurso no encontrado."));
    public RecursoResponse ActualizarRecurso(int id,ActualizarRecursoRequest r) { var recurso=repo.RecursoPorId(id)??throw new BusinessException("Recurso no encontrado.");if(r.AnoPublicacion is < 1000 or > 9999 || r.AnoPublicacion>DateTime.UtcNow.Year)throw new BusinessException("El año de publicación no es válido.");var anterior=recurso.Datos;recurso.Datos=new(anterior.CodigoInterno,r.Titulo,r.Autor,r.Editorial,r.AnoPublicacion,r.IdCategoria,r.Ubicacion,r.Descripcion);repo.GuardarRecurso(recurso);return Map(recurso); }
    public void DesactivarRecurso(int id) { var recurso=repo.RecursoPorId(id)??throw new BusinessException("Recurso no encontrado.");if(repo.EjemplaresPorRecurso(id).Any(x=>x.Estado=="Prestado"))throw new BusinessException("No se puede desactivar un recurso con ejemplares prestados.");recurso.Activo=false;repo.GuardarRecurso(recurso); }
    public void ActivarRecurso(int id) { var recurso=repo.RecursoPorId(id)??throw new BusinessException("Recurso no encontrado.");recurso.Activo=true;repo.GuardarRecurso(recurso); }
    public IEnumerable<RecursoResponse> BuscarRecursos(string q,bool autor) => repo.Recursos().Where(x=>(autor?x.Datos.Autor:x.Datos.Titulo).Contains(q,StringComparison.OrdinalIgnoreCase)).Select(Map);
    public IEnumerable<RecursoResponse> RecursosPorCategoria(int id) => repo.Recursos().Where(x=>x.Datos.IdCategoria==id).Select(Map);
    public EjemplarResponse CrearEjemplar(int idRecurso, CrearEjemplarRequest r) { _=ObtenerRecurso(idRecurso); if(string.IsNullOrWhiteSpace(r.CodigoEjemplar)) throw new BusinessException("El código del ejemplar es requerido."); if(repo.EjemplarPorCodigo(r.CodigoEjemplar) is not null) throw new BusinessException("El código del ejemplar ya está registrado."); var e=repo.AgregarEjemplar(new Ejemplar { IdRecurso=idRecurso,Codigo=r.CodigoEjemplar.Trim() }); return new(e.Id,e.Codigo,e.Estado,null); }
    public IEnumerable<EjemplarResponse> EjemplaresPorRecurso(int id) { _=ObtenerRecurso(id); return repo.EjemplaresPorRecurso(id).Select(x=>new EjemplarResponse(x.Id,x.Codigo,x.Estado,null)); }
    public EjemplarResponse ActualizarEstadoEjemplar(int id,ActualizarEjemplarEstadoRequest r) { var e=repo.EjemplarPorId(id)??throw new BusinessException("Ejemplar no encontrado."); if (!EstadosEjemplar.Contains(r.NuevoEstado)) throw new BusinessException("El estado del ejemplar no es válido."); if (e.Estado=="Prestado") throw new BusinessException("No puede cambiar manualmente el estado de un ejemplar prestado.");e.Estado=r.NuevoEstado;repo.GuardarEjemplar(e);return new(e.Id,e.Codigo,e.Estado,null); }
    private EstudianteResponse Map(Estudiante x) => new(x.Id,x.Datos.Identificacion,x.Datos.Nombre,x.Datos.Apellidos,x.Datos.Grado,x.Datos.Seccion,x.Activo?"Activo":"Inactivo",repo.Prestamos().Count(p=>p.IdEstudiante==x.Id && p.Estado is "Activo" or "Atrasado"));
    public EstudianteResponse CrearEstudiante(CrearEstudianteRequest r) { if(repo.Estudiantes().Any(x=>x.Datos.Identificacion==r.Identificacion))throw new BusinessException("La identificación ya está registrada.");return Map(repo.AgregarEstudiante(new Estudiante { Datos=r })); }
    public IEnumerable<EstudianteResponse> ListarEstudiantes(string? q,string? grado) => repo.Estudiantes().Where(x=>(string.IsNullOrWhiteSpace(q)||$"{x.Datos.Nombre} {x.Datos.Apellidos}".Contains(q,StringComparison.OrdinalIgnoreCase))&&(string.IsNullOrWhiteSpace(grado)||x.Datos.Grado==grado)).Select(Map);
    public EstudianteResponse ObtenerEstudiante(int id)=>Map(repo.EstudiantePorId(id)??throw new BusinessException("Estudiante no encontrado."));
    public EstudianteResponse ActualizarEstudiante(int id,ActualizarEstudianteRequest r) { var estudiante=repo.EstudiantePorId(id)??throw new BusinessException("Estudiante no encontrado.");var anterior=estudiante.Datos;estudiante.Datos=new(anterior.Identificacion,r.Nombre,r.Apellidos,r.Grado,r.Seccion);repo.GuardarEstudiante(estudiante);return Map(estudiante); }
    public void DesactivarEstudiante(int id) { var estudiante=repo.EstudiantePorId(id)??throw new BusinessException("Estudiante no encontrado.");if(repo.Prestamos().Any(x=>x.IdEstudiante==id&&x.Estado is "Activo" or "Atrasado"))throw new BusinessException("No se puede desactivar un estudiante con préstamos pendientes.");estudiante.Activo=false;repo.GuardarEstudiante(estudiante); }
    public void ActivarEstudiante(int id) { var estudiante=repo.EstudiantePorId(id)??throw new BusinessException("Estudiante no encontrado.");estudiante.Activo=true;repo.GuardarEstudiante(estudiante); }
    private PrestamoResponse Map(Prestamo p) { var e=repo.EjemplarPorId(p.IdEjemplar)!;var r=repo.RecursoPorId(e.IdRecurso)!;var s=repo.EstudiantePorId(p.IdEstudiante)!;var u=repo.UsuarioPorId(p.IdUsuario)!; var atraso=p.FechaReal is null&&DateTime.UtcNow.Date>p.FechaEsperada.Date?(DateTime.UtcNow.Date-p.FechaEsperada.Date).Days:0;return new(p.Id,p.FechaPrestamo,p.FechaEsperada,p.FechaReal,p.Estado,p.IdEjemplar,p.IdEstudiante,$"{s.Datos.Nombre} {s.Datos.Apellidos}",r.Datos.Titulo,$"{u.Nombre} {u.Apellidos}",atraso); }
    public PrestamoResponse CrearPrestamo(CrearPrestamoRequest r,int idUsuario) { var e=repo.EjemplarPorId(r.IdEjemplar)??throw new BusinessException("Ejemplar no encontrado.");var s=repo.EstudiantePorId(r.IdEstudiante)??throw new BusinessException("Estudiante no encontrado."); if(!s.Activo)throw new BusinessException("El estudiante no está activo.");if(e.Estado!="Disponible")throw new BusinessException("El ejemplar no está disponible.");if(r.FechaDevolucionEsperada.Date<DateTime.UtcNow.Date)throw new BusinessException("La fecha esperada no puede ser anterior a hoy.");e.Estado="Prestado";repo.GuardarEjemplar(e);return Map(repo.AgregarPrestamo(new Prestamo { IdEjemplar=e.Id,IdEstudiante=s.Id,IdUsuario=idUsuario,FechaPrestamo=DateTime.UtcNow,FechaEsperada=r.FechaDevolucionEsperada })); }
    public PrestamoResponse ObtenerPrestamo(int id)=>Map(repo.PrestamoPorId(id)??throw new BusinessException("Préstamo no encontrado."));
    public IEnumerable<PrestamoResponse> PrestamosPorEstudiante(int id)=>repo.Prestamos().Where(x=>x.IdEstudiante==id).Select(Map);
    public IEnumerable<PrestamoResponse> PrestamosPendientes(string filtro)
    {
        var estado = filtro.ToUpperInvariant() switch { "ACTIVOS" => "Activo", "ATRASADOS" => "Atrasado", _ => filtro };
        return repo.Prestamos().Where(x=>x.Estado!="Devuelto").Select(x=>{if(x.Estado=="Activo"&&DateTime.UtcNow.Date>x.FechaEsperada.Date){x.Estado="Atrasado";repo.GuardarPrestamo(x);}return x;}).Where(x=>estado.Equals("TODOS",StringComparison.OrdinalIgnoreCase)||x.Estado.Equals(estado,StringComparison.OrdinalIgnoreCase)).Select(Map);
    }
    public PrestamoResponse DevolverPrestamo(int id,DevolverPrestamoRequest r) { var p=repo.PrestamoPorId(id)??throw new BusinessException("Préstamo no encontrado.");if(p.Estado=="Devuelto")throw new BusinessException("El préstamo ya fue devuelto.");p.FechaReal=r.FechaDevolucionReal??DateTime.UtcNow;p.Estado="Devuelto";repo.GuardarPrestamo(p);var e=repo.EjemplarPorId(p.IdEjemplar)!;e.Estado="Disponible";repo.GuardarEjemplar(e);return Map(p); }
    public IEnumerable<CategoriaResponse> ListarCategorias() => repo.Categorias().Select(x => new CategoriaResponse(x.Id, x.Nombre));
    public IEnumerable<AuditoriaResponse> ObtenerAuditoria(DateTime? fechaInicio, DateTime? fechaFin, string? tipo)
    {
        if (fechaInicio.HasValue && fechaFin.HasValue && fechaInicio > fechaFin) throw new BusinessException("La fecha de inicio no puede ser posterior a la fecha final.");
        return repo.Auditoria(fechaInicio, fechaFin, tipo);
    }
}
